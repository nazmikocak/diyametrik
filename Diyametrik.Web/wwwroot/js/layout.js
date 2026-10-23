// Lets the user move and resize the cards of <div class="grid" data-layout="{name}"> and remembers their places in the
// browser. On a narrow screen the cards stay in the plain grid, because dragging would fight with scrolling.

import { GridStack } from '/lib/gridstack/gridstack.js';
import { iconButton } from './elements.js';

const CELL = 23;
const MARGIN = 6;
const MINIMUM = { stat: { w: 2, h: 6 }, chart: { w: 3, h: 11 } };
const wide = matchMedia('(min-width: 1001px)');

let grid = null;
let element = null;
let cards = [];
let reset = null;


const getKey = () => `layout:${element.dataset.layout}`;


function readLayout() {
    try {
        return JSON.parse(localStorage.getItem(getKey())) ?? [];
    } catch {
        return [];
    }
}


function showReset() {
    reset.hidden = !grid || localStorage.getItem(getKey()) === null;
}


function close() {
    if (!grid) {
        return;
    }

    grid.destroy(false);
    grid = null;
    // GridStack sorts the elements by their places; the plain grid needs the first order.
    element.replaceChildren(...cards);
    element.removeAttribute('style');
    element.className = 'grid';
}


function open() {
    const saved = readLayout();
    element.replaceChildren();
    for (const card of cards) {
        const id = card.dataset.stat ?? card.dataset.chart;
        const kind = card.dataset.stat ? 'stat' : 'chart';
        const place = saved.find(item => item.id === id);
        const item = document.createElement('div');
        const content = document.createElement('div');
        item.className = 'grid-stack-item';
        content.className = 'grid-stack-item-content';
        const values = {
            id,
            x: place?.x,
            y: place?.y,
            w: place?.w ?? card.className.match(/grid__(\d+)/)[1],
            h: place?.h ?? card.dataset.rows,
            'min-w': MINIMUM[kind].w,
            'min-h': MINIMUM[kind].h
        };
        for (const [name, value] of Object.entries(values)) {
            if (value !== undefined) {
                item.setAttribute(`gs-${name}`, value);
            }
        }

        content.append(card);
        item.append(content);
        element.append(item);
    }

    element.className = 'grid-stack';
    grid = GridStack.init({ cellHeight: CELL, margin: MARGIN, handle: '.card__header, .stat__label', animate: false, resizable: { handles: 'se' } }, element);
    // The first placement must not slide; later ones do.
    requestAnimationFrame(() => grid?.setAnimation(true));
    grid.on('dragstop resizestop', () => {
        localStorage.setItem(getKey(), JSON.stringify(grid.save(false).map(({ id, x, y, w, h }) => ({ id, x, y, w, h }))));
        showReset();
    });
}


/** Called after a page is placed and before it moves, so the cards start from their real places. */
export function openLayout(view) {
    grid?.destroy(false);
    grid = null;
    element = view?.querySelector('[data-layout]') ?? null;
    if (!element) {
        return;
    }

    cards = [...element.children];
    reset = iconButton('reset', 'Düzeni Sıfırla', () => {
        localStorage.removeItem(getKey());
        close();
        open();
        showReset();
    });
    reset.classList.replace('button--quiet', 'button--secondary');
    view.querySelector('[data-theme-toggle]').before(reset);
    if (wide.matches) {
        open();
    }

    showReset();
}


/** Adds or removes cards while the page is open; "change" gets the element that holds them. */
export function changeCards(change) {
    if (!element?.isConnected) {
        return;
    }

    const isOpen = grid !== null;
    close();
    change(element);
    cards = [...element.children];
    if (isOpen) {
        open();
    }

    showReset();
}


export function initLayout() {
    wide.addEventListener('change', () => {
        if (element?.isConnected) {
            close();
            if (wide.matches) {
                open();
            }

            showReset();
        }
    });
}
