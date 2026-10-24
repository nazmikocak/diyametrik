// Shows a new visitor what the panel can do, once. The seen tour is remembered in the browser.

import { el } from './elements.js';

const KEY = 'tour';
const DELAY = 1200;
const GAP = 8;
const STEPS = [
    ['[data-filters]', 'Hastaları Süzün', 'Yaş, glikoz veya risk grubu seçin. Bütün kartlar seçiminize göre değişir.'],
    ['[data-chart="GlucoseByAge"] [data-chart-menu]', 'Grafiği Yorumlatın', 'Her grafiğin menüsünden yapay zeka yorumu alabilir, grafiği kaydedebilirsiniz.'],
    ['.grid-stack [data-chart="RiskDistribution"] .card__header', 'Panelinizi Kurun', 'Kartları başlığından tutup taşıyın, köşesinden büyütün.'],
    ['[data-chat-toggle]', 'Veriye Sorun', 'Panelde olmayan bir şeyi yazıyla sorun. Yapay zeka cevabı ve grafiğini hazırlar.']
];


export function startTour(signal) {
    // A visitor who came to ask a question sees the tour another time.
    if (localStorage.getItem(KEY) || document.querySelector('[data-chat]:not([hidden])')) {
        return;
    }

    const timer = setTimeout(() => openTour(signal), DELAY);
    signal.addEventListener('abort', () => clearTimeout(timer));
}


function openTour(signal) {
    // The cards cannot be moved on a narrow screen, so that step is left out there.
    const steps = STEPS.map(([selector, title, text]) => ({ target: document.querySelector(selector), title, text })).filter(step => step.target);
    const controller = new AbortController();
    const others = [...document.body.children];
    let index = 0;

    const title = el('h2', { id: 'tour-title' });
    const text = el('p', { id: 'tour-text' });
    const count = el('small');
    const next = el('button', { type: 'button', class: 'button', onclick: () => index + 1 < steps.length ? show(index + 1) : close() });
    const skip = el('button', { type: 'button', class: 'button button--quiet', onclick: close }, 'Turu Geç');
    const mark = el('div', { class: 'tour__mark' });
    const box = el('div', { class: 'tour__box' }, title, text, el('div', { class: 'tour__actions' }, count, skip, next));
    const tour = el('div', { class: 'tour', role: 'dialog', 'aria-modal': 'true', 'aria-labelledby': 'tour-title', 'aria-describedby': 'tour-text', popover: 'manual' }, mark, box);


    function close() {
        controller.abort();
        localStorage.setItem(KEY, 'seen');
        others.forEach(element => element.inert = false);
        tour.remove();
    }


    function place() {
        const target = steps[index].target.getBoundingClientRect();
        mark.style.cssText = `left:${target.left - GAP}px;top:${target.top - GAP}px;width:${target.width + 2 * GAP}px;height:${target.height + 2 * GAP}px`;
        const isBelow = target.bottom + 3 * GAP + box.offsetHeight < innerHeight;
        box.style.left = `${Math.max(12, Math.min(innerWidth - box.offsetWidth - 12, target.left - GAP))}px`;
        box.style.top = `${isBelow ? target.bottom + 2 * GAP : Math.max(12, target.top - 2 * GAP - box.offsetHeight)}px`;
    }


    function show(step) {
        index = step;
        title.textContent = steps[step].title;
        text.textContent = steps[step].text;
        count.textContent = `${step + 1} / ${steps.length}`;
        next.textContent = step + 1 < steps.length ? 'Sonraki' : 'Bitir';
        steps[step].target.scrollIntoView({ block: 'center' });
        place();
        next.focus({ preventScroll: true });
    }


    others.forEach(element => element.inert = true);
    document.body.append(tour);
    tour.showPopover();
    show(0);
    addEventListener('resize', place, { signal: controller.signal });
    addEventListener('scroll', place, { signal: controller.signal, passive: true, capture: true });
    tour.addEventListener('keydown', event => event.key === 'Escape' && close(), { signal: controller.signal });
    signal.addEventListener('abort', close, { signal: controller.signal });
}
