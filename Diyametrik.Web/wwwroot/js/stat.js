import { formatNumber } from './chart.js';
import { el, icon } from './elements.js';

const small = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 2 });
const average = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });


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


/** Writes a stat of the agent into an empty card, with the same parts as <app-stat>. */
export function drawAnswerStat(card, { title, unit, isPercent, points, diabeticValue }) {
    const [{ value }] = points;
    // One decimal would hide most of a number below 1, such as the pedigree score. Only averages and rates have a difference.
    const format = !isPercent && Math.abs(value) < 1 ? small.format : diabeticValue === null ? formatNumber : average.format;
    card.replaceChildren(
        el('span', { class: 'stat__label' }, title),
        el('strong', { class: 'stat__value' }, `${isPercent ? '%' : ''}${format(value)}`, unit && el('small', {}, unit)));
    if (diabeticValue === null) {
        return;
    }

    const isHigher = diabeticValue >= value;
    card.append(el('span', { class: `stat__note stat__note--${isHigher ? 'higher' : 'lower'}` },
        icon(isHigher ? 'trend-up' : 'trend-down'),
        `Diyabetlilerde ${isHigher ? '+' : '-'}${format(Math.abs(diabeticValue - value))}${isPercent ? ' puan' : ''}`));
}
