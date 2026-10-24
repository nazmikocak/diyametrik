// Draws every person of the data set as one dot and moves the dots between three orders: everyone, the risk groups and the
// measurements.

import { api, showError } from './api.js';
import { formatNumber } from './chart.js';
import { el } from './elements.js';
import { getRiskName, RISKS } from './risk.js';

const COUNT = 768;
const GOLDEN_ANGLE = 2.399963;
const DURATION = 900;
const LEVELS = Object.keys(RISKS);
// The centers of the three risk groups, as shares of the width
const CENTERS = [.165, .525, .85];
const LABEL_HEIGHT = 60;
const STEPS = { everyone: 0, groups: 1, measurements: 2 };


// The seeds of a sunflower: each dot stands next to the one before it, one golden angle further.
function getSeed(index, x, y, gap) {
    const radius = gap * Math.sqrt(index + .5);
    return [x + radius * Math.cos(index * GOLDEN_ANGLE), y + radius * Math.sin(index * GOLDEN_ANGLE), 1];
}


const getGroupGap = (width, height) => Math.min(width * .0092, (height - LABEL_HEIGHT - 6) / 35.2);


function getPlaces(people, step, width, height) {
    if (step === STEPS.groups) {
        const counts = LEVELS.map(() => 0);
        return people.map(({ level }) => getSeed(counts[level]++, CENTERS[level] * width, (height - LABEL_HEIGHT) / 2, getGroupGap(width, height)));
    }

    if (step === STEPS.measurements) {
        // A person without both measurements has no place here, so the dot fades out in the middle.
        return people.map(({ point }) => point
            ? [6 + (point.glucose - 42) / 158 * (width - 12), height - 6 - (point.bmi - 17) / 51 * (height - 12), 1]
            : [width / 2, height / 2, 0]);
    }

    return people.map((_, index) => getSeed(index, width / 2, height / 2, (Math.min(width, height) / 2 - 4) / Math.sqrt(COUNT)));
}


// The shape tells the risk group too: a circle, a triangle and a diamond.
function drawMark(context, level, x, y, size) {
    context.beginPath();
    if (level === 0) {
        context.arc(x, y, size, 0, 2 * Math.PI);
    } else if (level === 1) {
        context.moveTo(x, y - size * 1.25);
        context.lineTo(x + size * 1.2, y + size);
        context.lineTo(x - size * 1.2, y + size);
    } else {
        context.moveTo(x, y - size * 1.35);
        context.lineTo(x + size * 1.35, y);
        context.lineTo(x, y + size * 1.35);
        context.lineTo(x - size * 1.35, y);
    }

    context.fill();
}


async function readPeople() {
    const { data } = await api.get('/panel/veri');
    const people = data.glucoseBmiPoints.map(point => ({ level: LEVELS.indexOf(point.riskLevel), point }));
    for (const { riskLevel, patientCount } of data.riskDistribution) {
        const level = LEVELS.indexOf(riskLevel);
        const missing = patientCount - people.filter(person => person.level === level).length;
        people.push(...Array.from({ length: missing }, () => ({ level, point: null })));
    }

    return people;
}


export async function openPeople(view, signal) {
    const canvas = view.querySelector('[data-people]');
    const labels = view.querySelector('[data-people-labels]');
    const steps = view.querySelector('[data-people-steps]');
    const buttons = [...steps.children];
    const isStill = matchMedia('(prefers-reduced-motion: reduce)').matches;
    let people = Array.from({ length: COUNT }, () => ({ level: 0, point: null }));
    let places = [];
    let step = STEPS.everyone;
    let frame = 0;

    const paint = () => {
        const { clientWidth: width, clientHeight: height } = canvas;
        const styles = getComputedStyle(canvas);
        const colors = LEVELS.map(level => styles.getPropertyValue(step ? `--color-${RISKS[level].color}` : '--color-primary'));
        const size = step === STEPS.groups ? Math.max(1.8, getGroupGap(width, height) * .52) : Math.max(2.2, Math.min(width, height) / 112);
        const context = canvas.getContext('2d');
        canvas.width = Math.round(width * devicePixelRatio);
        canvas.height = Math.round(height * devicePixelRatio);
        context.scale(devicePixelRatio, devicePixelRatio);
        places.forEach(([x, y, opacity], index) => {
            const { level } = people[index];
            context.globalAlpha = opacity * (step === STEPS.measurements ? .8 : .94);
            context.fillStyle = colors[level];
            drawMark(context, step ? level : 0, x, y, size);
        });
    };

    const showLabels = () => {
        const { clientWidth: width, clientHeight: height } = canvas;
        labels.replaceChildren(...(step === STEPS.groups ? LEVELS.map((level, index) => {
            const label = el('p', {}, el('strong', {}, formatNumber(people.filter(person => person.level === index).length)), `${getRiskName(level)} risk`);
            label.style.left = `${CENTERS[index] * 100}%`;
            label.style.top = `${(height - LABEL_HEIGHT) / 2 + getGroupGap(width, height) * 17.6 + 10}px`;
            return label;
        }) : []));
    };

    const show = (next, isAnimated = true) => {
        step = next;
        buttons.forEach((button, index) => button.setAttribute('aria-pressed', String(index === step)));
        showLabels();
        cancelAnimationFrame(frame);
        const from = places;
        const to = getPlaces(people, step, canvas.clientWidth, canvas.clientHeight);
        if (!isAnimated || isStill) {
            places = to;
            paint();
            return;
        }

        const start = performance.now();
        const move = time => {
            let isMoving = false;
            places = to.map((place, index) => {
                const share = Math.max(0, Math.min(1, (time - start - index % 64 * 6) / DURATION));
                const eased = share < .5 ? 4 * share ** 3 : 1 - (-2 * share + 2) ** 3 / 2;
                isMoving ||= share < 1;
                return place.map((value, part) => from[index][part] + (value - from[index][part]) * eased);
            });
            paint();
            if (isMoving && !signal.aborted) {
                frame = requestAnimationFrame(move);
            }
        };
        frame = requestAnimationFrame(move);
    };

    // The first drawing and every new size
    const observer = new ResizeObserver(() => show(step, false));
    observer.observe(canvas);
    signal.addEventListener('abort', () => observer.disconnect());

    // tooltip.js reads the tip after this listener, because it listens on the document.
    canvas.addEventListener('pointermove', event => {
        const box = canvas.getBoundingClientRect();
        const index = step ? places.findIndex(([x, y, opacity]) => opacity > .5 && Math.hypot(x - event.clientX + box.x, y - event.clientY + box.y) < 6) : -1;
        const { level, point } = people[index] ?? {};
        if (level === undefined) {
            delete canvas.dataset.tip;
        } else {
            canvas.dataset.tip = [
                `${getRiskName(LEVELS[level])} risk`,
                ...(point ? [`Glikoz: ${point.glucose} mg/dL`, `Vücut Kitle İndeksi: ${formatNumber(point.bmi)}`, `${point.age} yaşında`] : ['Glikoz veya indeks ölçülmemiş'])
            ].join('|');
        }
    });

    try {
        people = await readPeople();
    } catch (error) {
        // Without the data every dot stays the same person, so there is nothing to order.
        steps.hidden = true;
        showError(error);
        return;
    }

    if (signal.aborted) {
        return;
    }

    show(step, false);
    buttons.forEach(button => button.disabled = false);
    steps.classList.add('hero__steps--running');
    steps.addEventListener('click', event => {
        const next = buttons.indexOf(event.target.closest('button'));
        if (next >= 0) {
            steps.classList.remove('hero__steps--running');
            show(next);
        }
    });
    // The line over the open step fills in five seconds; its end opens the next one until the visitor picks a step.
    steps.addEventListener('animationend', () => show((step + 1) % buttons.length));
}
