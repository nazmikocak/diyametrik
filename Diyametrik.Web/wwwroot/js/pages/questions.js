import { formatNumber } from '../chart.js';
import { createTable } from '../data-table.js';
import { badge, details, iconButton, iconTile } from '../elements.js';
import { openWindow } from '../modal.js';

const RESULTS = {
    Bar: 'Sütun Grafik',
    Line: 'Çizgi Grafik',
    Ring: 'Halka Grafik',
    Scatter: 'Dağılım Grafiği',
    Heatmap: 'Isı Haritası',
    Stat: 'İstatistik Kartı',
    Panel: 'Paneldeki Grafik',
    PanelStat: 'Paneldeki Kart'
};
const time = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'long', year: 'numeric', hour: '2-digit', minute: '2-digit' });

const getDuration = row => row.durationSeconds === null ? null : `${formatNumber(row.durationSeconds)} sn`;


function createResult(row) {
    return row.status === 'Completed' ? badge(RESULTS[row.chartType] ?? 'Yazılı Cevap', 'primary')
        : row.status === 'Failed' ? badge('Cevaplanamadı', 'danger') : badge('Bekliyor');
}


function openQuestion(row) {
    const { body } = openWindow({ title: 'Soru ve Cevap', mark: iconTile('chat') });
    body.append(details(
        ['Soru', row.question, true],
        ['Cevap', row.answer, true],
        ['Zaman', time.format(new Date(row.createdAt))],
        ['Süre', getDuration(row)]));
}


export async function open(view, signal) {
    await createTable(view, signal, {
        url: '/yonetim/sorular/liste',
        unit: 'soru',
        columns: [
            { title: 'Soru', sort: 'question', render: row => row.question },
            { title: 'Sonuç', render: createResult },
            { title: 'Süre', isWide: true, render: getDuration },
            { title: 'Zaman', sort: 'createdAt', isWide: true, render: row => time.format(new Date(row.createdAt)) }
        ],
        getActions: row => [iconButton('eye', 'Cevabı Gör', () => openQuestion(row))]
    }).ready;
}
