import { icon } from './elements.js';


function setVisible(button, isVisible) {
    const label = isVisible ? 'Şifreyi Gizle' : 'Şifreyi Göster';
    button.parentElement.querySelector('input').type = isVisible ? 'text' : 'password';
    button.setAttribute('aria-label', label);
    button.dataset.tip = label;
    button.replaceChildren(icon(isVisible ? 'eye-off' : 'eye'));
}


/** Binds the button that shows the text of a password field; an emptied form hides it again. */
export function initPasswords() {
    document.addEventListener('click', event => {
        const button = event.target.closest('[data-password-toggle]');
        if (button) {
            setVisible(button, button.parentElement.querySelector('input').type === 'password');
        }
    });
    document.addEventListener('reset', event => event.target.querySelectorAll('[data-password-toggle]').forEach(button => setVisible(button, false)));
}
