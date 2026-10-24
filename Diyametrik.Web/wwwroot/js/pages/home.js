import { drawAnswerChart } from '../answer-chart.js';
import { drawChart, formatNumber, saveChart } from '../chart.js';
import { el } from '../elements.js';
import { AGES, ANSWERS, AVERAGES, BMI_RANGES, RATES } from '../examples.js';
import { drawHexagons, fillHexagon } from '../hexagon.js';
import { openPeople } from '../people.js';
import { openSimulator } from '../simulator.js';

const TILE_ORDERS = 3;
const TILE_TIME = 2200;
// The text of a cell changes its color with the strength of the cell.
const MIDDLE_RATE = .4;
const STRONG_RATE = .55;


// One button of the group is pressed at a time; onPick gets its place.
function bindChoice(group, onPick) {
    const buttons = [...group.children];
    group.addEventListener('click', event => {
        const index = buttons.indexOf(event.target.closest('button'));
        if (index >= 0) {
            buttons.forEach((button, place) => button.setAttribute('aria-pressed', String(place === index)));
            onPick(index, buttons[index]);
        }
    });
}


function describeBmi(range) {
    if (range === '25 altı') {
        return "25'in altında";
    }

    return range === '40+' ? '40 veya üstünde' : `${range} arasında`;
}


function showRates(view) {
    const table = view.querySelector('[data-rates]');
    const sentence = view.querySelector('[data-rate-sentence]');
    const cells = [];

    const pick = (cell, row, column) => {
        const [diabetic, total] = RATES[row][column];
        cells.forEach(item => item.setAttribute('aria-pressed', String(item === cell)));
        sentence.textContent = `${AGES[row]} yaşında, vücut kitle indeksi ${describeBmi(BMI_RANGES[column])} olan ${total} kişiden ${diabetic} tanesi diyabetli.`;
    };

    table.append(el('span', {}, 'Yaş'), ...BMI_RANGES.map(range => el('span', {}, range)));
    RATES.forEach((values, row) => {
        table.append(el('span', {}, AGES[row]));
        values.forEach(([diabetic, total], column) => {
            const rate = diabetic / total;
            const cell = el('button', {
                type: 'button',
                class: `rates__cell${rate > STRONG_RATE ? ' rates__cell--strong' : rate > MIDDLE_RATE ? ' rates__cell--middle' : ''}`,
                'data-tip': `Diyabetli oranı: %${Math.round(rate * 100)}|${AGES[row]} yaş, indeks ${BMI_RANGES[column]}|${total} kişiden ${diabetic}`,
                onclick: () => pick(cell, row, column)
            }, `%${Math.round(rate * 100)}`);
            cell.style.setProperty('--rate', `${Math.min(100, 7 + rate * 125)}%`);
            cells.push(cell);
            table.append(cell);
        });
    });
    pick(cells[4], 0, 4);
}


function showAverages(card) {
    const groups = ['Diyabetli', 'Diyabetli değil'];
    drawChart(card, {
        kind: 'pairs',
        data: { groups, rows: AVERAGES.map(row => ({ ...row, texts: row.values.map(formatNumber) })) },
        table: [['Ölçüm', ...groups], ...AVERAGES.map(({ name, values }) => [name, ...values])]
    });
}


function openFeatures(view, signal) {
    const features = [...view.querySelectorAll('[data-feature]')];
    const averages = view.querySelector('[data-averages]');
    const tiles = view.querySelector('[data-tiles]');

    showRates(view);
    bindChoice(view.querySelector('[data-features]'), index => {
        features.forEach((feature, place) => feature.hidden = place !== index);
        if (features[index] === averages) {
            showAverages(averages);
        }
    });

    if (!matchMedia('(prefers-reduced-motion: reduce)').matches) {
        const timer = setInterval(() => {
            if (tiles.offsetParent) {
                tiles.dataset.order = (Number(tiles.dataset.order) + 1) % TILE_ORDERS;
            }
        }, TILE_TIME);
        signal.addEventListener('abort', () => clearInterval(timer));
    }
}


function showExample(root, question, { text, chart }) {
    const figure = el('figure', { class: 'chat__chart' }, el('h2', {}, chart.title), el('div', { class: 'chart', role: 'img', 'aria-label': chart.title }));
    root.replaceChildren(
        el('p', { class: 'chat__question' }, question),
        el('div', { class: 'chat__answer' },
            el('p', {}, text),
            figure,
            el('div', { class: 'chat__actions' },
                el('a', { class: 'button', href: '/panel#sohbet' }, 'Kendi Sorunuzu Sorun'),
                el('button', { type: 'button', class: 'button button--secondary', onclick: () => saveChart(figure) }, 'Kaydet'))));
    drawAnswerChart(figure, chart);
}


function openExamples(view) {
    const questions = view.querySelector('[data-examples]');
    const root = view.querySelector('[data-example]');
    bindChoice(questions, (index, button) => showExample(root, button.textContent, ANSWERS[index]));
    showExample(root, questions.firstElementChild.textContent, ANSWERS[0]);
}


function openFindings(view, signal) {
    const canvas = view.querySelector('[data-findings-hexagon]');
    let open = null;
    bindChoice(view.querySelector('[data-findings]'), (_, button) => {
        // Pressing the open one again brings the logo back.
        open = open === button ? null : button;
        button.setAttribute('aria-pressed', String(open !== null));
        fillHexagon(canvas, open ? Number(button.dataset.shareValue) : 0, signal);
    });
}


export async function open(view, signal) {
    const simulator = view.querySelector('[data-simulator]');
    drawHexagons(view, signal);
    openFeatures(view, signal);
    openExamples(view);
    openFindings(view, signal);
    await Promise.all([
        openPeople(view, signal),
        openSimulator(simulator, `/hastalar/${simulator.dataset.simulator}`, {
            risk: simulator.querySelector('[data-simulator-risk]'),
            effects: simulator.querySelector('[data-simulator-effects]')
        }, signal)
    ]);
}
