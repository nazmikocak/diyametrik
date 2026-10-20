// Shows data-tip="Title|line|line" beside the pointer, or beside the element that has the keyboard focus.

import { el } from './elements.js';

let tooltip = null;


export function createTip(text) {
    const [title, ...lines] = text.split('|');
    return [el('b', {}, title), ...lines.map(line => el('span', {}, line))];
}


function hide() {
    tooltip?.remove();
    tooltip = null;
}


function show(element, x, y) {
    if (!tooltip) {
        tooltip = el('div', { class: 'tooltip', popover: 'manual', role: 'tooltip' });
        document.body.append(tooltip);
        tooltip.showPopover();
    }

    tooltip.replaceChildren(...createTip(element.dataset.tip));
    tooltip.style.left = `${Math.max(8, Math.min(innerWidth - tooltip.offsetWidth - 8, x - tooltip.offsetWidth / 2))}px`;
    tooltip.style.top = `${y - tooltip.offsetHeight - 16 < 8 ? y + 20 : y - tooltip.offsetHeight - 16}px`;
}


export function initTooltips() {
    document.addEventListener('pointermove', event => {
        const element = event.pointerType === 'mouse' ? event.target.closest?.('[data-tip]') : null;
        element ? show(element, event.clientX, event.clientY) : hide();
    });
    document.addEventListener('focusin', event => {
        const element = event.target.closest('[data-tip]');
        if (element?.matches(':focus-visible')) {
            const box = element.getBoundingClientRect();
            show(element, box.left + box.width / 2, box.top);
        }
    });
    document.addEventListener('focusout', hide);
    document.addEventListener('pointerdown', hide);
    document.addEventListener('scroll', hide, { passive: true, capture: true });
}
