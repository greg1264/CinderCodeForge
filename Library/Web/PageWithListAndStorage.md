# JavaScript: page with a form, a list and saved data (one HTML file)
tags: javascript, js, html, css, form, list, todo, table, localstorage, save, page, app, button, input, dark, events
about: A complete small web app in one file: add, tick, delete, filter, a total, and the data stays in localStorage. No library.
status: run in Chromium, no errors
---
- One `state`, one `draw()` that builds the list from it. Every change goes: change the state, `save()`, `draw()`.
- One listener on the list (`closest`) instead of one per row.
- The user's text goes in with `textContent`, never `innerHTML`.
- `localStorage` can be blocked or hold old data: read and write it in try / catch.

```html
<!-- index.html -->
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Parts List</title>
  <style>
    body { font: 16px/1.5 system-ui, sans-serif; background: #16191f; color: #e0e4e9; max-width: 560px; margin: 40px auto; padding: 0 16px; }
    form { display: flex; gap: 8px; }
    input, button { font: inherit; color: inherit; background: #262a33; border: 1px solid #3a414d; border-radius: 6px; padding: 8px 10px; }
    #name { flex: 1; min-width: 0; }
    #count { width: 80px; }
    button { cursor: pointer; }
    button[aria-pressed="true"] { background: #c4621a; }
    ul { list-style: none; padding: 0; }
    li { display: flex; align-items: center; gap: 10px; padding: 8px 0; border-bottom: 1px solid #2c323c; }
    li span { flex: 1; overflow-wrap: anywhere; }
    li.done span { text-decoration: line-through; opacity: .5; }
  </style>
</head>
<body>
  <h1>Parts List</h1>
  <form id="add">
    <input id="name" placeholder="Part" aria-label="Part" required>
    <input id="count" type="number" min="1" value="1" aria-label="How many">
    <button>Add</button>
  </form>
  <p>
    <button id="open" aria-pressed="false">Only open ones</button>
    <span id="total"></span>
  </p>
  <ul id="list"></ul>

  <script>
    const KEY = "parts-list";
    const $ = (id) => document.getElementById(id);
    const state = { items: load(), onlyOpen: false };

    function load() {
      try {
        const items = JSON.parse(localStorage.getItem(KEY));
        return Array.isArray(items) ? items : [];
      } catch { return []; }
    }

    function save() {
      try { localStorage.setItem(KEY, JSON.stringify(state.items)); } catch { /* private window: works, but isn't kept */ }
    }

    function draw() {
      const shown = state.items.filter((i) => !state.onlyOpen || !i.done);
      $("list").replaceChildren(...shown.map((i) => {
        const li = document.createElement("li");
        li.dataset.id = i.id;
        li.className = i.done ? "done" : "";
        const box = document.createElement("input");
        box.type = "checkbox";
        box.checked = i.done;
        box.ariaLabel = "Done";
        const text = document.createElement("span");
        text.textContent = `${i.count} x ${i.name}`;
        const del = document.createElement("button");
        del.textContent = "Delete";
        li.append(box, text, del);
        return li;
      }));
      $("total").textContent = `${state.items.filter((i) => !i.done).length} open, ${state.items.length} in all`;
      $("open").setAttribute("aria-pressed", state.onlyOpen);
    }

    function changed() { save(); draw(); }

    $("add").addEventListener("submit", (e) => {
      e.preventDefault();                                    // no page reload
      const name = $("name").value.trim();
      if (!name) return;
      state.items.push({ id: Date.now() + Math.random().toString(36).slice(2), name, count: Math.max(1, Number($("count").value) || 1), done: false });
      $("add").reset();
      $("name").focus();
      changed();
    });

    $("list").addEventListener("click", (e) => {
      const id = e.target.closest("li")?.dataset.id;
      const item = state.items.find((i) => i.id === id);
      if (!item) return;
      if (e.target.matches("button")) state.items = state.items.filter((i) => i !== item);
      else if (e.target.matches("input")) item.done = e.target.checked;
      else return;
      changed();
    });

    $("open").addEventListener("click", () => { state.onlyOpen = !state.onlyOpen; draw(); });
    draw();
  </script>
</body>
</html>
```
