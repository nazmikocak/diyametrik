// Fills <app-card data-table="Name"> with a list that the server filters, sorts and divides into pages. A page gives only
// its columns:
//
//   createTable(view, signal, {
//       url: '/hastalar/liste',
//       unit: 'hasta',
//       getHref: row => `/hastalar/${row.id}`,
//       columns: [{ title: 'Yaş', sort: 'age', render: row => row.age }]
//   });
//
// getActions(row) gives the buttons at the end of a row. The filters and the search box may be missing. The result has
// "ready", which waits for the first page, and "reload", which reads the open page again.
//
// The search, the sorting and the page number stand in the address beside the filters, so going back shows the same list;
// getListSearch gives them to a link that leads back.

import { api, showError } from './api.js';
import { formatNumber } from './chart.js';
import { el, icon, iconButton } from './elements.js';
import { getFilters } from './filter.js';

const SEARCH_DELAY = 250;
const PAGE_SIZE = 10;


const getKey = path => `list:${path}`;
const readState = () => Object.fromEntries(['search', 'sort', 'direction', 'page'].map(name => [name, new URLSearchParams(location.search).get(name)]));


function writeState(changes) {
    const query = new URLSearchParams(location.search);
    for (const [name, value] of Object.entries(changes)) {
        value ? query.set(name, value) : query.delete(name);
    }

    const text = query.toString().replaceAll('%2C', ',');
    history.replaceState(history.state, '', text ? `?${text}` : location.pathname);
}


/** The search part of the address that a list had when it was last open. */
export const getListSearch = path => sessionStorage.getItem(getKey(path)) ?? '';


export function createTable(view, signal, { url, unit, columns, getHref, getActions }) {
    const card = view.querySelector('[data-table]');
    const bar = view.querySelector('[data-filters]');
    const search = view.querySelector('[data-search]');
    let order = 0;

    const heads = columns.map(({ title, sort, isWide }) => el('th', { scope: 'col', class: isWide ? 'table__cell--wide' : null },
        sort ? el('button', { type: 'button', class: 'table__sort', onclick: () => changeSort(sort) }, title) : title));
    const actionHead = getActions && el('th', { scope: 'col' }, el('span', { class: 'visually-hidden' }, 'İşlemler'));
    const body = el('tbody');
    const count = el('span', { 'aria-live': 'polite' });
    const previous = iconButton('chevron-left', 'Önceki Sayfa', () => changePage(-1));
    const next = iconButton('chevron-right', 'Sonraki Sayfa', () => changePage(1));
    for (const button of [previous, next]) {
        button.classList.replace('button--quiet', 'button--secondary');
    }

    card.replaceChildren(
        el('div', { class: 'table-scroll' }, el('table', { class: 'table', 'aria-label': card.dataset.table }, el('thead', {}, el('tr', {}, ...heads, actionHead)), body)),
        el('div', { class: 'table-pages' }, count, previous, next));


    function changeSort(name) {
        const { sort, direction } = readState();
        writeState({ sort: name, direction: sort === name && direction !== 'desc' ? 'desc' : 'asc', page: null });
        load();
    }


    function changePage(step) {
        const page = Number(readState().page ?? 1) + step;
        writeState({ page: page > 1 ? page : null });
        load();
    }


    function drawRow(row) {
        const cells = columns.map(({ render, isWide }, index) => {
            const content = render(row) ?? 'Yok';
            return el('td', { class: isWide ? 'table__cell--wide' : null }, index === 0 && getHref ? el('a', { href: getHref(row), 'data-navigate': true }, content) : content);
        });
        const actions = getActions && el('td', {}, el('div', { class: 'table__actions' }, ...getActions(row)));
        return el('tr', { class: getHref ? 'table__row--link' : null }, ...cells, actions);
    }


    async function load() {
        const current = ++order;
        const state = readState();
        sessionStorage.setItem(getKey(location.pathname), location.search);
        try {
            const { data, pagination } = await api.get(url, { ...(bar && getFilters(bar)), ...state, pageSize: PAGE_SIZE });
            // A slower answer to an older question must not replace a newer one.
            if (current !== order || signal.aborted) {
                return;
            }

            const pageCount = Math.max(1, Math.ceil(pagination.totalCount / PAGE_SIZE));
            // The address may name a page that the list no longer has.
            if (pagination.page > pageCount) {
                writeState({ page: pageCount > 1 ? pageCount : null });
                await load();
                return;
            }

            heads.forEach((head, index) => {
                const { sort } = columns[index];
                const isSorted = sort && sort === state.sort;
                const isDescending = state.direction === 'desc';
                isSorted ? head.setAttribute('aria-sort', isDescending ? 'descending' : 'ascending') : head.removeAttribute('aria-sort');
                head.querySelector('.icon')?.remove();
                if (isSorted) {
                    head.firstChild.append(icon(isDescending ? 'chevron-down' : 'chevron-up'));
                }
            });
            body.replaceChildren(...data.length ? data.map(drawRow)
                : [el('tr', {}, el('td', { class: 'table__cell--empty', colspan: columns.length + (getActions ? 1 : 0) }, `Uyan ${unit} bulunamadı`))]);
            count.textContent = `${formatNumber(pagination.totalCount)} ${unit}, sayfa ${pagination.page} / ${pageCount}`;
            previous.disabled = pagination.page === 1;
            next.disabled = pagination.page === pageCount;
            card.dataset.isReady = 'true';
        } catch (error) {
            showError(error, 'Liste Yüklenemedi');
        }
    }


    let timer = 0;
    if (search) {
        search.value = readState().search ?? '';
    }

    search?.addEventListener('input', () => {
        clearTimeout(timer);
        timer = setTimeout(() => {
            writeState({ search: search.value.trim(), page: null });
            load();
        }, SEARCH_DELAY);
    });
    signal.addEventListener('abort', () => clearTimeout(timer));
    bar?.addEventListener('filters:change', () => {
        writeState({ page: null });
        load();
    }, { signal });
    // The whole row leads to the page of its link; selecting the text of a row does not.
    body.addEventListener('click', event => {
        if (!event.target.closest('a, button') && getSelection().isCollapsed) {
            event.target.closest('tr')?.querySelector('a[data-navigate]')?.click();
        }
    });

    return { ready: load(), reload: load };
}
