import { api, showError } from '../api.js';
import { drawChart, formatNumber } from '../chart.js';
import { getFilters, setCounts, setFilter } from '../filter.js';
import { formatPercent, getRiskName } from '../risk.js';

const GROUPS = ['Birinci Grup', 'İkinci Grup'];
const fixed = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });
// Each measurement has its own scale, so the bars of one row are compared only with each other.
const AVERAGES = [
    { name: 'Glikoz (mg/dL)', key: 'averageGlucose', maximum: 200 },
    { name: 'Vücut Kitle İndeksi', key: 'averageBmi', maximum: 55 },
    { name: 'Tansiyon (mmHg)', key: 'averageBloodPressure', maximum: 120 },
    { name: 'Gebelik Sayısı', key: 'averagePregnancies', maximum: 13 }
];


function showCharts(view, groups) {
    const card = name => view.querySelector(`[data-chart="${name}"]`);
    const rows = AVERAGES.map(({ name, key, maximum }) => ({
        name,
        maximum,
        values: groups.map(group => group.summary[key]),
        texts: groups.map(group => group.summary[key] === null ? 'Yok' : fixed.format(group.summary[key]))
    }));
    const ranges = groups[0].glucoseDistribution.map(item => item.glucoseRange);

    drawChart(card('ComparisonAverages'), {
        kind: 'pairs',
        data: { rows, groups: GROUPS },
        table: [['Ölçüm', ...GROUPS], ...rows.map(row => [row.name, ...row.values])]
    });
    drawChart(card('ComparisonRisk'), {
        kind: 'groupRisks',
        data: {
            groups: GROUPS,
            shares: groups.map(group => group.summary.diabeticShare),
            risks: groups.map(group => group.riskDistribution.map(item => ({ level: item.riskLevel, count: item.patientCount, share: item.patientShare })))
        },
        table: [
            ['', ...GROUPS],
            ['Diyabetli Oranı', ...groups.map(group => formatPercent(group.summary.diabeticShare))],
            ...groups[0].riskDistribution.map((item, index) => [`${getRiskName(item.riskLevel)} Risk`, ...groups.map(group => group.riskDistribution[index].patientCount)])
        ]
    });
    drawChart(card('ComparisonGlucose'), {
        kind: 'lines',
        data: {
            labels: ranges,
            series: groups.map(group => group.glucoseDistribution.map(item => item.patientShare)),
            describe: index => [`Glikoz: ${ranges[index]} mg/dL`, ...groups.map((group, order) => {
                const { patientShare, patientCount } = group.glucoseDistribution[index];
                return `${GROUPS[order]}: ${formatPercent(patientShare)}, ${formatNumber(patientCount)} hasta`;
            })]
        },
        table: [['Glikoz (mg/dL)', ...GROUPS], ...ranges.map((range, index) => [range, ...groups.map(group => group.glucoseDistribution[index].patientCount)])]
    });
}


export async function open(view, signal) {
    const bars = [...view.querySelectorAll('[data-filters]')];
    let order = 0;

    const load = async () => {
        const current = ++order;
        try {
            const { data } = await api.get('/karsilastir/veri', Object.assign({}, ...bars.map(getFilters)));
            // A slower answer of an older choice must not replace a newer one.
            if (current !== order || signal.aborted) {
                return;
            }

            const groups = [data.first, data.second];
            bars.forEach((bar, index) => {
                setCounts(bar, groups[index].filterCounts);
                bar.querySelector('.badge').textContent = `${formatNumber(groups[index].summary.patientCount)} hasta`;
            });
            showCharts(view, groups);
        } catch (error) {
            showError(error);
        }
    };

    // Two equal groups would show nothing, so a new visit starts with the young and the old.
    if (!location.search) {
        setFilter(bars[0], 'ageGroups', ['From21To30']);
        setFilter(bars[1], 'ageGroups', ['From51To60']);
    }

    view.addEventListener('filters:change', load, { signal });
    await load();
}
