# One click, two records
tags: double click, double submit, duplicate, disable button, idempotent, request id, retry, twice, save button
about: Stop double saves in the page and on the server.
status: compiled and checked with Node 22
---
```js
let saving = false;
async function onSave() {
  if (saving) return;
  saving = true;
  saveButton.disabled = true;
  try { await api('/api/invoice', { method: 'POST', body: JSON.stringify({ requestId: draft.requestId, ...draft }) }); }
  catch (error) { showError(error.message); }
  finally { saving = false; saveButton.disabled = false; }
}
```

- `requestId` is made once when the form opens (`crypto.randomUUID()`), not in the click. The server remembers it and answers a repeat with the first result.
- The page alone isn't enough: a lost answer, a reload or a second tab sends it again.
- Editing sends the id of the record. When the server can't find it, that is an error. "Then I'll create a new one" is how duplicates are born.
