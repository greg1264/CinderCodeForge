# 2.9 Simple UI Menu in the game: Changing pictures while the game runs
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: A panel or button normally shows the sprite set in the layout.
status: reference (svfire manual v48)
---
### Changing pictures while the game runs
A panel or button normally shows the sprite set in the layout. **Set Menu Sprite** swaps it while the game runs, which is what an inventory slot needs: the picture follows whatever item is in the slot.

| Step | Do this |
| --- | --- |
| 1 | In the Menu Editor, give each slot panel its own **Name**, for example **slot1** to **slot4**. |
| 2 | Add the item pictures to the menu's atlas in the Atlas Editor (chapter 2.7), for example **icon_sword**, **icon_potion** and an **icon_empty** for a free slot. |
| 3 | Put a button with action **none** under each slot, so a click reaches your graph through Menu Button Clicked. |
| 4 | In the graph, call **Set Menu Sprite** with the slot's name and the sprite to show, for example slot1 and icon_potion. |


```cpp
<Panel  name="slot1" anchor="Center" offsetX="-225" offsetY="-30"
        width="75" height="75" sprite="icon_empty"/>
<Button name="use_slot1" anchor="Center" offsetX="-225" offsetY="45"
        width="120" height="40" text="Use" fontSize="22" action="none"/>
```
• The change is kept when the layout file reloads, the same as Set Menu Button Text. • An empty sprite name draws a plain box; **none** draws no box at all. A name that isn't in the atlas also draws
a plain box, so check the spelling against the Atlas Editor's list. • **Found**, the node's output, is false when no panel or button has that name.
Names are shared across pages, not just within one. The Menu Editor only keeps them unique within a page, but **Set Menu Sprite** changes every panel and button with that name on every page, and **Set Menu** **Label Text** every label. Labels keep their own text, so a label and a button sharing a name never change together. Give slots unique names such as slot1 to slot4.
