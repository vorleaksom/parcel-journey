let stopKeys;

export function isCalm() {
    return matchMedia("(prefers-reduced-motion: reduce)").matches;
}

// The arrow keys move the plane, and not the page
export function start(game) {
    const move = event => {
        const step = { ArrowUp: -1, ArrowDown: 1 }[event.key];

        if (step) {
            event.preventDefault();
            game.invokeMethodAsync("Move", step);
        }
    };

    addEventListener("keydown", move);
    stopKeys = () => removeEventListener("keydown", move);
}

export function stop() {
    stopKeys?.();
    stopKeys = undefined;
}
