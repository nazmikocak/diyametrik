// Turns a chart of the agent into the data of chart.js. The chat and the cards on the panel draw the same chart.

import { drawChart, formatNumber } from './chart.js';

// Without this the axis of high percentages would go over 100.
const FULL_AXIS = { max: 100, interval: 25 };
const formatPercentValue = value => `%${formatNumber(value)}`;


function getSpec({ type, labelName, valueName, isPercent, points }) {
    const format = isPercent ? formatPercentValue : formatNumber;
    const labels = points.map(point => point.label);
    const values = points.map(point => point.value);
    const highest = Math.max(...values);
    const axis = isPercent && highest > 75 && highest <= 100 ? FULL_AXIS : undefined;
    const table = [[labelName, valueName], ...points.map(point => [point.label, point.value])];
    const describe = index => [`${labelName}: ${labels[index]}`, `${valueName}: ${values[index] === null ? 'Yok' : format(values[index])}`];

    switch (type) {
        case 'Line':
            return { kind: 'line', data: { labels, values, format, isCount: isPercent, axis, describe }, table };
        case 'Ring':
            return { kind: 'ring', data: { items: points.map(point => ({ name: point.label, value: point.value })), format, describe }, table };
        case 'Scatter':
            return {
                kind: 'scatter',
                data: {
                    points: points.map(point => ({ x: point.x, y: point.value })),
                    xName: `Yatayda ${labelName}, dikeyde ${valueName}`,
                    describe: point => [`${labelName}: ${formatNumber(point.x)}`, `${valueName}: ${format(point.y)}`]
                },
                table: [[labelName, valueName], ...points.map(point => [point.x, point.value])]
            };
        case 'Heatmap': {
            const columns = [...new Set(labels)];
            const rows = [...new Set(points.map(point => point.group))];
            return {
                kind: 'heatmap',
                data: {
                    columns,
                    rows,
                    cells: points.map(point => [columns.indexOf(point.label), rows.indexOf(point.group), point.value]),
                    describe: ([column, row, value]) => [`${rows[row]}, ${columns[column]}`, `${valueName}: ${format(value)}`]
                },
                table: [['', labelName, valueName], ...points.map(point => [point.group, point.label, point.value])]
            };
        }

        default:
            return { kind: 'bar', data: { labels, values, format, axis, describe }, table };
    }
}


export function drawAnswerChart(card, chart, options = {}) {
    drawChart(card, { ...getSpec(chart), ...options });
}
