# 2.4 Slots, indexes and bindings
tags: slots, indexes, and, bindings, ui, svfire, manual, cryengine
about: Connect HUD elements to numbers with slot numbers 1 to 6.
status: reference (svfire manual v48)
---

# 2.4 Slots, indexes and bindings
Connect HUD elements to numbers with slot numbers 1 to 6.

> **Quick start**
> 1. Pick a slot for the number, like **1** for health.
> 2. Bar element: set **Bar index** to that slot.
> 3. Text element: set **Reads bar** to that slot and pick a **Source** (Value, Maximum, Ratio...).
> 4. In the graph, **Set HUD Bar Value** with the same **Index**.


> **Tip**
> A slot does not need a bar. svfire's ammo uses slot 3 with text only.


> **Common Mistake**
> Label shows "Health" instead of your text? Its Source is **Label**. Use **Static**.


### It works if…

**It works if…**
- The bar and its text change together.
- The Format shows the number the way you want, like **%d / %d**.

*Every setting and node is on the next pages: "2.4 Slots, indexes and bindings: in detail".*

## 2.4 Slots, indexes and bindings: in detail
The HUD has six numbered slots, 1 to 6. Each slot stores a value, a maximum, a label and an on/off flag. Everything is connected by slot number.
• **Writing: Set HUD Bar Value** with **Index N** stores Value and Maximum in slot N. This is the only way
numbers get in. • **Bar element: Bar index N** draws slot N as a bar. • **Text element: Reads bar N** shows something from slot N, chosen by **Source**. • A slot does not need a bar. Ammo uses slot 3 with text only.

| Source | Shows |
| --- | --- |
| Value | The slot's current number. |
| Maximum | The slot's maximum. |
| Ratio | Value / maximum as 0-100. |
| Label | The slot's label: the name of the bar element on that slot. With no bar there, it falls back to "Health". |
| Static | Its own **Static text**. It still follows slot N for Show/Hide, so set **Reads bar**. |
| **Bindings:** the **binding** attribute you may see in hud.hud.xml (for example **ammo.current**) is not used by the game. Only the slot number matters. |  |


### svfire slot map

| Slot | Elements | Fed by |
| --- | --- | --- |
| 1 | Health bar, Health label | Get [health] into Set HUD Bar Value, Index 1 |
| 2 | Stamina bar, Stamina label | Get [Stamina] into Set HUD Bar Value, Index 2 |
| 3 | ammo (Value), clip (Maximum), ammolabel (Static) | NewSignal clip / ammopool into Set HUD Bar Value, Index 3 |


### Text elements

| Field | Meaning |
| --- | --- |
| Font size | Size in reference pixels. |
| Static text | The text shown when Source is Static. |
| Format | How the number is printed (see below). Greyed for Static and Label. |
| Preview val | A stand-in number for the editor only. The game never reads it. |


### Format strings

| Format | Result with value 9, max 77 |
| --- | --- |
| %d | 9 |
| / %d (Source Maximum) | / 77 |
| %d / %d | 9 / 77 (one element shows value and maximum) |
| %.0f%% (Source Ratio) | 12% |
| %.1f | 9.0 |
| A second number is always the slot's maximum. Use **%%** for a literal percent sign. More than two numbers is an error, and the game shows the format text itself so you notice. |  |


### Bar elements

| Field | Meaning |
| --- | --- |
| Bar index | The slot this bar draws. Must match the Set HUD Bar Value node's Index. |
| Width / Height | Bar size in reference pixels. |
| Fill dir, Min, Max, Preview val | Editor preview settings. |
| Track col / Track a | Colour and opacity of the empty track. |
| Text size / Text col / Text a | The bar's own built-in "label value / max" line. |


