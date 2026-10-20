// Small DOM helpers. Text always goes in as a text node, so user data can never become HTML.

const SVG = 'http://www.w3.org/2000/svg';


/** Creates an element: el('td', { class: 'x', onclick: fn }, 'text', otherElement). */
export function el(name, attributes = {}, ...children) {
    const element = document.createElement(name);
    for (const [key, value] of Object.entries(attributes)) {
        if (key.startsWith('on')) {
            element.addEventListener(key.slice(2), value);
        } else if (value !== null && value !== undefined && value !== false) {
            element.setAttribute(key, value === true ? '' : value);
        }
    }

    element.append(...children.filter(child => child !== null && child !== undefined));
    return element;
}


export function icon(name) {
    const svg = document.createElementNS(SVG, 'svg');
    svg.setAttribute('class', 'icon');
    svg.setAttribute('aria-hidden', 'true');
    const use = document.createElementNS(SVG, 'use');
    use.setAttribute('href', `/img/icons.svg#${name}`);
    svg.append(use);
    return svg;
}


export function iconTile(name, tone = 'primary', large = false) {
    return el('span', { class: `icon-tile ${large ? 'icon-tile--large ' : ''}tone-${tone}` }, icon(name));
}


export function badge(text, tone = 'neutral') {
    return el('span', { class: `badge tone-${tone}` }, text);
}


export function iconButton(name, label, onClick) {
    return el('button', { type: 'button', class: 'button button--quiet button--icon', 'aria-label': label, 'data-tip': label, onclick: onClick }, icon(name));
}


/** The rows of a detail window: [title, value, isWide]; empty values are shown as a dash. */
export function details(...rows) {
    return el('dl', { class: 'details' }, ...rows.map(([title, value, isWide]) =>
        el('div', { class: isWide ? 'details__wide' : null }, el('dt', {}, title), el('dd', {}, String(value ?? '-')))));
}


/** Closes a button while its request runs and shows the waiting text; the returned function opens it again. */
export function setLoading(button) {
    const content = [...button.childNodes];
    button.disabled = true;
    button.replaceChildren(button.dataset.loadingText ?? 'Kaydediliyor');
    return () => {
        button.replaceChildren(...content);
        button.disabled = false;
    };
}
