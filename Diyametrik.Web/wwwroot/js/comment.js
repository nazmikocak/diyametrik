// Shows what the agent says about a chart. The browser sends only the name of the chart and the filters; the server reads
// the data itself.

import { createAgent, createWaiting } from './agent.js';
import { api, ApiError } from './api.js';
import { el } from './elements.js';
import { getFilters } from './filter.js';
import { openWindow } from './modal.js';
import { play } from './sound.js';


// "first.ageGroups" belongs to the first group; a page with one group has no such names.
function readGroup(bar) {
    return bar ? Object.fromEntries(Object.entries(getFilters(bar)).map(([key, value]) => [key.split('.').at(-1), value])) : {};
}


export async function openComment(card) {
    const view = card.closest('[data-view]');
    const [first, second] = view.querySelectorAll('[data-filters]');
    const { dialog, body } = openWindow({ title: 'Yapay Zeka Yorumu', text: card.querySelector('h2').textContent, mark: createAgent() });
    body.setAttribute('aria-live', 'polite');
    body.append(createWaiting());

    try {
        const { data } = await api.post('/grafik-yorumu', {
            chartType: card.dataset.chart,
            patientId: view.querySelector('[data-patient]')?.dataset.patient ?? null,
            first: readGroup(first),
            second: readGroup(second)
        });
        if (dialog.isConnected) {
            body.replaceChildren(el('p', { class: 'agent-text' }, data.content));
            play('ready');
        }
    } catch (error) {
        if (!(error instanceof ApiError)) {
            throw error;
        }

        body.replaceChildren(el('p', { class: 'notice tone-danger' }, error.message));
    }
}
