// Shared by the management lists: windows with a form and actions on a row.

import { api, bindForm, showError } from './api.js';
import { closeModal, confirmAction, openModal } from './modal.js';
import { showToast } from './toast.js';


/** Binds a form that stands in a window. The returned function opens the window for one address with its first values. */
export function bindModalForm(id, { method = 'POST', table }) {
    const form = document.getElementById(id).querySelector('form');
    let address = '';

    bindForm(form, {
        method,
        url: () => address,
        onSuccess: () => {
            closeModal(id);
            return table.reload();
        }
    });

    return (url, values = {}) => {
        address = url;
        form.reset();
        for (const control of form.elements) {
            // A switch shares its name with the hidden field beside it.
            const value = values[control.name?.charAt(0).toLowerCase() + control.name?.slice(1)];
            if (control.type === 'checkbox') {
                control.checked = value === true;
            } else if (control.type !== 'hidden' && value !== undefined) {
                control.value = value ?? '';
            }
        }

        openModal(id);
    };
}


/** Runs an action on a row after a question and reads the list again. Resolves to true when it was done. */
export async function runAction(table, method, url, question) {
    if (!await confirmAction(question)) {
        return false;
    }

    try {
        const result = await api[method](url);
        showToast('success', 'İşlem Tamamlandı', result.meta.message);
        return true;
    } catch (error) {
        showError(error);
        return false;
    } finally {
        table.reload();
    }
}
