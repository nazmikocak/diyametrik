const links = () => [...document.querySelectorAll('.side-menu__link[href]')];


/** Moves the mark behind the open page. The direction decides which edge goes first. */
export function moveMark(direction = 'none') {
    const mark = document.querySelector('.side-menu__mark');
    const link = document.querySelector('.side-menu__link[aria-current="page"]');
    if (!mark) {
        return;
    }

    mark.hidden = !link;
    if (link) {
        const nav = mark.parentElement;
        mark.dataset.direction = direction;
        mark.style.left = `${link.offsetLeft}px`;
        mark.style.top = `${link.offsetTop}px`;
        mark.style.right = `${nav.clientWidth - link.offsetLeft - link.offsetWidth}px`;
        mark.style.bottom = `${nav.clientHeight - link.offsetTop - link.offsetHeight}px`;
    }
}


/** Marks the link of an address and gives back the direction of the move. */
export function selectLink(path) {
    const all = links();
    const isInside = link => path === link.pathname || path.startsWith(`${link.pathname}/`);
    const old = all.findIndex(link => link.getAttribute('aria-current') === 'page');
    // The longest address wins, so a page under another page marks only its own link.
    const next = all.filter(isInside).sort((a, b) => b.pathname.length - a.pathname.length)[0];
    all.forEach(link => link === next ? link.setAttribute('aria-current', 'page') : link.removeAttribute('aria-current'));
    return all.indexOf(next) >= old ? 'forward' : 'back';
}


export function initSideMenu() {
    const root = document.documentElement;
    const nav = document.querySelector('.side-menu__nav');
    const fold = document.querySelector('[data-side-menu-fold]');
    if (!nav) {
        return;
    }

    const showState = () => {
        const isOpen = root.dataset.sideMenu === 'open';
        fold.setAttribute('aria-expanded', String(isOpen));
        fold.setAttribute('aria-label', isOpen ? 'Menüyü Daralt' : 'Menüyü Genişlet');
    };

    selectLink(location.pathname);
    showState();
    new ResizeObserver(() => moveMark()).observe(nav);
    fold.addEventListener('click', () => {
        root.dataset.sideMenu = root.dataset.sideMenu === 'open' ? 'collapsed' : 'open';
        localStorage.setItem('side-menu', root.dataset.sideMenu);
        showState();
    });
}
