// Shows the risk of a patient while the sliders change the measurements. The server calculates every result.

import { api, showError } from './api.js';
import { drawChart } from './chart.js';
import { getRiskName } from './risk.js';

const EFFECTS = [
    ['Glikoz', 'glucoseEffect'],
    ['Vücut Kitle İndeksi', 'bmiEffect'],
    ['Yaş', 'ageEffect'],
    ['Gebelik Sayısı', 'pregnanciesEffect'],
    ['Soygeçmiş', 'pedigreeEffect']
];


function showRisk(cards, risk) {
    drawChart(cards.risk, {
        kind: 'gauge',
        data: { value: risk.riskScore, level: risk.riskLevel },
        table: [
            ['Glikoz (mg/dL)', 'Vücut Kitle İndeksi', 'Yaş', 'Diyabet Riski (%)', 'Risk Grubu'],
            [Math.round(risk.glucose), Math.round(risk.bmi * 10) / 10, risk.age, Math.round(risk.riskScore * 100), getRiskName(risk.riskLevel)]
        ]
    });

    const items = EFFECTS.map(([name, key]) => ({ name, value: risk[key] }));
    drawChart(cards.effects, {
        kind: 'effects',
        data: { items },
        table: [['Ölçüm', 'Riske Etkisi'], ...items.map(item => [item.name, item.value])]
    });
}


/** Binds the sliders in "root"; "address" is the page of the patient and "cards" are { risk, effects }. */
export async function openSimulator(root, address, cards, signal) {
    const changes = {};
    let isLoading = false;
    let isWaiting = false;

    // One request at a time: while a slider moves, only its last place is asked next.
    const load = async () => {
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

                showRisk(cards, data);
            } while (isWaiting);
        } catch (error) {
            showError(error);
        } finally {
            isLoading = false;
        }
    };

    // Only a moved slider is sent; the others keep the patient's own values, also the missing ones.
    root.addEventListener('input', event => {
        changes[event.target.name] = event.target.value;
        load();
    });
    await load();
}
