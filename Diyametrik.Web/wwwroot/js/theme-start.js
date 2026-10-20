// Runs before the page is drawn, so a saved theme or a folded menu never flashes.
(() => {
    const root = document.documentElement;
    root.dataset.theme = localStorage.getItem('theme') ?? 'light';
    root.dataset.sideMenu = localStorage.getItem('side-menu') ?? 'open';
})();
