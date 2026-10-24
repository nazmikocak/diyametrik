// Draws every chart of the site with Apache ECharts. A page gives only the kind and the data; colors, type, axes,
// tooltips and motion are decided here.

import { init } from '/lib/echarts/echarts.js';
import { openComment } from './comment.js';
import { el } from './elements.js';
import { openPopup } from './popup.js';
import { createRiskName, formatPercent, RISKS } from './risk.js';
import { createTip } from './tooltip.js';

const FONT = 'Onest, system-ui, sans-serif';
const format = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 1 });
const charts = new Map();
const waiting = new Set();
const isStill = matchMedia('(prefers-reduced-motion: reduce)');

export const formatNumber = value => format.format(value);


function getColor(name) {
    return getComputedStyle(document.documentElement).getPropertyValue(`--color-${name}`).trim();
}


// A hex color with an opacity; the canvas cannot read color-mix.
function fade(color, opacity) {
    return `${color}${Math.round(opacity * 255).toString(16).padStart(2, '0')}`;
}


function createTooltip(lines, trigger = 'item') {
    return {
        trigger,
        confine: true,
        backgroundColor: getColor('surface'),
        borderColor: getColor('line'),
        borderWidth: 1,
        padding: [9, 13],
        extraCssText: 'border-radius: 12px; box-shadow: 0 20px 50px var(--color-shadow-float);',
        textStyle: { color: getColor('ink'), fontFamily: FONT, fontSize: 14 },
        axisPointer: { type: 'line', lineStyle: { color: getColor('control-line'), type: 'dashed' } },
        formatter: parameters => {
            const box = document.createElement('div');
            box.className = 'chart-tip';
            const first = Array.isArray(parameters) ? parameters[0] : parameters;
            box.append(...createTip(lines(first).filter(Boolean).join('|')));
            return box;
        }
    };
}


function createAxis(isCategory, options = {}) {
    return {
        type: isCategory ? 'category' : 'value',
        axisLine: { show: false },
        axisTick: { show: false },
        splitLine: { show: !isCategory, lineStyle: { color: getColor('line') } },
        axisLabel: { color: getColor('muted'), fontFamily: FONT, fontSize: 13, hideOverlap: true, formatter: isCategory ? undefined : formatNumber },
        nameTextStyle: { color: getColor('muted'), fontFamily: FONT, fontSize: 13 },
        ...options
    };
}


// Half of the first and of the last label stands outside of the axis.
const GRID = { left: 2, right: 22, top: 12, bottom: 2, outerBoundsMode: 'same', outerBoundsContain: 'axisLabel' };

// An effect stronger than this fills its half of the chart.
const EFFECT_LIMIT = 2;

// The two groups of the comparison page
const GROUP_COLORS = ['primary', 'second'];

// The parts of a ring are shades of one color, because they are not risk groups.
const SHADES = [1, .7, .48, .32, .2, .12];


function createGroupBars(index, values, getText) {
    return {
        type: 'bar',
        data: values,
        barWidth: 13,
        barGap: '100%',
        itemStyle: { color: getColor(GROUP_COLORS[index]), borderRadius: [0, 4, 4, 0] },
        label: { show: true, position: 'right', distance: 10, color: getColor('ink'), fontFamily: FONT, fontSize: 15, fontWeight: 600, formatter: item => getText(item.dataIndex) }
    };
}


const KINDS = {
    /** { labels, values, compare, isCount, isShare, format, axis, describe(index) } */
    line(data) {
        const color = getColor('primary');
        const series = [{
            type: 'line',
            data: data.values,
            connectNulls: false,
            symbol: 'circle',
            symbolSize: 9,
            lineStyle: { width: 2.5, color },
            itemStyle: { color, borderColor: getColor('surface'), borderWidth: 2 },
            areaStyle: data.compare ? undefined : { color: fade(color, .12) },
            emphasis: { scale: 1.4 },
            z: 3
        }];
        if (data.compare) {
            series.push({ type: 'line', data: data.compare, symbol: 'none', silent: true, lineStyle: { width: 1.5, type: 'dashed', color: getColor('muted') } });
        }

        return {
            grid: GRID,
            tooltip: createTooltip(item => data.describe(item.dataIndex), 'axis'),
            xAxis: createAxis(true, { data: data.labels, boundaryGap: false }),
            yAxis: createAxis(false, data.isShare
                ? { min: 0, max: 1, interval: .25, axisLabel: { ...createAxis(false).axisLabel, formatter: formatPercent } }
                : { scale: !data.isCount, minInterval: data.isCount ? 1 : 0, splitNumber: 4, axisLabel: { ...createAxis(false).axisLabel, formatter: data.format ?? formatNumber }, ...data.axis }),
            series
        };
    },

    /** { labels, series: [shares, shares], describe(index) }: two groups on one axis */
    lines(data) {
        return {
            grid: GRID,
            tooltip: createTooltip(item => data.describe(item.dataIndex), 'axis'),
            xAxis: createAxis(true, { data: data.labels, boundaryGap: false }),
            yAxis: createAxis(false, { splitNumber: 3, axisLabel: { color: getColor('muted'), fontFamily: FONT, fontSize: 13, formatter: formatPercent } }),
            series: data.series.map((values, index) => {
                const color = getColor(GROUP_COLORS[index]);
                return {
                    type: 'line',
                    data: values,
                    symbol: 'circle',
                    symbolSize: 9,
                    lineStyle: { width: 2.5, color },
                    itemStyle: { color, borderColor: getColor('surface'), borderWidth: 2 },
                    areaStyle: { color: fade(color, .12) }
                };
            })
        };
    },

    /** { groups, rows: [{ name, maximum, values: [a, b], texts: [a, b] }] }: every row has its own scale */
    pairs(data) {
        return {
            // The names start at the left edge, so their place is fixed.
            grid: { left: 148, right: 56, top: 2, bottom: 2, outerBoundsMode: 'none' },
            tooltip: createTooltip(item => [data.groups[item.seriesIndex], `${data.rows[item.dataIndex].name}: ${data.rows[item.dataIndex].texts[item.seriesIndex]}`]),
            xAxis: { type: 'value', show: false, max: 1 },
            yAxis: createAxis(true, {
                data: data.rows.map(row => row.name),
                inverse: true,
                splitLine: { show: true, lineStyle: { color: getColor('line') } },
                axisLabel: { color: getColor('ink'), fontFamily: FONT, fontSize: 14, align: 'left', margin: 146 }
            }),
            series: data.groups.map((_, index) => createGroupBars(index, data.rows.map(row => row.values[index] === null ? 0 : row.values[index] / row.maximum), item => data.rows[item].texts[index]))
        };
    },

    /** { groups, shares: [a, b], risks: [[{ level, count, share }], ...] }: the diabetic share over the risk groups */
    groupRisks(data) {
        const title = (text, top) => ({ text, top, left: 0, padding: [5, 0], textStyle: { color: getColor('muted'), fontFamily: FONT, fontSize: 14, fontWeight: 400 } });
        const grids = [{ top: 28, height: 46 }, { top: 124, height: 24 }, { top: 196, height: 24 }];
        const levels = Object.keys(RISKS);
        return {
            title: [title('Diyabetli Oranı', 0), ...data.groups.map((name, index) => title(`${name}, risk dağılımı`, grids[index + 1].top - 28))],
            tooltip: createTooltip(item => item.seriesIndex < 2
                ? [data.groups[item.seriesIndex], `Diyabetli oranı: ${formatPercent(data.shares[item.seriesIndex])}`]
                : [`${item.seriesName} risk`, data.groups[item.data.group], `${formatNumber(item.data.count)} hasta, ${formatPercent(item.data.value)}`]),
            grid: grids.map((grid, index) => ({ ...grid, left: 0, right: index ? 0 : 50 })),
            xAxis: grids.map((_, index) => ({ type: 'value', show: false, max: 1, gridIndex: index })),
            yAxis: grids.map((_, index) => ({ type: 'category', show: false, data: [''], gridIndex: index })),
            series: [
                ...data.groups.map((_, index) => createGroupBars(index, [data.shares[index] ?? 0], () => formatPercent(data.shares[index]))),
                ...data.risks.flatMap((items, group) => levels.map(level => {
                    const item = items.find(entry => entry.level === level);
                    return {
                        type: 'bar',
                        name: RISKS[level].name,
                        stack: `risks-${group}`,
                        xAxisIndex: group + 1,
                        yAxisIndex: group + 1,
                        barWidth: 24,
                        itemStyle: { color: getColor(RISKS[level].color), borderColor: getColor('surface'), borderWidth: 1, borderRadius: 4 },
                        data: item.count ? [{ value: item.share, count: item.count, group }] : []
                    };
                }))
            ]
        };
    },

    /** { labels, values, format, describe(index) } */
    bar(data) {
        return {
            grid: GRID,
            tooltip: createTooltip(item => data.describe(item.dataIndex)),
            xAxis: createAxis(true, { data: data.labels }),
            yAxis: createAxis(false, { splitNumber: 4, axisLabel: { ...createAxis(false).axisLabel, formatter: data.format ?? formatNumber }, ...data.axis }),
            series: [{ type: 'bar', data: data.values, barMaxWidth: 44, barCategoryGap: '28%', itemStyle: { color: getColor('primary'), borderRadius: [5, 5, 0, 0] } }]
        };
    },

    /** { items: [{ name, value, level }], format, describe(index) }: with a level the bar has the color of the risk group */
    ranks(data) {
        return {
            grid: { left: 148, right: 50, top: 2, bottom: 2, outerBoundsMode: 'none' },
            tooltip: createTooltip(item => data.describe(item.dataIndex)),
            xAxis: { type: 'value', show: false },
            yAxis: createAxis(true, {
                data: data.items.map(item => item.name),
                inverse: true,
                axisLabel: { color: getColor('ink'), fontFamily: FONT, fontSize: 14, align: 'left', margin: 146 }
            }),
            series: [createGroupBars(0,
                data.items.map(({ value, level }) => level ? { value, itemStyle: { color: getColor(RISKS[level].color) } } : value),
                index => (data.format ?? formatNumber)(data.items[index].value))]
        };
    },

    /** { items: [{ level, count }], unit } */
    risks(data) {
        const total = data.items.reduce((sum, item) => sum + item.count, 0);
        return {
            tooltip: createTooltip(item => [`${item.name} risk`, `${formatNumber(item.value)} hasta, %${Math.round(item.percent)}`]),
            series: [{
                type: 'pie',
                radius: ['76%', '92%'],
                padAngle: 2,
                startAngle: 90,
                minAngle: 3,
                itemStyle: { borderRadius: 3 },
                emphasis: { scaleSize: 4 },
                label: {
                    show: true,
                    position: 'center',
                    formatter: `{value|${formatNumber(total)}}\n{name|hasta}`,
                    rich: {
                        value: { color: getColor('ink'), fontFamily: FONT, fontSize: 28, fontWeight: 700, lineHeight: 34 },
                        name: { color: getColor('muted'), fontFamily: FONT, fontSize: 14 }
                    }
                },
                data: data.items.map(item => ({ name: RISKS[item.level].name, value: item.count, level: item.level, itemStyle: { color: getColor(RISKS[item.level].color) } }))
            }]
        };
    },

    /** { items: [{ name, value }], format, describe(index) }: the parts of a whole */
    ring(data) {
        const color = getColor('primary');
        return {
            tooltip: createTooltip(item => data.describe(item.dataIndex)),
            series: [{
                type: 'pie',
                radius: ['76%', '92%'],
                padAngle: 2,
                startAngle: 90,
                itemStyle: { borderRadius: 3 },
                emphasis: { scaleSize: 4 },
                label: { show: false },
                data: data.items.map((item, index) => ({ ...item, itemStyle: { color: fade(color, SHADES[index]) } }))
            }]
        };
    },

    /** { points: [{ x, y, level }], xName, describe(point) }: points without a level have one color */
    scatter(data) {
        return {
            grid: { ...GRID, bottom: 26 },
            tooltip: createTooltip(item => data.describe(item.data.point)),
            xAxis: createAxis(false, { scale: true, name: data.xName, nameLocation: 'middle', nameGap: 30, splitLine: { show: false } }),
            yAxis: createAxis(false, { scale: true, splitNumber: 4 }),
            series: [...Object.entries(RISKS), [undefined, { color: 'primary', symbol: 'circle' }]].map(([level, group]) => ({
                type: 'scatter',
                symbol: group.symbol,
                symbolSize: 8,
                itemStyle: { color: getColor(group.color), opacity: level ? .75 : .55 },
                emphasis: { scale: 2, itemStyle: { opacity: 1, borderColor: getColor('ink'), borderWidth: 1 } },
                data: data.points.filter(point => point.level === level).map(point => ({ value: [point.x, point.y], point }))
            }))
        };
    },

    /** { value, level }: the value is between 0 and 1 and the server decides the level. */
    gauge(data) {
        const risk = RISKS[data.level];
        return {
            tooltip: createTooltip(() => [`Diyabet riski: %${Math.round(data.value * 100)}`, '%20 altı düşük, %50 ve üstü yüksek']),
            series: [{
                type: 'gauge',
                startAngle: 225,
                endAngle: -45,
                radius: '100%',
                center: ['50%', '56%'],
                progress: { show: true, roundCap: true, width: 20, itemStyle: { color: getColor(risk.color) } },
                axisLine: { roundCap: true, lineStyle: { width: 20, color: [[1, getColor('line')]] } },
                pointer: { show: false },
                axisTick: { show: false },
                splitLine: { show: false },
                axisLabel: { show: false },
                title: { offsetCenter: [0, '24%'], color: getColor('muted'), fontFamily: FONT, fontSize: 15, fontWeight: 500 },
                detail: { valueAnimation: true, offsetCenter: [0, '-4%'], formatter: value => `%${Math.round(value)}`, color: getColor('ink'), fontFamily: FONT, fontSize: 48, fontWeight: 700 },
                data: [{ value: data.value * 100, name: `${risk.name} risk` }]
            }]
        };
    },

    /** { items: [{ name, value }] }: how much each measurement moves the risk; a negative value lowers it */
    effects(data) {
        return {
            grid: { left: 148, right: 8, top: 2, bottom: 26, outerBoundsMode: 'none' },
            tooltip: createTooltip(({ dataIndex }) => {
                const { name, value } = data.items[dataIndex];
                return [name, Math.abs(value) < .03 ? 'Riski neredeyse etkilemiyor' : value > 0 ? 'Riski artırıyor' : 'Riski azaltıyor'];
            }),
            xAxis: createAxis(false, {
                min: -EFFECT_LIMIT,
                max: EFFECT_LIMIT,
                interval: EFFECT_LIMIT,
                splitLine: { show: false },
                axisLabel: { ...createAxis(false).axisLabel, alignMinLabel: 'left', alignMaxLabel: 'right', formatter: value => value < 0 ? 'Azaltır' : value > 0 ? 'Artırır' : '' }
            }),
            yAxis: createAxis(true, {
                data: data.items.map(item => item.name),
                inverse: true,
                axisLine: { show: true, onZero: true, lineStyle: { color: getColor('control-line') } },
                axisLabel: { color: getColor('ink'), fontFamily: FONT, fontSize: 14, align: 'left', margin: 146 }
            }),
            series: [{
                type: 'bar',
                barWidth: 16,
                data: data.items.map(({ value }) => ({
                    value: Math.max(-EFFECT_LIMIT, Math.min(EFFECT_LIMIT, value)),
                    itemStyle: { color: getColor(value < 0 ? 'risk-low' : 'risk-high'), borderRadius: value < 0 ? [4, 0, 0, 4] : [0, 4, 4, 0] }
                }))
            }]
        };
    },

    /** { rows: [{ name, note, values: [{ value, count }], own, level, describe(value, count) }] }: one mark for each value */
    strips(data) {
        const tops = data.rows.map((_, index) => 4 + index * 76);
        const position = (index, more) => ({ xAxisIndex: index, yAxisIndex: index, type: 'scatter', ...more });
        const title = (text, top, more) => ({ text, top, padding: 0, textStyle: { color: getColor('ink'), fontFamily: FONT, fontSize: 15, fontWeight: 600 }, ...more });
        return {
            title: data.rows.flatMap((row, index) => [
                title(row.name, tops[index], { left: 0 }),
                title(row.note, tops[index], { right: 0, textStyle: { color: getColor('muted'), fontFamily: FONT, fontSize: 14, fontWeight: 400 } })
            ]),
            tooltip: createTooltip(item => data.rows[item.data.row].describe(item.data.value[0], item.data.count)),
            grid: tops.map(top => ({ left: 10, right: 10, top: top + 26, height: 30 })),
            xAxis: data.rows.map((row, index) => ({ type: 'value', show: false, gridIndex: index, min: row.values[0].value, max: row.values.at(-1).value })),
            yAxis: data.rows.map((_, index) => ({ type: 'value', show: false, gridIndex: index, min: -1, max: 1 })),
            series: data.rows.flatMap((row, index) => [
                position(index, {
                    symbol: 'rect',
                    symbolSize: [2.5, 20],
                    itemStyle: { color: getColor('primary') },
                    // A value that more people share is darker.
                    data: row.values.map(({ value, count }) => ({ value: [value, 0], count, row: index, itemStyle: { opacity: 1 - .75 ** count } }))
                }),
                position(index, {
                    symbol: row.level && RISKS[row.level].symbol,
                    symbolSize: 18,
                    z: 5,
                    itemStyle: { opacity: 1, color: row.level && getColor(RISKS[row.level].color), borderColor: getColor('surface'), borderWidth: 2.5 },
                    data: row.own === null ? [] : [{ value: [row.own, 0], row: index }]
                })
            ])
        };
    },

    /** { columns, rows, cells: [[column, row, value]], describe(cell) } */
    heatmap(data) {
        const color = getColor('primary');
        const values = data.cells.map(cell => cell[2]);
        return {
            grid: { ...GRID, right: 14, top: 2 },
            tooltip: createTooltip(item => data.describe(item.value)),
            xAxis: createAxis(true, { data: data.columns }),
            yAxis: createAxis(true, { data: data.rows, inverse: true }),
            visualMap: { show: false, min: Math.min(...values), max: Math.max(...values), inRange: { color: [fade(color, .1), fade(color, .85)] } },
            series: [{ type: 'heatmap', data: data.cells, itemStyle: { borderColor: getColor('surface'), borderWidth: 3, borderRadius: 9 }, emphasis: { itemStyle: { borderColor: getColor('ink'), borderWidth: 2 } } }]
        };
    }
};


function getOption(chart) {
    return { animation: !isStill.matches, animationDuration: 1000, animationEasing: 'cubicInOut', textStyle: { fontFamily: FONT }, ...KINDS[chart.kind](chart.data) };
}


// Names the two lines of a filtered chart over it, and the risk colors of the compared groups under it.
function drawKey(card, { kind, data }) {
    card.querySelector('.chart-key')?.remove();
    if (kind === 'line' && data.compare) {
        card.querySelector('.chart').before(el('ul', { class: 'chart-key' },
            el('li', {}, el('i', { class: 'swatch' }), 'Seçiminiz'),
            el('li', {}, el('i', { class: 'swatch swatch--all' }), 'Bütün hastalar')));
    } else if (kind === 'groupRisks') {
        card.querySelector('.chart').after(el('ul', { class: 'chart-key' }, ...Object.keys(RISKS).map(level => el('li', {}, createRiskName(level)))));
    }
}


// The names of the colors that the saved picture needs: [color, text].
function getNames({ kind, data }) {
    if (kind === 'ring') {
        return data.items.map((item, index) => [fade(getColor('primary'), SHADES[index]), `${item.name}: ${data.format(item.value)}`]);
    }

    if (kind === 'risks' || kind === 'scatter' && data.points.some(point => point.level)) {
        return Object.entries(RISKS).map(([level, risk]) => {
            const count = data.items?.find(item => item.level === level)?.count;
            return [getColor(risk.color), count === undefined ? risk.name : `${risk.name}: ${formatNumber(count)}`];
        });
    }

    if (kind === 'groupRisks') {
        return Object.values(RISKS).map(risk => [getColor(risk.color), risk.name]);
    }

    if (kind === 'pairs' || kind === 'lines') {
        return [[getColor('primary'), 'Birinci Grup'], [getColor('second'), 'İkinci Grup']];
    }

    return data.compare ? [[getColor('primary'), 'Seçiminiz'], [getColor('muted'), 'Bütün hastalar']] : [];
}


// The ring has no names on it, so its card shows them with their numbers.
function drawLegend(card, items) {
    let legend = card.querySelector('.legend');
    if (!legend) {
        legend = el('ul', { class: 'legend' });
        card.classList.add('chart-card--legend');
        card.append(legend);
    }

    legend.replaceChildren(...items.map(([name, value]) => el('li', {}, name, el('b', {}, value))));
}


function createShadeName(name, index) {
    const swatch = el('i', { class: 'swatch' });
    swatch.style.opacity = SHADES[index];
    return el('span', { class: 'legend__name' }, swatch, name);
}


// One chart in each frame: drawing all of them at once would freeze the movement of the cards.
function drawNext() {
    const [card] = waiting;
    waiting.delete(card);
    if (card.isConnected) {
        const chart = charts.get(card);
        if (!chart.instance) {
            const area = card.querySelector('.chart');
            chart.instance = init(area);
            chart.observer = new ResizeObserver(() => chart.instance.resize());
            chart.observer.observe(area);
            chart.instance.on('click', event => chart.onPick?.(event.data, event.dataIndex));
        }

        // The simulator changes these two while a slider moves, so they go on from their last state.
        chart.instance.setOption(getOption(chart), { notMerge: !(chart.isDrawn && (chart.kind === 'gauge' || chart.kind === 'effects')) });
        chart.isDrawn = true;
    }

    if (waiting.size) {
        requestAnimationFrame(drawNext);
    }
}


/**
 * Draws a chart into its card, or changes the one that is already there. "table" is the first row with the names and
 * then the rows, for the CSV file; onPick gets the pressed part. With onRemove the menu can take the card away.
 */
export function drawChart(card, { kind, data, table, onPick, onRemove }) {
    if (kind === 'risks') {
        drawLegend(card, data.items.map(item => [createRiskName(item.level), formatNumber(item.count)]));
    } else if (kind === 'ring') {
        drawLegend(card, data.items.map((item, index) => [createShadeName(item.name, index), data.format(item.value)]));
    }

    drawKey(card, { kind, data });
    charts.set(card, Object.assign(charts.get(card) ?? {}, { kind, data, table, onPick, onRemove }));
    if (!waiting.size) {
        requestAnimationFrame(drawNext);
    }

    waiting.add(card);
}


function download(name, url) {
    const link = document.createElement('a');
    link.href = url;
    link.download = name;
    link.click();
}


function saveImage(title, chart) {
    const scale = 2;
    const [padding, top] = [24 * scale, 64 * scale];
    const image = chart.instance.renderToCanvas({ pixelRatio: scale });
    const canvas = document.createElement('canvas');
    // The names of the colors need this much, however narrow the chart is.
    canvas.width = Math.max(image.width + 2 * padding, 380 * scale);
    const context = canvas.getContext('2d');
    const nameFont = `500 ${14 * scale}px ${FONT}`;
    context.font = nameFont;

    // The page shows the names of the colors outside of the chart, so the file needs them too.
    let [left, row] = [padding, 0];
    const names = getNames(chart).map(([color, text]) => {
        const width = context.measureText(text).width + 36 * scale;
        if (left > padding && left + width > canvas.width) {
            [left, row] = [padding, row + 1];
        }

        const name = { color, text, left, row };
        left += width;
        return name;
    });

    // A new height clears the canvas and its settings.
    canvas.height = image.height + top + 2 * padding + row * 24 * scale;
    context.fillStyle = getColor('surface');
    context.fillRect(0, 0, canvas.width, canvas.height);
    context.fillStyle = getColor('ink');
    context.font = `700 ${18 * scale}px ${FONT}`;
    context.fillText(title, padding, 40 * scale, canvas.width - 2 * padding);
    context.drawImage(image, (canvas.width - image.width) / 2, top);

    context.font = nameFont;
    for (const name of names) {
        const bottom = top + image.height + (24 + name.row * 24) * scale;
        context.fillStyle = name.color;
        context.fillRect(name.left, bottom - 10 * scale, 10 * scale, 10 * scale);
        context.fillStyle = getColor('ink');
        context.fillText(name.text, name.left + 16 * scale, bottom);
    }

    download(`${title}.png`, canvas.toDataURL('image/png'));
}


function saveTable(title, chart) {
    // Excel in Turkish expects a semicolon, a decimal comma and the byte order mark.
    const toCell = value => `"${String(typeof value === 'number' ? String(value).replace('.', ',') : value ?? '').replaceAll('"', '""')}"`;
    const text = `\uFEFF${chart.table.map(row => row.map(toCell).join(';')).join('\r\n')}`;
    const url = URL.createObjectURL(new Blob([text], { type: 'text/csv' }));
    download(`${title}.csv`, url);
    URL.revokeObjectURL(url);
}


/** Saves the chart of a card as a picture. */
export function saveChart(card) {
    saveImage(card.querySelector('h2').textContent, charts.get(card));
}


/** Binds the menu of every <app-chart> and repaints the charts when the theme changes. */
export function initChartCards() {
    document.addEventListener('theme:change', event => charts.forEach(chart => {
        // Printing does not wait for the observer of the size.
        if (event.detail?.isPrinting) {
            chart.instance?.resize();
        }

        chart.instance?.setOption({ ...getOption(chart), animation: false }, { notMerge: true });
    }));
    document.addEventListener('page:open', () => {
        for (const [card, chart] of charts) {
            if (!card.isConnected) {
                chart.observer?.disconnect();
                chart.instance?.dispose();
                charts.delete(card);
            }
        }
    });

    document.addEventListener('click', event => {
        const button = event.target.closest('[data-chart-menu]');
        const card = button?.closest('[data-chart]');
        const chart = charts.get(card);
        if (!chart?.instance) {
            return;
        }

        const title = card.querySelector('h2').textContent;
        const isFull = document.fullscreenElement === card;
        const actions = {
            comment: () => openComment(card),
            remove: () => chart.onRemove(),
            image: () => saveImage(title, chart),
            table: () => saveTable(title, chart),
            full: () => isFull ? document.exitFullscreen() : card.requestFullscreen()
        };
        // Pages without the chat, such as the management, have no comments either.
        const hasComment = !chart.onRemove && document.querySelector('[data-chat]');
        openPopup(button, [
            hasComment && { value: 'comment', text: 'Yapay Zeka Yorumu', icon: 'spark', sound: 'open' },
            { value: 'image', text: 'Kaydet', icon: 'download', sound: 'tap' },
            { value: 'table', text: 'CSV İndir', icon: 'database', sound: 'tap' },
            { value: 'full', text: isFull ? 'Tam Ekrandan Çık' : 'Tam Ekran', icon: 'expand' },
            chart.onRemove && { value: 'remove', text: 'Panelden Kaldır', icon: 'trash' }
        ].filter(Boolean), value => actions[value](), { isMenu: true });
    });
}
