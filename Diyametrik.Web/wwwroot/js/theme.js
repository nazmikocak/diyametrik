import { icon } from './elements.js';


function showState() {
    const isDark = document.documentElement.dataset.theme === 'dark';
    for (const button of document.querySelectorAll('[data-theme-toggle]')) {
        const label = isDark ? 'Açık Tema' : 'Koyu Tema';
        button.setAttribute('aria-label', label);
        button.dataset.tip = label;
        button.replaceChildren(icon(isDark ? 'sun' : 'moon'));
    }
}


/** Binds data-theme-toggle. Charts are drawn on a canvas, so they listen to "theme:change". */
export function initTheme() {
    showState();
    document.addEventListener('page:open', showState);
    document.addEventListener('click', event => {
        if (!event.target.closest('[data-theme-toggle]')) {
            return;
        }

        const root = document.documentElement;
        root.dataset.theme = root.dataset.theme === 'dark' ? 'light' : 'dark';
        localStorage.setItem('theme', root.dataset.theme);
        showState();
        document.dispatchEvent(new CustomEvent('theme:change'));
    });
}
