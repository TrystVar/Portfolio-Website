// Progressive enhancement: the first time the home page is opened in a session, the intro sentence
// types itself out, mistypes a word or two, backs up and carries on. The server renders the finished
// sentence, so without JS, with reduced motion, or on any later view the text is simply there.
(() => {
    const STORAGE_KEY = 'intro-typed';
    const KEYSTROKE_MS = [8, 18];
    const LETTERS = 'abcdefghijklmnopqrstuvwxyz';

    const el = document.querySelector('[data-typing]');
    if (!el || matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    // Once per session. When storage is unavailable (private windows, disabled storage) skip the
    // animation rather than replay it on every navigation.
    try {
        if (sessionStorage.getItem(STORAGE_KEY)) return;
        sessionStorage.setItem(STORAGE_KEY, '1');
    } catch {
        return;
    }

    const text = el.textContent.trim();
    const markup = el.innerHTML;

    // The ghost keeps the paragraph's final height while the visible copy is still short, so the
    // banner does not grow line by line.
    const ghost = document.createElement('span');
    ghost.className = 'typing__ghost';
    ghost.setAttribute('aria-hidden', 'true');
    ghost.innerHTML = markup;

    const typed = document.createElement('span');
    typed.className = 'typing__text';
    typed.setAttribute('aria-hidden', 'true');

    // Assistive tech reads the finished sentence once instead of a stream of half-typed words.
    const whole = document.createElement('span');
    whole.className = 'visually-hidden';
    whole.textContent = text;

    el.classList.add('typing');
    el.replaceChildren(ghost, typed, whole);

    // Emphasis and links live in the markup, so the finished paragraph is swapped back in whole:
    // typing shows plain characters, and the formatting appears with the last one.
    const settle = () => {
        typed.innerHTML = markup;
        el.classList.add('typing--done');
    };

    let shown = '';
    let cancelled = false;

    const between = (min, max) => min + Math.random() * (max - min);
    const sleep = (ms) => new Promise((done) => setTimeout(done, cancelled ? 0 : ms));
    const paint = () => { typed.textContent = shown; };

    // Where to slip up: the start of a word, spread over the middle of the sentence, so the wrong
    // letters read as a typo instead of corruption.
    function mistakes(length) {
        const spots = [];
        const wanted = Math.min(3, Math.max(1, Math.round(length / 140)));
        for (let i = 0; i < wanted; i++) {
            for (let attempt = 0; attempt < 8; attempt++) {
                const at = Math.floor(between(length * 0.12, length * 0.8));
                const start = text.indexOf(' ', at) + 1;
                if (start > 0 && start < length - 12 && !spots.some((s) => Math.abs(s - start) < 24)) {
                    spots.push(start);
                    break;
                }
            }
        }
        return spots.sort((a, b) => a - b);
    }

    async function typeUntil(end) {
        while (shown.length < end && !cancelled) {
            const ch = text[shown.length];
            shown += ch;
            paint();
            await sleep(ch === ' ' ? between(KEYSTROKE_MS[0], KEYSTROKE_MS[1]) * 1.5 : between(KEYSTROKE_MS[0], KEYSTROKE_MS[1]));
            if ('.!?,;'.includes(ch)) await sleep(between(90, 160));
        }
    }

    async function run() {
        for (const spot of mistakes(text.length)) {
            await typeUntil(spot);
            if (cancelled) return;

            const slips = 1 + Math.floor(Math.random() * 3);
            for (let i = 0; i < slips && !cancelled; i++) {
                shown += LETTERS[Math.floor(Math.random() * LETTERS.length)];
                paint();
                await sleep(between(KEYSTROKE_MS[0], KEYSTROKE_MS[1] * 2));
            }
            await sleep(between(300, 480)); // noticing the mistake
            for (let i = 0; i < slips && !cancelled; i++) {
                shown = shown.slice(0, -1);
                paint();
                await sleep(between(40, 75));
            }
            await sleep(between(120, 200));
        }

        await typeUntil(text.length);
        if (!cancelled) settle();
    }

    // For a sentence this long the animation must be skippable: any key or click completes it.
    function finish() {
        if (cancelled) return;
        cancelled = true;
        settle();
    }

    addEventListener('keydown', finish, { once: true });
    addEventListener('pointerdown', finish, { once: true });
    addEventListener('beforeprint', finish);

    run();
})();
