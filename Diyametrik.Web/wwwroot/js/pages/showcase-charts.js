// Sample numbers; the real pages get theirs from the server.

import { drawChart, formatNumber } from '../chart.js';
import { getRiskName } from '../risk.js';
import { toggleFilter } from '../filter.js';

const AGES = ['21-25', '26-30', '31-35', '36-40', '41-45', '46-50', '51-55', '56-60', '61-65', '66 ve üstü'];
const GLUCOSE = [110.7, 118.4, 121.4, 122.6, 124.1, 129.8, 141.8, 137.5, 138.4, 132.1];
const COUNTS = [267, 150, 94, 62, 72, 41, 34, 20, 16, 12];
const AGE_GROUPS = ['21-30', '31-40', '41-50', '51-60', '61 ve üstü'];
const BMI_GROUPS = ['25 altı', '25-30', '30-35', '35-40', '40 ve üstü'];
const PAGES = [{ name: 'Panel', value: 412 }, { name: 'Hastalar', value: 268 }, { name: 'Karşılaştırma', value: 97 }];
const SHARES = [{ name: '21-30 yaş', value: 34 }, { name: '31-40 yaş', value: 28 }, { name: '41-50 yaş', value: 24 }, { name: '51 yaş ve üstü', value: 14 }];
const LEVELS = ['Low', 'Medium', 'High'];


export function open(view) {
    const card = name => view.querySelector(`[data-chart="${name}"]`);
    const filters = view.querySelector('[data-filters]');
    const items = [{ level: 'Low', count: 311 }, { level: 'Medium', count: 248 }, { level: 'High', count: 209 }];
    const points = Array.from({ length: 240 }, (_, index) => {
        const x = 75 + (index * 37 % 120);
        const y = 20 + (index * 53 % 270) / 10;
        const score = (x - 75) / 120 * .7 + (y - 20) / 27 * .3;
        return { x, y, level: LEVELS[score < .35 ? 0 : score < .62 ? 1 : 2] };
    });
    const cells = AGE_GROUPS.flatMap((_, row) => BMI_GROUPS.map((__, column) => [column, row, Math.min(82, 5 + row * 11 + column * 9)]));

    drawChart(card('glucose'), {
        kind: 'line',
        data: { labels: AGES, values: GLUCOSE, describe: index => [`${AGES[index]} yaş`, `Glikoz: ${formatNumber(GLUCOSE[index])} mg/dL`, `${COUNTS[index]} hasta`] },
        table: [['Yaş', 'Glikoz', 'Hasta'], ...AGES.map((age, index) => [age, GLUCOSE[index], COUNTS[index]])]
    });
    drawChart(card('risks'), {
        kind: 'risks',
        data: { items },
        table: [['Risk', 'Hasta'], ...items.map(item => [getRiskName(item.level), item.count])],
        onPick: item => toggleFilter(filters, 'riskLevels', item.level)
    });
    drawChart(card('risk'), { kind: 'gauge', data: { value: .64, level: 'High' }, table: [['Risk'], [64]] });
    drawChart(card('relation'), {
        kind: 'scatter',
        data: { points, xName: 'Glikoz (mg/dL)', describe: point => [`${getRiskName(point.level)} risk`, `Glikoz: ${point.x} mg/dL`, `Vücut Kitle İndeksi: ${formatNumber(point.y)}`] },
        table: [['Glikoz', 'Vücut Kitle İndeksi', 'Risk'], ...points.map(point => [point.x, point.y, getRiskName(point.level)])]
    });
    drawChart(card('ages'), {
        kind: 'bar',
        data: { labels: AGES, values: COUNTS, describe: index => [`${AGES[index]} yaş`, `${COUNTS[index]} hasta`] },
        table: [['Yaş', 'Hasta'], ...AGES.map((age, index) => [age, COUNTS[index]])]
    });
    drawChart(card('heatmap'), {
        kind: 'heatmap',
        data: { columns: BMI_GROUPS, rows: AGE_GROUPS, cells, describe: ([column, row, value]) => [`${AGE_GROUPS[row]} yaş`, `Vücut Kitle İndeksi: ${BMI_GROUPS[column]}`, `Ortalama risk: %${value}`] },
        table: [['Yaş', 'Vücut Kitle İndeksi', 'Ortalama Risk'], ...cells.map(([column, row, value]) => [AGE_GROUPS[row], BMI_GROUPS[column], value])]
    });
    drawChart(card('ring'), {
        kind: 'ring',
        data: { items: SHARES, format: value => `%${formatNumber(value)}`, describe: index => [SHARES[index].name, `Oran: %${SHARES[index].value}`] },
        table: [['Yaş', 'Oran (%)'], ...SHARES.map(item => [item.name, item.value])]
    });
    drawChart(card('pages'), {
        kind: 'ranks',
        data: { items: PAGES, describe: index => [PAGES[index].name, `${formatNumber(PAGES[index].value)} kez açıldı`] },
        table: [['Sayfa', 'Açılma'], ...PAGES.map(item => [item.name, item.value])]
    });
}
