# Show text that other people typed
tags: xss, innerhtml, textcontent, escape html, injection, script, user input, sanitize, createelement, template string
about: Put foreign text into a page without running it.
status: compiled and checked with Node 22
---
```js
const line = document.createElement('p');
line.textContent = message.text;                 // always safe
list.append(line);

// only when you must build HTML as text
const escapeHtml = value => String(value ?? '').replace(/[&<>"']/g,
  c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
```
```js
box.innerHTML = `<b>${escapeHtml(user.name)}</b>`;
```

- `innerHTML = name` runs whatever is in the name: `<img src=x onerror=...>` needs no script tag. It can read the page and act as the signed-in user.
- Names, file names, addresses, and text from your own database are foreign text too.
- Attributes need quotes round the value, or escaping doesn't help.
- A link from a user: allow only http and https. `javascript:` in href is code.
- On the server Razor and most template engines escape by themselves. Html.Raw switches it off.
