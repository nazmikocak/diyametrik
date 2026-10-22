import { api, showError } from '../api.js';
import { drawChart, formatNumber } from '../chart.js';
import { setStat } from '../stat.js';

const PAGES = {
    '/': 'Ana Sayfa',
    '/panel': 'Panel',
    '/hastalar': 'Hastalar',
    '/hastalar/{id}': 'Hasta Sayfaları',
    '/karsilastir': 'Karşılaştırma',
    '/veri-seti': 'Veri Seti',
    '/proje-hakkinda': 'Proje Hakkında',
    '/aydinlatma-metni': 'Aydınlatma Metni',
    '/kullanim-kosullari': 'Kullanım Koşulları',
    '/cerezler': 'Çerezler'
};
const day = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'long', timeZone: 'UTC' });


function showStats(view, summary) {
    for (const name of ['Visitor', 'Visit', 'PatientVisit', 'Question']) {
        const today = summary[`today${name}Count`];
        const difference = today - summary[`yesterday${name}Count`];
        setStat(view, name.charAt(0).toLowerCase() + name.slice(1), formatNumber(today),
            difference ? `Dünden ${formatNumber(Math.abs(difference))} ${difference > 0 ? 'fazla' : 'az'}` : 'Dünle aynı',
            difference ? difference > 0 : null);
    }
}


export async function open(view, signal) {
    try {
        const { data } = await api.get('/yonetim/veri');
        if (signal.aborted) {
            return;
        }

        const days = data.visitorsByDay.map(item => ({ ...item, name: day.format(new Date(item.day)) }));
        const pages = data.visitsByPage.map(item => ({ name: PAGES[item.page] ?? item.page, value: item.visitCount }));
        showStats(view, data.summary);
        drawChart(view.querySelector('[data-chart="VisitorsByDay"]'), {
            kind: 'line',
            data: {
                labels: days.map(item => item.name),
                values: days.map(item => item.visitorCount),
                isCount: true,
                describe: index => [days[index].name, `${formatNumber(days[index].visitorCount)} ziyaretçi`, `${formatNumber(days[index].visitCount)} sayfa`]
            },
            table: [['Gün', 'Ziyaretçi', 'Sayfa'], ...days.map(item => [item.name, item.visitorCount, item.visitCount])]
        });
        drawChart(view.querySelector('[data-chart="VisitsByPage"]'), {
            kind: 'ranks',
            data: { items: pages, describe: index => [pages[index].name, `${formatNumber(pages[index].value)} kez açıldı`] },
            table: [['Sayfa', 'Açılma'], ...pages.map(item => [item.name, item.value])]
        });
    } catch (error) {
        showError(error);
    }
}
