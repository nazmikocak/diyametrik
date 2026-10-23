import { api, showError } from '../api.js';
import { drawChart, formatNumber } from '../chart.js';
import { getFilters, setCounts, toggleFilter } from '../filter.js';
import { navigateTo } from '../navigation.js';
import { formatPercent, getRiskName } from '../risk.js';
import { setStat } from '../stat.js';
import { startTour } from '../tour.js';

const fixed = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });


function showStats(view, summary, isFiltered) {
    setStat(view, 'PatientCount', formatNumber(summary.patientCount), `${formatNumber(summary.diabeticCount)} kişi diyabetli (${formatPercent(summary.diabeticShare)})`);
    for (const [name, average, overall, diabetic] of [
        ['AverageGlucose', summary.averageGlucose, summary.overallAverageGlucose, summary.diabeticAverageGlucose],
        ['AverageBmi', summary.averageBmi, summary.overallAverageBmi, summary.diabeticAverageBmi],
        ['AverageBloodPressure', summary.averageBloodPressure, summary.overallAverageBloodPressure, summary.diabeticAverageBloodPressure]
    ]) {
        if (average === null) {
            setStat(view, name, 'Yok');
            continue;
        }

        const difference = (isFiltered ? average : diabetic) - overall;
        const text = fixed.format(Math.abs(difference));
        const isHigher = difference >= 0;
        setStat(view, name, fixed.format(average),
            isFiltered ? `Genelden ${text} ${isHigher ? 'yüksek' : 'düşük'}` : `Diyabetlilerde ${isHigher ? '+' : '-'}${text}`, isHigher);
    }
}


function showCharts(view, bar, data, isFiltered) {
    const card = name => view.querySelector(`[data-chart="${name}"]`);
    const { summary, riskDistribution: risks, glucoseByAge: ages, glucoseBmiPoints: points } = data;

    drawChart(card('GlucoseByAge'), {
        kind: 'line',
        data: {
            labels: ages.map(item => item.ageRange),
            values: ages.map(item => item.averageGlucose),
            compare: isFiltered ? ages.map(item => item.overallAverageGlucose) : null,
            describe: index => [
                `${ages[index].ageRange} yaş`,
                ages[index].averageGlucose === null ? 'Seçiminizde hasta yok' : `Glikoz: ${fixed.format(ages[index].averageGlucose)} mg/dL`,
                isFiltered && `Bütün hastalar: ${fixed.format(ages[index].overallAverageGlucose)} mg/dL`,
                `${formatNumber(ages[index].patientCount)} hasta`
            ]
        },
        table: [['Yaş', 'Ortalama Glikoz (mg/dL)', 'Hasta'], ...ages.map(item => [item.ageRange, item.averageGlucose, item.patientCount])],
        onPick: (_, index) => toggleFilter(bar, 'ageGroups', ages[index].ageGroup)
    });
    drawChart(card('RiskDistribution'), {
        kind: 'risks',
        data: { items: risks.map(item => ({ level: item.riskLevel, count: item.patientCount })) },
        table: [['Risk Grubu', 'Hasta'], ...risks.map(item => [getRiskName(item.riskLevel), item.patientCount])],
        onPick: item => toggleFilter(bar, 'riskLevels', item.level)
    });
    drawChart(card('GlucoseAndBmi'), {
        kind: 'scatter',
        data: {
            points: points.map(item => ({ x: item.glucose, y: item.bmi, level: item.riskLevel, item })),
            xName: 'Yatayda glikoz, dikeyde vücut kitle indeksi',
            describe: ({ x, y, level, item }) => [
                `${item.firstName} ${item.lastName}`, `${item.age} yaşında, ${getRiskName(level).toLocaleLowerCase('tr')} risk`, `Glikoz: ${x} mg/dL`, `Vücut Kitle İndeksi: ${fixed.format(y)}`]
        },
        table: [['Glikoz (mg/dL)', 'Vücut Kitle İndeksi', 'Risk Grubu'], ...points.map(item => [item.glucose, item.bmi, getRiskName(item.riskLevel)])],
        onPick: ({ point }) => navigateTo(`/hastalar/${point.item.patientId}`)
    });
    drawChart(card('AverageRisk'), {
        kind: 'gauge',
        data: { value: summary.averageRisk, level: summary.averageRiskLevel },
        table: [['Ortalama Diyabet Riski (%)', 'Risk Grubu'], [Math.round(summary.averageRisk * 100), getRiskName(summary.averageRiskLevel)]]
    });
}


export async function open(view, signal) {
    const bar = view.querySelector('[data-filters]');
    let order = 0;

    const load = async () => {
        const current = ++order;
        const filters = getFilters(bar);
        try {
            const { data } = await api.get('/panel/veri', filters);
            // A slower answer of an older choice must not replace a newer one.
            if (current !== order || signal.aborted) {
                return;
            }

            const isEmpty = data.summary.patientCount === 0;
            const isFiltered = Object.keys(filters).length > 0;
            view.querySelector('[data-layout]').hidden = isEmpty;
            view.querySelector('[data-no-result]').hidden = !isEmpty;
            setCounts(bar, data.filterCounts);
            if (!isEmpty) {
                showStats(view, data.summary, isFiltered);
                showCharts(view, bar, data, isFiltered);
            }
        } catch (error) {
            showError(error);
        }
    };

    bar.addEventListener('filters:change', load, { signal });
    await load();
    if (!signal.aborted) {
        startTour(signal);
    }
}
