// Draws the mark of the site as a hexagon of dots: the line through it is the rising line of the logo.

const RADIUS = 17;
const DOTS = 14.6;
const LINE = [[-.47, .24], [-.12, -.1], [.12, .12], [.5, -.33]];


function getDistance(x, y) {
    return Math.min(...LINE.slice(1).map((end, index) => {
        const start = LINE[index];
        const [width, height] = [end[0] - start[0], end[1] - start[1]];
        const place = Math.max(0, Math.min(1, ((x - start[0]) * width + (y - start[1]) * height) / (width ** 2 + height ** 2)));
        return Math.hypot(x - start[0] - place * width, y - start[1] - place * height);
    }));
}


function draw(canvas) {
    const { clientWidth: width, clientHeight: height } = canvas;
    const context = canvas.getContext('2d');
    const styles = getComputedStyle(canvas);
    const size = Math.min(width, height) * .49;
    const step = size / DOTS;
    canvas.width = Math.round(width * devicePixelRatio);
    canvas.height = Math.round(height * devicePixelRatio);
    context.scale(devicePixelRatio, devicePixelRatio);
    for (let row = -RADIUS; row <= RADIUS; row++) {
        for (let column = -RADIUS; column <= RADIUS; column++) {
            const x = (column + (row % 2 ? .5 : 0)) * step / size;
            const y = row * step * .866 / size;
            if (Math.abs(x) > .85 || Math.abs(y) + Math.abs(x) * .577 > .98) {
                continue;
            }

            const isLine = getDistance(x, y) < .085;
            context.fillStyle = styles.getPropertyValue(isLine ? '--color-risk-high' : '--color-primary');
            context.globalAlpha = isLine ? 1 : .32 + .6 * (1 - (y + 1) / 2);
            context.beginPath();
            context.arc(width / 2 + x * size, height / 2 + y * size, step * (isLine ? .43 : .3), 0, 2 * Math.PI);
            context.fill();
        }
    }
}


/** Fills every <canvas data-hexagon> of a page and draws it again when its size changes. */
export function drawHexagons(view, signal) {
    const observer = new ResizeObserver(entries => entries.forEach(entry => draw(entry.target)));
    view.querySelectorAll('[data-hexagon]').forEach(canvas => observer.observe(canvas));
    signal.addEventListener('abort', () => observer.disconnect());
}
