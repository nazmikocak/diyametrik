// The window in which a visitor asks the agent about the data. It stands outside of the pages, so it stays open while the
// visitor moves between them.

import { createWaiting } from './agent.js';
import { drawAnswerChart } from './answer-chart.js';
import { api, ApiError } from './api.js';
import { saveChart } from './chart.js';
import { el } from './elements.js';
import { navigateTo } from './navigation.js';
import { addPin } from './pins.js';
import { play } from './sound.js';
import { drawAnswerStat } from './stat.js';

const PANEL = '/panel';
// The links of the landing page open the chat with this address.
const ADDRESS = '#sohbet';
const WAITING = { show_chart: 'Grafiği çiziyorum', show_stat: 'Kartı hazırlıyorum', show_panel_chart: 'Panele bakıyorum' };

let root;
let messages;
let input;
let toggle;
let conversationId;
let controller = null;


function setOpen(isOpen) {
    root.hidden = !isOpen;
    toggle.setAttribute('aria-expanded', String(isOpen));
    // Only opening has a sound.
    isOpen ? delete toggle.dataset.sound : toggle.dataset.sound = 'open';
    // On a phone the focus would open the keyboard over the example questions.
    if (isOpen && matchMedia('(pointer: fine)').matches) {
        input.focus({ preventScroll: true });
    } else if (!isOpen) {
        toggle.focus({ preventScroll: true });
    }
}


function startConversation() {
    controller?.abort();
    controller = null;
    conversationId = crypto.randomUUID();
    messages.replaceChildren(document.querySelector('[data-chat-greeting]').content.cloneNode(true));
}


function add(element) {
    messages.append(element);
    messages.scrollTop = messages.scrollHeight;
    return element;
}


async function showPanelChart(name) {
    setOpen(false);
    if (location.pathname !== PANEL) {
        await navigateTo(PANEL);
    }

    const card = document.querySelector(`[data-view] :is([data-chart="${name}"], [data-stat="${name}"])`);
    card.classList.remove('card--sweep');
    // Reading the width lets the light start again.
    void card.offsetWidth;
    card.classList.add('card--sweep');
    card.scrollIntoView({ block: 'center', behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth' });
}


function showChart(answer, chart, id) {
    if (chart.type === 'Panel' || chart.type === 'PanelStat') {
        answer.append(el('div', { class: 'chat__actions' },
            el('button', { type: 'button', class: 'button', onclick: () => showPanelChart(chart.panelChart) }, chart.type === 'Panel' ? 'Grafiğe Git' : 'Karta Git')));
        return;
    }

    const pin = el('button', {
        type: 'button',
        class: 'button',
        'data-sound': 'pin',
        onclick: () => {
            addPin(id, chart.type === 'Stat');
            pin.textContent = 'Panele Eklendi';
            pin.disabled = true;
        }
    }, 'Panele Ekle');
    if (chart.type === 'Stat') {
        const stat = el('figure', { class: 'card stat' });
        drawAnswerStat(stat, chart);
        answer.append(stat, el('div', { class: 'chat__actions' }, pin));
        return;
    }

    const card = el('figure', { class: 'chat__chart' }, el('h2', {}, chart.title), el('div', { class: 'chart', role: 'img', 'aria-label': chart.title }));
    answer.append(card, el('div', { class: 'chat__actions' },
        pin,
        el('button', { type: 'button', class: 'button button--secondary', 'data-sound': 'tap', onclick: () => saveChart(card) }, 'Kaydet')));
    drawAnswerChart(card, chart);
}


async function ask(question) {
    if (controller) {
        return;
    }

    const current = controller = new AbortController();
    messages.querySelector('.chat__greeting')?.remove();
    add(el('p', { class: 'chat__question' }, question));
    const waiting = add(createWaiting());
    const text = el('p', { class: 'agent-text' });
    const answer = el('div', { class: 'chat__answer' }, text);
    let chart = null;

    try {
        for await (const { event, data } of api.stream('/sohbet', { conversationId, question }, current.signal)) {
            // A new chat has begun; the old answer is saved but not shown.
            if (current !== controller) {
                return;
            }

            if (event === 'text-delta') {
                if (!answer.isConnected) {
                    waiting.before(answer);
                }

                text.append(data.text);
                waiting.hidden = true;
                messages.scrollTop = messages.scrollHeight;
            } else if (event === 'tool-started') {
                waiting.lastElementChild.textContent = WAITING[data.tool] ?? 'Veriye bakıyorum';
                waiting.hidden = false;
            } else if (event === 'chart') {
                chart = data;
            } else if (event === 'done') {
                if (chart) {
                    showChart(answer, chart, data.data.id);
                }

                play('ready');
            }
        }
    } catch (error) {
        if (!(error instanceof ApiError)) {
            throw error;
        }

        if (current === controller) {
            answer.remove();
            add(el('p', { class: 'notice tone-danger' }, error.message));
        }
    } finally {
        waiting.remove();
        if (current === controller) {
            controller = null;
            messages.scrollTop = messages.scrollHeight;
        }
    }
}


export function initChat() {
    root = document.querySelector('[data-chat]');
    if (!root) {
        return;
    }

    messages = root.querySelector('[data-chat-messages]');
    input = root.querySelector('input');
    toggle = document.querySelector('[data-chat-toggle]');
    startConversation();

    toggle.addEventListener('click', () => setOpen(root.hidden));
    root.querySelector('[data-chat-close]').addEventListener('click', () => setOpen(false));
    root.querySelector('[data-chat-new]').addEventListener('click', startConversation);
    root.addEventListener('keydown', event => event.key === 'Escape' && setOpen(false));
    messages.addEventListener('click', event => {
        const button = event.target.closest('[data-chat-question]');
        if (button) {
            ask(button.textContent.trim());
        }
    });
    root.querySelector('[data-chat-form]').addEventListener('submit', event => {
        event.preventDefault();
        const question = input.value.trim();
        if (question && !controller) {
            input.value = '';
            ask(question);
        }
    });

    if (location.hash === ADDRESS) {
        history.replaceState(null, '', location.pathname + location.search);
        setOpen(true);
    }
}
