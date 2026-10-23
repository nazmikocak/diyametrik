// The answers that the visitor has added to the panel. The browser keeps only their ids and kinds; the contents come from the server.

import { drawAnswerChart } from './answer-chart.js';
import { api, showError } from './api.js';
import { el, iconButton } from './elements.js';
import { changeCards } from './layout.js';
import { openPopup } from './popup.js';
import { drawAnswerStat } from './stat.js';

const KEY = 'pins';


function readPins() {
    try {
        // The first pins were plain ids of charts.
        return (JSON.parse(localStorage.getItem(KEY)) ?? []).map(pin => pin.id ? pin : { id: pin, isStat: false });
    } catch {
        return [];
    }
}


const writePins = pins => localStorage.setItem(KEY, JSON.stringify(pins));


function createCard({ id, isStat }) {
    if (isStat) {
        return el('div', { class: 'card stat grid__3', 'data-stat': `pin-${id}`, 'data-rows': 6 });
    }

    const menu = iconButton('more', 'Grafik Menüsü');
    menu.dataset.chartMenu = '';
    menu.setAttribute('aria-haspopup', 'menu');
    menu.setAttribute('aria-expanded', 'false');
    return el('section', { class: 'card chart-card grid__6', 'data-chart': `pin-${id}`, 'data-rows': 14 },
        el('div', { class: 'card__header' }, el('h2'), menu),
        el('div', { class: 'chart', role: 'img' }));
}


function removePin(id, card) {
    writePins(readPins().filter(pin => pin.id !== id));
    changeCards(() => card.remove());
}


function fillStat(id, card, data) {
    const menu = iconButton('more', 'Kart Menüsü', () => openPopup(menu, [{ value: 'remove', text: 'Panelden Kaldır', icon: 'trash' }],
        () => removePin(id, card), { isMenu: true }));
    menu.classList.add('stat__menu');
    menu.setAttribute('aria-haspopup', 'menu');
    menu.setAttribute('aria-expanded', 'false');
    drawAnswerStat(card, data);
    card.append(menu);
}


async function fillCard({ id, isStat }, card) {
    try {
        const { data } = await api.get(`/sohbet/${id}/grafik`);
        if (isStat) {
            fillStat(id, card, data);
            return;
        }

        card.querySelector('h2').textContent = data.title;
        card.querySelector('.chart').setAttribute('aria-label', data.title);
        drawAnswerChart(card, data, { onRemove: () => removePin(id, card) });
    } catch (error) {
        if (error.status === 404) {
            removePin(id, card);
            return;
        }

        showError(error);
    }
}


/** Puts the added cards after the cards of the panel; called before the layout of the page is opened. */
export function placePins(view) {
    const panel = view?.querySelector('[data-layout="dashboard"]');
    for (const pin of panel ? readPins() : []) {
        const card = createCard(pin);
        panel.append(card);
        fillCard(pin, card);
    }
}


export function addPin(id, isStat) {
    const pins = readPins();
    if (pins.some(pin => pin.id === id)) {
        return;
    }

    const pin = { id, isStat };
    writePins([...pins, pin]);
    changeCards(panel => {
        const card = createCard(pin);
        panel.append(card);
        fillCard(pin, card);
    });
}
