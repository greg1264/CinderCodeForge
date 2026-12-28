# 2.9 Simple UI Menu in the game: Typing boxes
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: A field is a box the player types into: a character name, a save name.
status: reference (svfire manual v48)
---
### Typing boxes
A **field** is a box the player types into: a character name, a save name. Add one with the Menu Editor's **Add** **field**. The player clicks it, or selects it and presses Enter, then types. **Enter** finishes and sends **Menu Text** **Entered**; **Esc** cancels and puts back what was there; **Backspace** deletes a character. What was typed survives a layout reload, the same as a node-set text.

| Attribute | Meaning |
| --- | --- |
| name | How the graph and the Set / Get Menu Field Text nodes find it. |
| maxLength | How many characters fit. Default 24. |
| placeholder | Dimmed hint shown while the box is empty. |
| sprite | Box art. Defaults to the sprite **field**, so a typing box can look different from a button; a plain box is drawn when the atlas hasn't got one. |


```cpp
<Field name="charname" anchor="Center" offsetY="-20" width="420" height="56"
       maxLength="16" placeholder="Name your character" fontSize="28"/>
```
