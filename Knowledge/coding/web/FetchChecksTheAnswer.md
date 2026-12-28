# fetch doesn't fail on errors
tags: fetch, response.ok, json parse, catch, 404, 500, javascript, network error, unexpected token <, async, api call
about: Check the status and the type before you read JSON, and show a useful message.
status: compiled and checked with Node 22
---
fetch only fails when there is no connection. A 404 or 500 counts as success, and `response.json()` then falls over the error page: "Unexpected token <".

```js
async function api(path, options = {}) {
  let response;
  try {
    response = await fetch(path, { ...options, signal: AbortSignal.timeout(15000) });
  } catch (error) {
    throw new Error(error.name === 'TimeoutError' ? 'The server takes too long.' : 'No connection to the server.');
  }
  const text = await response.text();
  let data = null;
  try { data = text ? JSON.parse(text.replace(/^\uFEFF/, '')) : null; } catch { /* not JSON */ }
  if (!response.ok) throw new Error(data?.error ?? `Error ${response.status}`);
  if (data === null && text) throw new Error('The server did not send JSON: ' + text.slice(0, 80));
  return data;
}
```

- Every caller needs its own try/catch that shows the text to the user. An error only in the console is no error message.
- Sending JSON: `{ method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(value) }`.
- Switch the button off while it runs, and on again in `finally`. Otherwise a double click saves twice.
