/* ============================================================================
   [EXTRA FEATURE] SERVICE WORKER — "install as app" + faster repeat visits
   A service worker is a small script the browser runs in the background for this site.
   - The game's OWN files (index.html, sw.js, textures, sounds, the rover model): NETWORK FIRST.
     Online you ALWAYS get the newest build (no more testing an old cached version); offline the saved copy.
   - Files from other sites (the 3D engine and fonts from the CDN): CACHE FIRST (they never change).
   - When a new version of this file is found, it takes over right away (skipWaiting + clients.claim)
     and the page reloads itself once (see the registration code at the end of index.html).
   ============================================================================ */
const CACHE_VERSION = 'jezero-v16';   // v16: one Speed limit (40 m/s) for Mission + Free Roam; v15: Mission 22 mph; v14: arm no longer disappears on the web, rover model loads before play, Auto graphics remembered; v13: phone HUD no longer overlaps, rover console hides the layers behind it; v12: phone menu layout + iPhone silent-switch sound; v11: subtle telemetry scoring feedback; v10: depot ring + tube spot outlines + tube glint; v9: brighter target rings + map marks; v4: network-first for all game files (new depot, lander, arm); v3: land around Jezero
// small core files saved during install (the big ones are saved the first time the game asks for them)
const CORE = [
  './', './index.html', './manifest.webmanifest',
  './assets/icons/icon-192.png', './assets/icons/icon-512.png', './assets/icons/apple-touch-icon.png',
  './assets/lib/qrcode.js', './assets/jezero_info.json', './assets/jezero_height.bin',
  './assets/jezero_color.jpg', './assets/jezero_map.jpg', './assets/ui_bg.jpg', './assets/ui_bg_phone.jpg',
  './assets/outer_height.bin', './assets/outer_color.jpg',
  './assets/audio/nasa_drive_a.mp3', './assets/audio/nasa_drive_b.mp3', './assets/audio/nasa_wind.mp3', './assets/audio/nasa_ingenuity.mp3',
];

self.addEventListener('install', (e) => {
  e.waitUntil(caches.open(CACHE_VERSION).then((c) => c.addAll(CORE)).then(() => self.skipWaiting()));
});

self.addEventListener('activate', (e) => {   // delete caches from older versions
  e.waitUntil(caches.keys().then((names) => Promise.all(names.filter((n) => n !== CACHE_VERSION).map((n) => caches.delete(n))))
    .then(() => self.clients.claim()));
});

self.addEventListener('fetch', (e) => {
  const req = e.request;
  if (req.method !== 'GET' || req.headers.has('range')) return;
  const url = new URL(req.url);
  if (url.protocol !== 'http:' && url.protocol !== 'https:') return;
  const own = req.mode === 'navigate' || url.origin === location.origin;
  if (own) {   // network first (cache: 'no-cache' asks the server whether the file changed instead of using the browser's HTTP cache)
    e.respondWith(fetch(req, { cache: 'no-cache' }).then((res) => {
      if (res.ok) { const copy = res.clone(); caches.open(CACHE_VERSION).then((c) => c.put(req, copy)); }
      return res;
    }).catch(() => caches.match(req).then((hit) => hit || (req.mode === 'navigate' ? caches.match('./index.html') : Response.error()))));
    return;
  }
  // cache first (only real, readable responses are saved: same-site files and CDN files sent with CORS)
  e.respondWith(caches.match(req).then((hit) => hit || fetch(req).then((res) => {
    if (res.ok && (url.origin === location.origin || res.type === 'cors')) { const copy = res.clone(); caches.open(CACHE_VERSION).then((c) => c.put(req, copy)); }
    return res;
  })));
});
