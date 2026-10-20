// Shows the hidden date input of <app-input> as a button and opens the calendar of the site.

import { el, icon, iconButton } from './elements.js';
import { closePopup, openPanel } from './popup.js';

const YEARS = 12;
const longDate = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' });
const monthName = new Intl.DateTimeFormat('tr-TR', { month: 'long' });
const dayName = new Intl.DateTimeFormat('tr-TR', { weekday: 'short' });

// The value of the input is a day without a time zone, so it is never read as UTC.
const toDate = value => {
    const [year, month, day] = value.split('-').map(Number);
    return new Date(year, month - 1, day);
};
const toValue = date => [date.getFullYear(), date.getMonth() + 1, date.getDate()].map(part => String(part).padStart(2, '0')).join('-');
const addDays = (date, days) => new Date(date.getFullYear(), date.getMonth(), date.getDate() + days);
// The last day of a shorter month is taken when the day does not exist there.
const addMonths = (date, months) => new Date(date.getFullYear(), date.getMonth() + months,
    Math.min(date.getDate(), new Date(date.getFullYear(), date.getMonth() + months + 1, 0).getDate()));


function showValue(input) {
    const button = input.parentElement.querySelector('button');
    button.firstElementChild.textContent = input.value ? longDate.format(toDate(input.value)) : 'Seçin';
}


function openCalendar(input, button) {
    const today = toValue(new Date());
    const isOutside = date => (input.min && toValue(date) < input.min) || (input.max && toValue(date) > input.max);
    const panel = el('div', { class: 'popup calendar', role: 'dialog', 'aria-label': 'Takvim' });
    let view = 'days';
    let active = toDate(input.value || (input.max && input.max < today ? input.max : today));

    const pick = date => {
        input.value = toValue(date);
        input.dispatchEvent(new Event('change', { bubbles: true }));
        closePopup(true);
    };

    const cell = (text, date, isSelected, onclick, isDisabled) => el('button', {
        type: 'button',
        class: 'calendar__cell',
        'aria-label': view === 'days' ? longDate.format(date) : null,
        'aria-pressed': String(isSelected),
        'aria-current': view === 'days' && toValue(date) === today ? 'date' : null,
        disabled: isDisabled ? '' : null,
        tabindex: isSelected || view !== 'days' ? null : '-1',
        onclick
    }, text);

    const change = (nextView, date) => {
        view = nextView;
        active = date;
        draw();
    };

    const drawDays = () => {
        const first = new Date(active.getFullYear(), active.getMonth(), 1);
        const start = addDays(first, -((first.getDay() + 6) % 7));
        const count = new Date(active.getFullYear(), active.getMonth() + 1, 0).getDate();
        const names = Array.from({ length: 7 }, (_, index) => el('span', {}, dayName.format(addDays(start, index))));
        const gaps = Array.from({ length: (first.getDay() + 6) % 7 }, () => el('span', {}));
        const days = Array.from({ length: count }, (_, index) => {
            const date = addDays(first, index);
            const day = cell(String(index + 1), date, toValue(date) === input.value, () => pick(date), isOutside(date));
            if (index + 1 === active.getDate()) {
                day.dataset.active = '';
                day.removeAttribute('tabindex');
            }

            return day;
        });
        return el('div', { class: 'calendar__grid' }, ...names, ...gaps, ...days);
    };

    const drawWide = (count, getText, getDate, isActive, nextView) => el('div', { class: 'calendar__grid calendar__grid--wide' },
        ...Array.from({ length: count }, (_, index) => {
            const date = getDate(index);
            const item = cell(getText(date), date, isActive(date), () => change(nextView, date), false);
            if (isActive(date)) {
                item.dataset.active = '';
            }

            return item;
        }));

    function draw() {
        const firstYear = active.getFullYear() - active.getFullYear() % YEARS;
        const step = { days: 1, months: 12, years: 12 * YEARS }[view];
        const title = {
            days: `${monthName.format(active)} ${active.getFullYear()}`,
            months: String(active.getFullYear()),
            years: `${firstYear} - ${firstYear + YEARS - 1}`
        }[view];
        const grid = {
            days: drawDays,
            months: () => drawWide(12, date => monthName.format(date), index => addMonths(active, index - active.getMonth()), date => date.getMonth() === active.getMonth(), 'days'),
            years: () => drawWide(YEARS, date => String(date.getFullYear()), index => addMonths(active, (firstYear + index - active.getFullYear()) * 12), date => date.getFullYear() === active.getFullYear(), 'months')
        }[view]();

        panel.replaceChildren(
            el('div', { class: 'calendar__header' },
                iconButton('chevron-left', 'Önceki', () => change(view, addMonths(active, -step))),
                el('button', { type: 'button', class: 'button button--quiet', onclick: () => change(view === 'days' ? 'years' : 'days', active) }, title),
                iconButton('chevron-right', 'Sonraki', () => change(view, addMonths(active, step)))),
            grid);
        panel.querySelector('[data-active]')?.focus({ preventScroll: true });
    }

    panel.addEventListener('keydown', event => {
        if (event.key === 'Tab') {
            // Tab walks through the buttons of the calendar instead of closing it.
            event.stopPropagation();
            return;
        }

        const row = view === 'days' ? 7 : 3;
        const steps = { ArrowLeft: -1, ArrowRight: 1, ArrowUp: -row, ArrowDown: row }[event.key];
        const pages = { PageUp: -1, PageDown: 1 }[event.key];
        if (!steps && !pages) {
            return;
        }

        event.preventDefault();
        event.stopPropagation();
        change(view, view === 'days'
            ? steps ? addDays(active, steps) : addMonths(active, pages)
            : addMonths(active, (steps ?? pages * YEARS) * (view === 'years' ? 12 : 1)));
    });
    panel.addEventListener('focusout', event => {
        if (event.relatedTarget && !panel.contains(event.relatedTarget)) {
            closePopup();
        }
    });

    if (openPanel(button, panel)) {
        draw();
    }
}


export function initDates() {
    const showAll = () => document.querySelectorAll('[data-date] input').forEach(showValue);
    showAll();
    document.addEventListener('page:open', showAll);
    document.addEventListener('change', event => event.target.closest('[data-date]') && showValue(event.target));
    // The values change after the event.
    document.addEventListener('reset', () => setTimeout(showAll));
    document.addEventListener('click', event => {
        const button = event.target.closest('[data-date] > button');
        if (button) {
            openCalendar(button.parentElement.querySelector('input'), button);
        }
    });
}
