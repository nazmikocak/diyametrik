// The agent's mark and its waiting line, used by the chat and the chart comments.

import { el } from './elements.js';


export function createAgent(isThinking = false) {
    const agent = document.querySelector('[data-chat] .agent').cloneNode(true);
    agent.classList.toggle('agent--thinking', isThinking);
    return agent;
}


export function createWaiting(text = 'Veriye bakıyorum') {
    return el('p', { class: 'agent-waiting' }, createAgent(true), el('span', {}, text));
}
