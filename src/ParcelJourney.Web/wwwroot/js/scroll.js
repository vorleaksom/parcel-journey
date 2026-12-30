// Scrolls only when the element is not on the screen yet
export function show(selector) {
    const element = document.querySelector(selector);

    if (!element) {
        return;
    }

    // Closes the phone keyboard, because it covers the answer
    if (matchMedia("(pointer: coarse)").matches) {
        document.activeElement?.blur();
    }

    const isCalm = matchMedia("(prefers-reduced-motion: reduce)").matches;
    const isTall = element.offsetHeight > innerHeight;
    element.scrollIntoView({ behavior: isCalm ? "auto" : "smooth", block: isTall ? "start" : "nearest" });
}
