# The browser still shows the old version
tags: cache, service worker, old version, ctrl f5, stale, pwa, update not visible, cache name, skipwaiting, version
about: Why an update doesn't arrive, and a service worker that lets it through.
status: compiled and checked with Node 22 (syntax)
---
```js
const CACHE = 'myapp-2.8.9';                                  // change it with every release
const FILES = ['/', '/index.html', '/app.js', '/styles.css'];

self.addEventListener('install', event => {
  self.skipWaiting();
  event.waitUntil(caches.open(CACHE).then(cache => cache.addAll(FILES)));
});
self.addEventListener('activate', event => {
  event.waitUntil(caches.keys()
    .then(names => Promise.all(names.filter(name => name !== CACHE).map(name => caches.delete(name))))
    .then(() => self.clients.claim()));
});
self.addEventListener('fetch', event => {
  const url = new URL(event.request.url);
  if (event.request.method !== 'GET' || url.pathname.startsWith('/api/')) return;      // never cache data
  event.respondWith(fetch(event.request).catch(() => caches.match(event.request)));     // network first
});
```

- "Cache first" is fast and shows the old version for ever when the cache name wasn't changed.
- Service workers only run on https and on localhost.
- Without one: put the version on the address, `<script src="app.js?v=289">`, and send index.html with `Cache-Control: no-cache`.
- While developing: DevTools > Application > Service Workers > "Update on reload".
