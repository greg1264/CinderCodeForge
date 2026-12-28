# JavaScript in the browser: the usual mistakes
tags: javascript, js, html, module, import, export, three.js, constructor, undefined, this, game loop, canvas, keyboard, cdn, importmap, error
about: What crashes or silently does nothing in browser code, and what to write instead. Read it before writing a page or a browser game.
status: tested (Chromium)
---
| The browser says | Mostly means |
|---|---|
| `Cannot set properties of undefined (setting 'visible')` | a constructor called `reset()` or `update()` before it made `this.group` |
| `Cannot read properties of null` | `getElementById` ran before the element was there, or the id is spelled differently |
| `does not provide an export named 'X'` | the other file has no `export` in front of X, or spells it differently |
| `Failed to resolve module specifier "three"` | the importmap is missing or stands after the module script |
| `Unexpected token '<'` | a file that isn't there: the server sent a web page in its place |
| `X is not a function` | a method that was never written, or a field with the same name |
| `Assignment to constant variable` | use `let` |

- Constructor: first make every object and field, then call the methods that use them.
- `setInterval(this.tick, 10)` and `el.onclick = this.hit` lose `this`: write `() => this.tick()`.
- Module scripts run after the page is there; a plain `<script>` in the head runs before the body exists.
- A module's top-level names are not global: `onclick="start()"` in the HTML doesn't find them. Use `addEventListener`.
- Two modules that import each other: don't use the other one's values at the top level.
- Remove things from a list after the loop (`list = list.filter(...)`), not while looping over it.
- three.js: `scene.remove(mesh)` doesn't free the graphics memory: `geometry.dispose()` and `material.dispose()` too. Share geometry and material for many equal things.
- three.js turning: `group.rotation.y = Math.PI` to face left, not `scale.x = -1`.
- Keys: use `e.code` ("KeyD"), clear them on window `blur`, ignore `e.repeat` for jumps.
- Sound only starts after the first click or key: make the `AudioContext` there.
- `file://` (a double click on the .html) doesn't load modules. CinderCode's page window does; elsewhere it needs a small local server.
- CinderCode's Build & fix opens the page in a real browser and sends back its errors. It can't tell whether a game is fun or a level can be finished: think that through.
