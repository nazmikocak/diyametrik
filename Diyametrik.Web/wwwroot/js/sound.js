// Plays the clips of wwwroot/sounds, recorded from Cuelume (MIT). An element says its sound with data-sound; page links
// have data-navigate. One press plays one sound, and everything without these attributes is silent.

import { getFile } from './api.js';
import { icon } from './elements.js';

const CLIPS = ['select', 'tap', 'open', 'navigate', 'clear', 'back', 'ready', 'pin'];
// The clips are stored three times louder, because quiet recordings lose detail.
const VOLUME = 1 / 3;
const AIR_VOLUME = VOLUME * .08;
const buffers = {};

let context;
let isOn = localStorage.getItem('sound') !== 'off';


// Everything is decoded before the first press, so no press waits for it.
async function prepare() {
    context = new AudioContext({ latencyHint: 'interactive' });
    await Promise.all(CLIPS.map(async name => {
        buffers[name] = await context.decodeAudioData(await getFile(`/sounds/${name}.wav`));
    }));
}


export function play(name) {
    // The pages without the sound button, such as the management, are silent.
    if (!isOn || !buffers[name] || !document.querySelector('[data-sound-toggle]')) {
        return;
    }

    context.resume();
    const source = context.createBufferSource();
    const gain = context.createGain();
    source.buffer = buffers[name];
    gain.gain.value = name === 'navigate' || name === 'back' ? AIR_VOLUME : VOLUME;
    source.connect(gain).connect(context.destination);
    source.start();
    document.dispatchEvent(new CustomEvent('sound:play', { detail: name }));
}


function findSource(event) {
    const element = event.target.closest?.('[data-sound], [data-navigate]');
    // The link of the open page is silent, but the menu also marks the link above it, which still leads somewhere.
    const isOpen = element?.getAttribute('aria-current') === 'page' && element.pathname === location.pathname;
    return element && !element.disabled && !isOpen ? element : null;
}


function showState() {
    const label = isOn ? 'Sesi Kapat' : 'Sesi Aç';
    for (const button of document.querySelectorAll('[data-sound-toggle]')) {
        button.setAttribute('aria-label', label);
        button.dataset.tip = label;
        button.replaceChildren(icon(isOn ? 'sound' : 'mute'));
    }
}


/** A mouse sounds when it is pressed; touch and keyboard sound on click, so scrolling stays silent. */
export function initSound() {
    let pressed = null;

    const playFor = element => play(element.dataset.sound ?? 'navigate');

    document.addEventListener('pointerdown', event => {
        pressed = event.pointerType === 'mouse' && event.button === 0 ? findSource(event) : null;
        if (pressed) {
            playFor(pressed);
        }
    }, { capture: true });

    document.addEventListener('click', event => {
        const element = findSource(event);
        if (element && element !== pressed) {
            playFor(element);
        }

        pressed = null;
        if (event.target.closest('[data-sound-toggle]')) {
            isOn = !isOn;
            localStorage.setItem('sound', isOn ? 'on' : 'off');
            showState();
        }
    }, { capture: true });

    showState();
    document.addEventListener('page:open', showState);
    prepare().catch(() => isOn = false);
}
