// Opens the pages of the application without a reload: the cards slide to their new places and the sound is not cut.
// A page names its script with data-page; pages/{name}.js exports open(view, signal).

import { getPage } from './api.js';
import { openLayout } from './layout.js';
import { closePopup } from './popup.js';
import { placePins } from './pins.js';
import { moveMark, selectLink } from './side-menu.js';
import { play } from './sound.js';

const DURATION = 560;
const STEP = 22;
const EASING = 'cubic-bezier(.65, 0, .15, 1)';

let controller = new AbortController();
let order = 0;
let path = location.pathname;


const getView = () => document.querySelector('[data-view]');
const getCards = view => [...view.querySelectorAll('.grid > .card, .grid-stack-item-content > .card')];


async function startPage() {
    controller.abort();
    controller = new AbortController();
    const view = getView();
    const name = view?.dataset.page;
    if (name) {
        const module = await import(`/js/pages/${name}.js`);
        await module.open(view, controller.signal);
    }
}


function animate(view, oldBoxes) {
    if (matchMedia('(prefers-reduced-motion: reduce)').matches) {
        return;
    }

    getCards(view).forEach((card, index) => {
        const box = card.getBoundingClientRect();
        const old = oldBoxes[index];
        const timing = { duration: DURATION, delay: index * STEP, easing: EASING, fill: 'backwards' };
        const from = old
            ? { transformOrigin: '0 0', transform: `translate(${old.x - box.x}px, ${old.y - box.y}px) scale(${old.width / box.width}, ${old.height / box.height})` }
            : { opacity: 0, transform: 'translateY(26px) scale(.96)' };
        card.animate([from, old ? { transformOrigin: '0 0', transform: 'none' } : { opacity: 1, transform: 'none' }], timing);
        card.classList.add('card--sweep');
        for (const child of card.children) {
            child.animate(
                [{ opacity: 0, filter: 'blur(6px)' }, { opacity: 0, filter: 'blur(6px)', offset: .45 }, { opacity: 1, filter: 'none' }],
                { duration: 820, delay: index * STEP, fill: 'backwards' });
        }
    });
}


async function openPage(url, isBack) {
    const current = ++order;
    const next = await getPage(url);
    if (current !== order) {
        return;
    }

    const view = next?.querySelector('[data-view]');
    if (!view) {
        location.href = url;
        return;
    }

    closePopup();
    const oldBoxes = getCards(getView()).map(card => card.getBoundingClientRect());
    if (!isBack) {
        history.pushState(null, '', url);
        scrollTo(0, 0);
    }

    document.title = next.title;
    getView().replaceWith(document.adoptNode(view));
    placePins(view);
    openLayout(view);
    moveMark(selectLink(location.pathname));
    document.dispatchEvent(new CustomEvent('page:open'));
    animate(view, oldBoxes);
    // The movement has to be on the screen before the charts take the processor.
    await new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
    if (current !== order) {
        return;
    }

    view.querySelector('h1')?.setAttribute('tabindex', '-1');
    view.querySelector('h1')?.focus({ preventScroll: true });
    await startPage();
}


/** Opens a page from a place that is not a link, such as a point of a chart. Resolves when the page is filled. */
export function navigateTo(url) {
    play('navigate');
    path = new URL(url, location.href).pathname;
    return openPage(url, false);
}


export function initNavigation() {
    placePins(getView());
    openLayout(getView());
    document.addEventListener('click', event => {
        const link = event.target.closest('a[data-navigate]');
        if (!link || event.defaultPrevented || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) {
            return;
        }

        event.preventDefault();
        if (link.getAttribute('aria-current') !== 'page' || link.pathname !== location.pathname) {
            path = link.pathname;
            openPage(link.href, false);
        }
    });

    addEventListener('popstate', () => {
        if (location.pathname !== path) {
            path = location.pathname;
            openPage(location.href, true);
        }
    });

    startPage();
}
