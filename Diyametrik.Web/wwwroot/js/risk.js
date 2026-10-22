// The names, colors and shapes of the risk groups. The server decides the group; nothing here calculates it.

import { el, icon } from './elements.js';

export const RISKS = {
    Low: { name: 'Düşük', color: 'risk-low', symbol: 'circle' },
    Medium: { name: 'Orta', color: 'risk-medium', symbol: 'triangle' },
    High: { name: 'Yüksek', color: 'risk-high', symbol: 'diamond' }
};

const getClass = level => `risk ${RISKS[level].color.replace('risk-', 'risk--')}`;

export const getRiskName = level => RISKS[level].name;
/** 0.349 becomes %35; a group without patients has no share. */
export const formatPercent = share => share === null ? 'Yok' : `%${Math.round(share * 100)}`;


export function createRiskName(level) {
    return el('span', { class: getClass(level) }, icon(RISKS[level].color), RISKS[level].name);
}


/** The percent of a risk with a small bar, for the rows of a table. */
export function createRiskMeter(level, score) {
    const bar = el('i', { class: 'risk__bar' });
    bar.style.setProperty('--risk-score', `${score * 100}%`);
    return el('span', { class: getClass(level), 'data-tip': `${RISKS[level].name} risk` }, icon(RISKS[level].color), bar, formatPercent(score));
}
