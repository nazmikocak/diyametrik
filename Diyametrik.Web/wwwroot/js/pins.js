// The answers that the visitor has added to the panel. The browser keeps only their ids; the charts come from the server.

import { drawAnswerChart } from './answer-chart.js';
import { api, showError } from './api.js';
import { el, iconButton } from './elements.js';
import { changeCards } from './layout.js';

const KEY = 'pins';


function readPins() {
    try {
        return JSON.parse(localStorage.getItem(KEY)) ?? [];
    } catch {
        return [];
    }
}


const writePins = pins => localStorage.setItem(KEY, JSON.stringify(pins));


function createCard(id) {
    const menu = iconButton('more', 'Grafik Menüsü');
    menu.dataset.chartMenu = '';
    menu.setAttribute('aria-haspopup', 'menu');
    menu.setAttribute('aria-expanded', 'false');
    return el('section', { class: 'card chart-card grid__6', 'data-chart': `pin-${id}`, 'data-rows': 14 },
        el('div', { class: 'card__header' }, el('h2'), menu),
        el('div', { class: 'chart', role: 'img' }));
}


function removePin(id, card) {
    writePins(readPins().filter(pin => pin !== id));
    changeCards(() => card.remove());
}


async function fillCard(id, card) {
    try {
        const { data } = await api.get(`/sohbet/${id}/grafik`);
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
    for (const id of panel ? readPins() : []) {
        const card = createCard(id);
        panel.append(card);
        fillCard(id, card);
    }
}


export function addPin(id) {
    const pins = readPins();
    if (pins.includes(id)) {
        return;
    }

    writePins([...pins, id]);
    changeCards(panel => {
        const card = createCard(id);
        panel.append(card);
        fillCard(id, card);
    });
}
