import { api, showError } from '../api.js';
import { createTable } from '../data-table.js';
import { getFilters, setCounts } from '../filter.js';
import { createRiskMeter } from '../risk.js';

const decimal = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });


export async function open(view, signal) {
    const bar = view.querySelector('[data-filters]');
    let order = 0;

    const loadCounts = async () => {
        const current = ++order;
        try {
            const { data } = await api.get('/hastalar/filtre-sayilari', getFilters(bar));
            if (current === order) {
                setCounts(bar, data);
            }
        } catch (error) {
            showError(error);
        }
    };

    // The file holds the list as it is filtered and sorted at that moment.
    view.querySelector('[data-export]').addEventListener('click', event => event.currentTarget.search = location.search);
    bar.addEventListener('filters:change', loadCounts, { signal });
    await Promise.all([loadCounts(), createTable(view, signal, {
        url: '/hastalar/liste',
        unit: 'hasta',
        getHref: row => `/hastalar/${row.id}`,
        columns: [
            { title: 'Ad Soyad', sort: 'name', render: row => `${row.firstName} ${row.lastName}` },
            { title: 'Yaş', sort: 'age', render: row => row.latestMeasurement.age },
            { title: 'Glikoz', sort: 'glucose', render: row => row.latestMeasurement.glucose },
            { title: 'Vücut Kitle İndeksi', sort: 'bmi', isWide: true, render: row => row.latestMeasurement.bmi === null ? null : decimal.format(row.latestMeasurement.bmi) },
            { title: 'Tansiyon', sort: 'bloodPressure', isWide: true, render: row => row.latestMeasurement.bloodPressure },
            { title: 'Risk', sort: 'riskScore', render: row => createRiskMeter(row.latestMeasurement.riskLevel, row.latestMeasurement.riskScore) },
            { title: 'Diyabet', sort: 'hasDiabetes', isWide: true, render: row => row.latestMeasurement.hasDiabetes ? 'Var' : 'Yok' }
        ]
    }).ready]);
}
