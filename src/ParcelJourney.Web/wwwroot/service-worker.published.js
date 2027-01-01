self.importScripts("./service-worker-assets.js");

const gameCache = `parcel-journey-${self.assetsManifest.version}`;
const fontCache = "parcel-journey-fonts";
const fontHosts = ["fonts.googleapis.com", "fonts.gstatic.com"];

self.addEventListener("install", event => event.waitUntil(saveGameAsync()));
self.addEventListener("activate", event => event.waitUntil(removeOldGamesAsync()));
self.addEventListener("fetch", event => {
    const url = new URL(event.request.url);

    if (event.request.method !== "GET") {
        return;
    }

    if (fontHosts.includes(url.host)) {
        event.respondWith(getFontAsync(event.request));
    } else if (url.href.startsWith(self.registration.scope)) {
        event.respondWith(getGameFileAsync(event.request));
    }
});

async function saveGameAsync() {
    const files = self.assetsManifest.assets
        .filter(asset => !asset.url.endsWith("LICENSE") && !asset.url.startsWith("service-worker"))
        .map(asset => new Request(asset.url, { cache: "no-cache" }));
    const cache = await caches.open(gameCache);

    await cache.addAll(files);
    await self.skipWaiting();
}

async function removeOldGamesAsync() {
    const names = await caches.keys();
    const oldNames = names.filter(name => name.startsWith("parcel-journey-") && name !== gameCache && name !== fontCache);

    await Promise.all(oldNames.map(name => caches.delete(name)));
    await self.clients.claim();
}

// The newest version comes first, and the saved copy is only for offline play
async function getGameFileAsync(request) {
    try {
        return await fetch(request);
    } catch (error) {
        const cache = await caches.open(gameCache);
        const saved = await cache.match(request.mode === "navigate" ? "index.html" : request, { ignoreSearch: true });

        if (saved) {
            return saved;
        }

        throw error;
    }
}

async function getFontAsync(request) {
    const cache = await caches.open(fontCache);
    const saved = await cache.match(request);

    if (saved) {
        return saved;
    }

    const response = await fetch(request);

    if (response.ok || response.type === "opaque") {
        await cache.put(request, response.clone());
    }

    return response;
}
