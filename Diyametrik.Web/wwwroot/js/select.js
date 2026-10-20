// Shows the hidden select of <app-select> as a list of the site.

import { openPopup } from './popup.js';


function showValue(select) {
    const button = select.parentElement.querySelector('button');
    button.firstElementChild.textContent = select.selectedOptions[0]?.textContent ?? '';
}


export function initSelects() {
    const showAll = () => document.querySelectorAll('[data-select] select').forEach(showValue);
    showAll();
    document.addEventListener('page:open', showAll);
    document.addEventListener('change', event => event.target.closest('[data-select]') && showValue(event.target));
    // The values change after the event.
    document.addEventListener('reset', () => setTimeout(showAll));

    document.addEventListener('click', event => {
        const button = event.target.closest('[data-select] > button');
        if (!button) {
            return;
        }

        const select = button.parentElement.querySelector('select');
        const items = [...select.options].filter(option => option.value !== '')
            .map(option => ({ value: option.value, text: option.textContent, isSelected: option.selected }));
        openPopup(button, items, value => {
            select.value = value;
            select.dispatchEvent(new Event('change', { bubbles: true }));
        });
    });
}
