import { bindForm } from '../api.js';
import { drawHexagons } from '../hexagon.js';


export function open(view, signal) {
    const form = view.querySelector('form');
    drawHexagons(view, signal);
    bindForm(form, { onSuccess: () => location.replace(form.dataset.next) });
}
