// The only drop-down list of the site: filters, select fields and chart menus open it.

import { el, icon } from './elements.js';

let popup = null;
let anchor = null;


function place() {
    if (!anchor?.isConnected) {
        closePopup();
        return;
    }

    const box = anchor.getBoundingClientRect();
    if (box.bottom < 0 || box.top > innerHeight) {
        closePopup();
        return;
    }

    const isBelow = box.bottom + popup.offsetHeight + 12 < innerHeight || box.top < popup.offsetHeight;
    popup.style.left = `${Math.max(8, Math.min(innerWidth - popup.offsetWidth - 8, box.left))}px`;
    popup.style.top = `${isBelow ? box.bottom + 6 : box.top - popup.offsetHeight - 6}px`;
}


export function closePopup(returnFocus = false) {
    if (!popup) {
        return;
    }

    const opener = anchor;
    popup.remove();
    popup = null;
    anchor = null;
    opener.setAttribute('aria-expanded', 'false');
    if (returnFocus) {
        opener.focus();
    }
}


/** Shows an element under a button; gives back false when it was open there and has been closed instead. */
export function openPanel(button, panel) {
    const isSame = anchor === button;
    closePopup();
    if (isSame) {
        return false;
    }

    anchor = button;
    popup = panel;
    popup.setAttribute('popover', 'manual');
    // Everything outside an open window is closed to the user, so the panel has to be inside it.
    (button.closest('dialog') ?? document.fullscreenElement ?? document.body).append(popup);
    popup.showPopover();
    button.setAttribute('aria-expanded', 'true');
    place();
    return true;
}


/** Changes the small numbers of the list that is open under a button. */
export function setNotes(button, notes) {
    if (anchor === button) {
        [...popup.children].forEach((row, index) => row.querySelector('small')?.replaceChildren(notes[index]));
    }
}


/**
 * Opens the list under a button, or closes it when it is already open there. Items are
 * { value, text, icon, note, isSelected, sound }; onPick gets the value. With isMultiple the list stays open.
 */
export function openPopup(button, items, onPick, { isMenu = false, isMultiple = false, sound = null } = {}) {
    const list = el('div', {
        class: 'popup',
        role: isMenu ? 'menu' : 'listbox',
        'aria-multiselectable': isMultiple ? 'true' : null,
        'aria-label': button.dataset.label ?? button.getAttribute('aria-label') ?? button.textContent.trim()
    }, ...items.map(item => {
        const row = el('button', {
            type: 'button',
            class: 'popup__item',
            role: isMenu ? 'menuitem' : 'option',
            'aria-selected': isMenu ? null : String(Boolean(item.isSelected)),
            'data-sound': item.sound ?? sound,
            onclick: () => {
                if (isMultiple) {
                    row.setAttribute('aria-selected', String(row.getAttribute('aria-selected') !== 'true'));
                } else {
                    closePopup(true);
                }

                onPick(item.value);
            }
        },
        isMultiple ? el('span', { class: 'popup__check' }, icon('check')) : item.icon ? icon(item.icon) : null,
        el('span', {}, item.text),
        item.note ? el('small', {}, item.note) : null);
        return row;
    }));

    if (openPanel(button, list)) {
        (list.querySelector('[aria-selected="true"]') ?? list.firstElementChild)?.focus({ preventScroll: true });
    }
}


export function initPopups() {
    addEventListener('resize', () => popup && place());
    document.addEventListener('scroll', event => popup && !popup.contains(event.target) && place(), { passive: true, capture: true });
    document.addEventListener('pointerdown', event => {
        if (popup && !popup.contains(event.target) && !anchor.contains(event.target)) {
            closePopup();
        }
    });

    document.addEventListener('keydown', event => {
        if (!popup) {
            return;
        }

        const items = [...popup.children];
        const index = items.indexOf(document.activeElement);
        const target = {
            ArrowDown: items[(index + 1) % items.length],
            ArrowUp: items[(index - 1 + items.length) % items.length],
            Home: items[0],
            End: items.at(-1)
        }[event.key];

        if (target) {
            event.preventDefault();
            target.focus();
        } else if (event.key === 'Escape') {
            event.preventDefault();
            closePopup(true);
        } else if (event.key === 'Tab') {
            closePopup(true);
        }
    });
}
