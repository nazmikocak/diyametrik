import { drawChart } from '../chart.js';
import { getRiskName } from '../risk.js';

// The people of the data set in each risk group, and how many of them have the diagnosis
const GROUPS = [
    { level: 'Low', count: 26, total: 311 },
    { level: 'Medium', count: 90, total: 248 },
    { level: 'High', count: 152, total: 209 }
];


export function open(view) {
    const items = GROUPS.map(({ level, count, total }) => ({ name: `${getRiskName(level)} Risk`, level, value: Math.round(count / total * 100) }));
    drawChart(view.querySelector('[data-risk-groups]'), {
        kind: 'ranks',
        data: { items, format: value => `%${value}`, describe: index => [`${getRiskName(GROUPS[index].level)} risk`, `${GROUPS[index].total} kişiden ${GROUPS[index].count} diyabetli`] },
        table: [['Risk Grubu', 'Diyabetli', 'Kişi'], ...GROUPS.map(({ level, count, total }) => [getRiskName(level), count, total])]
    });
}
