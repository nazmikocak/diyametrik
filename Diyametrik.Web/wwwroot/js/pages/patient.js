import { api, showError } from '../api.js';
import { drawChart, formatNumber } from '../chart.js';
import { getListSearch } from '../data-table.js';
import { formatPercent, getRiskName } from '../risk.js';

const EFFECTS = [
    ['Glikoz', 'glucoseEffect'],
    ['Vücut Kitle İndeksi', 'bmiEffect'],
    ['Yaş', 'ageEffect'],
    ['Gebelik Sayısı', 'pregnanciesEffect'],
    ['Soygeçmiş', 'pedigreeEffect']
];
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


function showRisk(view, risk) {
    drawChart(view.querySelector('[data-chart="PatientRisk"]'), {
        kind: 'gauge',
        data: { value: risk.riskScore, level: risk.riskLevel },
        table: [
            ['Glikoz (mg/dL)', 'Vücut Kitle İndeksi', 'Yaş', 'Diyabet Riski (%)', 'Risk Grubu'],
            [Math.round(risk.glucose), Math.round(risk.bmi * 10) / 10, risk.age, Math.round(risk.riskScore * 100), getRiskName(risk.riskLevel)]
        ]
    });

    const items = EFFECTS.map(([name, key]) => ({ name, value: risk[key] }));
    drawChart(view.querySelector('[data-chart="PatientRiskEffects"]'), {
        kind: 'effects',
        data: { items },
        table: [['Ölçüm', 'Riske Etkisi'], ...items.map(item => [item.name, item.value])]
    });
}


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
    const changes = {};
    let isLoading = false;
    let isWaiting = false;

    const back = view.querySelector('[data-back]');
    back.search = getListSearch(back.pathname);

    // One request at a time: while a slider moves, only its last place is asked next.
    const loadRisk = async () => {
        if (isLoading) {
            isWaiting = true;
            return;
        }

        isLoading = true;
        try {
            do {
                isWaiting = false;
                const { data } = await api.get(`${address}/risk`, changes);
                if (signal.aborted) {
                    return;
                }

                showRisk(view, data);
            } while (isWaiting);
        } catch (error) {
            showError(error);
        } finally {
            isLoading = false;
        }
    };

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

    // Only a moved slider is sent; the others keep the patient's own values, also the missing ones.
    root.addEventListener('input', event => {
        changes[event.target.name] = event.target.value;
        loadRisk();
    });
    await Promise.all([loadRisk(), loadPlaces(), loadHistory()]);
}
