// Keeps the choices of <app-filters> in the address and tells the page with "filters:change" on the bar.

import { closePopup, openPopup } from './popup.js';


function getKey(bar, button) {
    const { filters: prefix } = bar.dataset;
    const { filter: name } = button.dataset;
    return prefix ? `${prefix}${name[0].toUpperCase()}${name.slice(1)}` : name;
}


function readChoices(bar, button) {
    return new URLSearchParams(location.search).get(getKey(bar, button))?.split(',').filter(Boolean) ?? [];
}


function writeChoices(entries) {
    const query = new URLSearchParams(location.search);
    for (const [key, values] of entries) {
        values.length ? query.set(key, values.join(',')) : query.delete(key);
    }

    const text = query.toString().replaceAll('%2C', ',');
    history.replaceState(history.state, '', text ? `?${text}` : location.pathname);
}


function showState(bar) {
    let total = 0;
    for (const button of bar.querySelectorAll('[data-filter]')) {
        const values = readChoices(bar, button);
        const count = button.querySelector('.filters__count');
        const names = [...button.querySelector('template').content.children].filter(option => values.includes(option.value)).map(option => option.textContent);
        total += values.length;
        count.textContent = values.length;
        count.hidden = values.length === 0;
        if (names.length) {
            button.dataset.tip = [button.dataset.label, ...names].join('|');
        } else {
            delete button.dataset.tip;
        }
    }

    bar.querySelector('.filters__clear').disabled = total === 0;
}


function announce(bar) {
    showState(bar);
    bar.dispatchEvent(new CustomEvent('filters:change', { bubbles: true, detail: getFilters(bar) }));
}


/** The choices as { ageGroups: 'From21To30,From61' }, ready to be sent as a query. */
export function getFilters(bar) {
    return Object.fromEntries([...bar.querySelectorAll('[data-filter]')]
        .map(button => [button.dataset.filter, readChoices(bar, button).join(',')])
        .filter(([, value]) => value));
}


/** Chooses one option from outside, for example by pressing a part of a chart; a second press removes it. */
export function toggleFilter(bar, name, value) {
    const button = bar.querySelector(`[data-filter="${name}"]`);
    const values = readChoices(bar, button);
    writeChoices([[getKey(bar, button), values.includes(value) ? values.filter(item => item !== value) : [...values, value]]]);
    announce(bar);
}


export function initFilters() {
    const showAll = () => document.querySelectorAll('[data-filters]').forEach(showState);
    showAll();
    document.addEventListener('page:open', showAll);

    document.addEventListener('click', event => {
        const bar = event.target.closest('[data-filters]');
        const button = event.target.closest('[data-filter]');
        if (bar && event.target.closest('.filters__clear')) {
            closePopup();
            writeChoices([...bar.querySelectorAll('[data-filter]')].map(item => [getKey(bar, item), []]));
            announce(bar);
        } else if (button) {
            const values = readChoices(bar, button);
            const items = [...button.querySelector('template').content.children]
                .map(option => ({ value: option.value, text: option.textContent, note: option.dataset.note, isSelected: values.includes(option.value) }));
            openPopup(button, items, value => toggleFilter(bar, button.dataset.filter, value), { isMultiple: true, sound: 'select' });
        }
    });
}
