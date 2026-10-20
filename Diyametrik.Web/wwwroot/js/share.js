/** Copies the address of the open view; the filters are part of it. */
export function initShare() {
    document.addEventListener('click', async event => {
        const button = event.target.closest('[data-share]');
        if (!button || button.dataset.isBusy) {
            return;
        }

        const label = button.querySelector('span');
        const text = label.textContent;
        button.dataset.isBusy = 'true';
        try {
            await navigator.clipboard.writeText(location.href);
            label.textContent = 'Bağlantı Kopyalandı';
        } catch {
            label.textContent = 'Kopyalanamadı';
        }

        setTimeout(() => {
            label.textContent = text;
            delete button.dataset.isBusy;
        }, 1600);
    });
}
