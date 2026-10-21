// Keeps the choices of <app-filters> in the address and tells the page with "filters:change" on the bar.

import { closePopup, openPopup, setNotes } from './popup.js';


function getKey(bar, button) {
    const { filters: prefix } = bar.dataset;
    const { filter: name } = button.dataset;
    // ASP.NET Core reads "first.ageGroups" into the "First" part of the request.
    return prefix ? `${prefix}.${name}` : name;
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
    const chosen = [];
    let total = 0;
    for (const button of bar.querySelectorAll('[data-filter]')) {
        const values = readChoices(bar, button);
        const count = button.querySelector('.filters__count');
        const names = [...button.querySelector('template').content.children].filter(option => values.includes(option.value)).map(option => option.textContent);
        total += values.length;
        count.textContent = values.length;
        count.hidden = values.length === 0;
        if (names.length) {
            chosen.push(`${button.dataset.label}: ${names.join(', ')}`);
            button.dataset.tip = [button.dataset.label, ...names].join('|');
        } else {
            delete button.dataset.tip;
        }
    }

    bar.querySelector('.filters__clear').disabled = total === 0;
    const title = bar.querySelector('.filters__header h2');
    if (title) {
        title.textContent = chosen.join(', ') || 'Bütün Hastalar';
    }
}


function announce(bar) {
    showState(bar);
    bar.dispatchEvent(new CustomEvent('filters:change', { bubbles: true, detail: getFilters(bar) }));
}


/** The choices as { ageGroups: 'From21To30,From61' }, ready to be sent as a query. */
export function getFilters(bar) {
    return Object.fromEntries([...bar.querySelectorAll('[data-filter]')]
        .map(button => [getKey(bar, button), readChoices(bar, button).join(',')])
        .filter(([, value]) => value));
}


/** Chooses the options of one filter without telling the page. */
export function setFilter(bar, name, values) {
    writeChoices([[getKey(bar, bar.querySelector(`[data-filter="${name}"]`)), values]]);
    showState(bar);
}


/** Writes beside each option how many patients it would show; an option without a count shows nobody. */
export function setCounts(bar, counts) {
    for (const button of bar.querySelectorAll('[data-filter]')) {
        const options = [...button.querySelector('template').content.children];
        for (const option of options) {
            option.dataset.note = counts.find(item => item.filterName.toLowerCase() === button.dataset.filter.toLowerCase()
                && item.filterValue === option.value)?.patientCount ?? 0;
        }

        setNotes(button, options.map(option => option.dataset.note));
    }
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
