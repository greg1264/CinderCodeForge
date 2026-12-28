# Keep something in the browser
tags: localstorage, sessionstorage, save in browser, json.parse, quota, private mode, remember setting, draft, null
about: Read and write localStorage so that broken or missing data does no harm.
status: compiled and checked with Node 22
---
```js
function load(key, fallback) {
  try {
    const text = localStorage.getItem(key);
    return text === null ? fallback : JSON.parse(text);
  } catch { return fallback; }                       // blocked, or not JSON any more
}
function save(key, value) {
  try { localStorage.setItem(key, JSON.stringify(value)); return true; }
  catch { return false; }                             // full (about 5 MB) or blocked
}
```

- It only stores text. `localStorage.x = {a: 1}` stores "[object Object]".
- It belongs to one browser on one device. The user can empty it any time. Important data goes to the server.
- No passwords, no keys, no session tokens: every script on the page can read it.
- Give keys a prefix and a version, "myapp.settings.2", so a new format doesn't trip over old data.
