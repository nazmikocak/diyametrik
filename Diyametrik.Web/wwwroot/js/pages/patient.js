import { api, showError } from '../api.js';
import { drawChart, formatNumber } from '../chart.js';
import { getListSearch } from '../data-table.js';
import { formatPercent } from '../risk.js';
import { openSimulator } from '../simulator.js';

const PLACES = [
    { name: 'Glikoz', type: 'Glucose', unit: ' mg/dL' },
    { name: 'Vücut Kitle İndeksi', type: 'Bmi', unit: '' },
    { name: 'Tansiyon', type: 'BloodPressure', unit: ' mmHg' }
];
const ONES = ['', 'inden', 'sinden', 'ünden', 'ünden', 'inden', 'sından', 'sinden', 'inden', 'undan'];
const date = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' });
const TENS = ['ından', 'undan', 'sinden', 'undan', 'ından', 'sinden', 'ından', 'inden', 'inden', 'ından', 'ünden'];


// The ending follows the last word of the number as it is read: %73'ünden, %40'ından.
const addEnding = number => `${number}'${number % 10 ? ONES[number % 10] : TENS[number / 10]}`;


function showPlaces(view, values, level) {
    const rows = PLACES.map(({ name, type, unit }) => {
        const items = values.filter(item => item.measurementType === type);
        const own = items.find(item => item.isPatient);
        const total = items.reduce((sum, item) => sum + item.patientCount, 0);
        return {
            name,
            level,
            own: own?.measurementValue ?? null,
            share: own ? Math.round(own.lowerShare * 100) : null,
            note: own ? `Yaşıtlarının %${addEnding(Math.round(own.lowerShare * 100))} yüksek` : 'Ölçülmemiş',
            values: items.map(item => ({ value: item.measurementValue, count: item.patientCount })),
            describe: (value, count) => [`${name}: ${formatNumber(value)}${unit}`, count ? `${count} kişi` : `Aynı yaş grubundaki ${total} kişiyle karşılaştırıldı`]
        };
    });

    drawChart(view.querySelector('[data-chart="PatientAgeGroup"]'), {
        kind: 'strips',
        data: { rows },
        table: [['Ölçüm', 'Hastanın Değeri', 'Daha Düşük Olan Yaşıtlar (%)'], ...rows.map(row => [row.name, row.own ?? 'Yok', row.share ?? 'Yok'])]
    });
}


function showHistory(card, measurements) {
    const names = measurements.map(item => date.format(new Date(item.measuredOn)));
    drawChart(card, {
        kind: 'line',
        data: {
            labels: names,
            values: measurements.map(item => item.riskScore),
            isShare: true,
            describe: index => {
                const { riskScore, glucose, bmi } = measurements[index];
                return [names[index], `Diyabet riski: ${formatPercent(riskScore)}`, glucose !== null && `Glikoz: ${glucose} mg/dL`, bmi !== null && `Vücut Kitle İndeksi: ${formatNumber(bmi)}`];
            }
        },
        table: [
            ['Ölçüm Tarihi', 'Diyabet Riski (%)', 'Glikoz (mg/dL)', 'Vücut Kitle İndeksi'],
            ...measurements.map((item, index) => [names[index], Math.round(item.riskScore * 100), item.glucose ?? 'Yok', item.bmi ?? 'Yok'])
        ]
    });
}


export async function open(view, signal) {
    const root = view.querySelector('[data-patient]');
    const address = `/hastalar/${root.dataset.patient}`;

    const back = view.querySelector('[data-back]');
    back.search = getListSearch(back.pathname);

    const loadPlaces = async () => {
        try {
            const { data } = await api.get(`${address}/yas-grubu`);
            if (!signal.aborted) {
                showPlaces(view, data, root.dataset.riskLevel);
            }
        } catch (error) {
            showError(error);
        }
    };

    const loadHistory = async () => {
        const card = view.querySelector('[data-chart="PatientHistory"]');
        if (!card) {
            return;
        }

        try {
            const { data } = await api.get(`${address}/olcumler`);
            if (!signal.aborted) {
                showHistory(card, data);
            }
        } catch (error) {
            showError(error);
        }
    };

    const simulator = openSimulator(root, address, {
        risk: view.querySelector('[data-chart="PatientRisk"]'),
        effects: view.querySelector('[data-chart="PatientRiskEffects"]')
    }, signal);
    await Promise.all([simulator, loadPlaces(), loadHistory()]);
}
