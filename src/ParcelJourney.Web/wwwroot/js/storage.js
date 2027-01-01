// The browser sends this event only to the other open tabs, not to the one that saved
export function watch(store) {
    addEventListener("storage", event => {
        if (event.key === null || event.key.startsWith("parcel-journey-")) {
            store.invokeMethodAsync("Reload");
        }
    });
}
