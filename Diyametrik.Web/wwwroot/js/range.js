const format = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 2 });


function showValue(control) {
    const share = (control.valueAsNumber - control.min) / (control.max - control.min);
    control.style.setProperty('--range-fill', `${share * 100}%`);
    control.parentElement.querySelector('output').textContent = format.format(control.valueAsNumber);
}


/** Shows the value of <app-range> while it is moved. */
export function initRanges() {
    const showAll = () => document.querySelectorAll('.range__control').forEach(showValue);
    showAll();
    document.addEventListener('page:open', showAll);
    document.addEventListener('input', event => event.target.matches('.range__control') && showValue(event.target));
}
