// "Kaydet" of a page: prints it in the light theme on a wide sheet, where the browser can also save it as a PDF file.

let theme = null;


// The charts are drawings with a fixed size, so they are drawn again for the width of the sheet and once more for the screen.
function prepare() {
    const root = document.documentElement;
    theme = root.dataset.theme;
    root.dataset.theme = 'light';
    root.classList.add('is-printing');
    document.dispatchEvent(new CustomEvent('theme:change', { detail: { isPrinting: true } }));
}


function restore() {
    const root = document.documentElement;
    root.dataset.theme = theme;
    root.classList.remove('is-printing');
    document.dispatchEvent(new CustomEvent('theme:change', { detail: { isPrinting: true } }));
}


export function initPrint() {
    addEventListener('beforeprint', prepare);
    addEventListener('afterprint', restore);
    document.addEventListener('click', event => event.target.closest('[data-print]') && print());
}
