import { bindForm } from '../api.js';


export function open(view) {
    bindForm(view.querySelector('[data-showcase-form]'), {});
}
