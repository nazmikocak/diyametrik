// Draws the mark of the site as a hexagon of dots: the line through it is the rising line of the logo, or a question mark.
// data-hexagon is empty, "question" or "hole", which leaves one dot out.

const RADIUS = 17;
const DOTS = 14.6;
const THICKNESS = .085;
const LINE = [[-.47, .24], [-.12, -.1], [.12, .12], [.5, -.33]];
const QUESTION = [
    ...Array.from({ length: 13 }, (_, index) => {
        const angle = (185 + index * 18.75) * Math.PI / 180;
        return [.3 * Math.cos(angle), -.26 + .3 * Math.sin(angle)];
    }),
    [.02, .14],
    [0, .3]
];
const QUESTION_DOT = { x: 0, y: .56, radius: .02 };
const HOLE = { x: .36, y: .3, radius: .2 };
const FILL_DURATION = 800;


function getDistance(line, x, y) {
    return Math.min(...line.slice(1).map((end, index) => {
        const start = line[index];
        const [width, height] = [end[0] - start[0], end[1] - start[1]];
        const place = Math.max(0, Math.min(1, ((x - start[0]) * width + (y - start[1]) * height) / (width ** 2 + height ** 2)));
        return Math.hypot(x - start[0] - place * width, y - start[1] - place * height);
    }));
}


function isOnLine(kind, x, y) {
    return kind === 'question'
        ? Math.min(getDistance(QUESTION, x, y), Math.hypot(x - QUESTION_DOT.x, y - QUESTION_DOT.y) - QUESTION_DOT.radius) < THICKNESS
        : getDistance(LINE, x, y) < THICKNESS;
}


function getDots(kind, step) {
    const dots = [];
    for (let row = RADIUS; row >= -RADIUS; row--) {
        for (let column = -RADIUS; column <= RADIUS; column++) {
            const x = (column + (row % 2 ? .5 : 0)) * step;
            const y = row * step * .866;
            const isInside = Math.abs(x) <= .85 && Math.abs(y) + Math.abs(x) * .577 <= .98;
            if (isInside && !(kind === 'hole' && Math.hypot(x - HOLE.x, y - HOLE.y) < HOLE.radius)) {
                dots.push([x, y]);
            }
        }
    }

    return dots;
}


// A share above 0 colors that part of the dots from the bottom up, in place of the line.
function draw(canvas) {
    const { clientWidth: width, clientHeight: height, dataset: { hexagon: kind } } = canvas;
    const share = Number(canvas.dataset.share ?? 0);
    const context = canvas.getContext('2d');
    const styles = getComputedStyle(canvas);
    const size = Math.min(width, height) * .49;
    const step = size / DOTS;
    const dots = getDots(kind, 1 / DOTS);
    canvas.width = Math.round(width * devicePixelRatio);
    canvas.height = Math.round(height * devicePixelRatio);
    context.scale(devicePixelRatio, devicePixelRatio);
    dots.forEach(([x, y], index) => {
        const isMarked = share > 0 ? index < Math.round(share * dots.length) : isOnLine(kind, x, y);
        context.fillStyle = styles.getPropertyValue(isMarked ? '--color-risk-high' : '--color-primary');
        context.globalAlpha = isMarked ? 1 : .32 + .6 * (1 - (y + 1) / 2);
        context.beginPath();
        context.arc(width / 2 + x * size, height / 2 + y * size, step * (isMarked ? .43 : .3), 0, 2 * Math.PI);
        context.fill();
    });

    if (kind === 'hole') {
        context.globalAlpha = 1;
        context.strokeStyle = styles.getPropertyValue('--color-risk-high');
        context.lineWidth = 2.5;
        context.setLineDash([5, 5]);
        context.beginPath();
        context.arc(width / 2 + HOLE.x * size, height / 2 + HOLE.y * size, HOLE.radius * .65 * size, 0, 2 * Math.PI);
        context.stroke();
    }
}


/** Colors a share of the dots, moving from the share that is there; 0 brings the line back. */
export function fillHexagon(canvas, share, signal) {
    const from = Number(canvas.dataset.share ?? 0);
    const start = performance.now();
    const isStill = matchMedia('(prefers-reduced-motion: reduce)').matches;
    canvas.dataset.target = share;
    const move = time => {
        // A newer call has taken over.
        if (signal.aborted || Number(canvas.dataset.target) !== share) {
            return;
        }

        const progress = isStill ? 1 : Math.max(0, Math.min(1, (time - start) / FILL_DURATION));
        canvas.dataset.share = progress === 1 ? share : from + (share - from) * (1 - (1 - progress) ** 3);
        draw(canvas);
        if (progress < 1) {
            requestAnimationFrame(move);
        }
    };
    requestAnimationFrame(move);
}


/** Fills every <canvas data-hexagon> of a page and draws it again when its size changes. */
export function drawHexagons(view, signal) {
    const observer = new ResizeObserver(entries => entries.forEach(entry => draw(entry.target)));
    view.querySelectorAll('[data-hexagon]').forEach(canvas => observer.observe(canvas));
    signal.addEventListener('abort', () => observer.disconnect());
}
