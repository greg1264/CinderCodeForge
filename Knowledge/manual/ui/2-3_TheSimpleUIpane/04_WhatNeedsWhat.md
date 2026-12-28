# 2.3 The SimpleUI pane: What needs what
tags: the, simpleui, pane, ui, svfire, manual, cryengine
about: What needs what: Change, New elements, buttons, fields and pages, New or changed art in the atlas image, Signal Map > New signal, Common Mistake
status: reference (svfire manual v48)
---
### What needs what

| Change | What to do |
| --- | --- |
| Position, size, anchor, colour, text, font size, visibility | Save. Shows straight away. |
| New elements, buttons, fields and pages | Save. Shows straight away. |
| Button actions close, back, page:NAME, command:... | Save. Shows straight away. |
| New or changed art in the atlas image | Save it in the Atlas tab (writes the .dds), restart Sandbox. |
| A new signal by name, for example levels for the new button's graph to send | **Signal Map > New signal**, close Sandbox, rebuild Game.dll, open Sandbox again (chapter 5.12). |


> **Common Mistake**
> The button is live, the signal it sends is not. Signals by name are compiled into Game.dll.
