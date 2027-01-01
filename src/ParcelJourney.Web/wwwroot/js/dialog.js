// The browser keeps the focus inside an open dialog, and Esc closes it
export function open(dialog) {
    if (dialog.open) {
        return;
    }

    // A click next to the dialog counts as a click on the dialog itself
    dialog.onclick = event => {
        if (event.target === dialog) {
            dialog.close();
        }
    };
    dialog.showModal();
}

export function openUntilClosed(dialog) {
    return new Promise(resolve => {
        dialog.addEventListener("close", () => resolve(), { once: true });
        open(dialog);
    });
}
