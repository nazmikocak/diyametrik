import { icon } from './elements.js';


/** Writes a value and its note into <app-stat>; isHigher draws the arrow of the note. */
export function setStat(view, name, value, note = '', isHigher = null) {
    const card = view.querySelector(`[data-stat="${name}"]`);
    const text = card.querySelector('.stat__value');
    const line = card.querySelector('.stat__note');
    const unit = text.querySelector('small');
    text.replaceChildren(value);
    if (unit) {
        text.append(unit);
    }

    line.className = `stat__note${isHigher === null ? '' : isHigher ? ' stat__note--higher' : ' stat__note--lower'}`;
    line.replaceChildren(...(isHigher === null ? [] : [icon(isHigher ? 'trend-up' : 'trend-down')]), note);
}
