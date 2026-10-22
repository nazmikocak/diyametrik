import { api, showError } from '../api.js';
import { createTable } from '../data-table.js';
import { iconButton } from '../elements.js';
import { bindModalForm, runAction } from '../management.js';
import { closeModal } from '../modal.js';
import { createRiskMeter } from '../risk.js';

const ADDRESS = '/yonetim/hastalar';
const decimal = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });

const getName = row => `${row.firstName} ${row.lastName}`;


export async function open(view, signal) {
    const today = view.querySelector('#measurement-create [name="MeasuredOn"]').max;
    const removeMeasurement = view.querySelector('[data-delete-measurement]');
    let edited = null;

    // The list may be old, so the values are read again before they are changed.
    const getMeasurements = async row => {
        try {
            return (await api.get(`/hastalar/${row.id}/olcumler`)).data;
        } catch (error) {
            showError(error);
            return null;
        }
    };

    const update = async row => {
        const measurements = await getMeasurements(row);
        if (measurements && !signal.aborted) {
            edited = { row, measurement: measurements.at(-1) };
            removeMeasurement.hidden = measurements.length === 1;
            openUpdate(`${ADDRESS}/${row.id}`, { ...row, ...edited.measurement });
        }
    };

    const addMeasurement = async row => {
        const measurements = await getMeasurements(row);
        if (measurements && !signal.aborted) {
            const { pregnancies, pedigree, hasDiabetes } = measurements.at(-1);
            openMeasurement(`${ADDRESS}/${row.id}/olcumler`, { measuredOn: today, pregnancies, pedigree, hasDiabetes });
        }
    };

    const table = createTable(view, signal, {
        url: '/hastalar/liste',
        unit: 'hasta',
        columns: [
            { title: 'Ad Soyad', sort: 'name', render: getName },
            { title: 'Yaş', sort: 'age', isWide: true, render: row => row.latestMeasurement.age },
            { title: 'Glikoz', sort: 'glucose', isWide: true, render: row => row.latestMeasurement.glucose },
            { title: 'Vücut Kitle İndeksi', sort: 'bmi', isWide: true, render: row => row.latestMeasurement.bmi === null ? null : decimal.format(row.latestMeasurement.bmi) },
            { title: 'Risk', sort: 'riskScore', isWide: true, render: row => createRiskMeter(row.latestMeasurement.riskLevel, row.latestMeasurement.riskScore) },
            { title: 'Diyabet', sort: 'hasDiabetes', isWide: true, render: row => row.latestMeasurement.hasDiabetes ? 'Var' : 'Yok' }
        ],
        getActions: row => [
            iconButton('plus', 'Ölçüm Ekle', () => addMeasurement(row)),
            iconButton('edit', 'Hastayı Düzenle', () => update(row)),
            iconButton('trash', 'Hastayı Sil', () => runAction(table, 'delete', `${ADDRESS}/${row.id}`, {
                title: 'Hasta Silinsin mi?',
                text: `${getName(row)} ve ölçümleri bütün listelerden ve grafiklerden kaldırılır.`,
                action: 'Sil'
            }))
        ]
    });

    const openCreate = bindModalForm('patient-create', { table });
    const openUpdate = bindModalForm('patient-update', { method: 'PUT', table });
    const openMeasurement = bindModalForm('measurement-create', { table });
    view.querySelector('[data-create]').addEventListener('click', () => openCreate(ADDRESS, { measuredOn: today }));
    removeMeasurement.addEventListener('click', async () => {
        const { row, measurement } = edited;
        const isDone = await runAction(table, 'delete', `${ADDRESS}/${row.id}/olcumler/${measurement.id}`, {
            title: 'Son Ölçüm Silinsin mi?',
            text: `${getName(row)} için bir önceki ölçüm geçerli olur.`,
            action: 'Sil'
        });
        if (isDone) {
            closeModal('patient-update');
        }
    });
    await table.ready;
}
