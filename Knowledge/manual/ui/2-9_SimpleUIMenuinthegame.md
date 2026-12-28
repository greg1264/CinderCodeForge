# 2.9 Simple UI Menu in the game
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: Show your menu in game, and react to its buttons.
status: reference (svfire manual v48)
---

# 2.9 Simple UI Menu in the game
Show your menu in game, and react to its buttons.

> **Quick start**
> 1. Save the layout and the atlas in Assets. Import the atlas PNG in Sandbox.
> 2. Menu Editor: **File > Copy game paths**.
> 3. Add **Simple UI Menu** to an entity. Paste into **Layout File** and **Atlas File**.
> 4. Enter game mode and press **Tab**.
> 5. Custom button: action **none**, then use **Menu Button Clicked** in the graph.


> **Tip**
> **Block Player Input** stops the player walking behind the menu. Put **vehiclebindings** in Second Input Action Map so the car stops too.


> **Common Mistake**
> Tab opens two menus? The old Simple UI Button and an Input component are still on that entity. Remove them.


### It works if…

**It works if…**
- Tab opens and closes the menu.
- Arrow keys and Enter work. Backspace goes back.
- The player can't move while it is open.

*Every setting and node is on the next pages: "2.9 Simple UI Menu in the game: in detail".*

## 2.9 Simple UI Menu in the game: in detail
**Simple UI Menu** (Sandbox category UI Utilities) draws a layout from the Menu Editor using its own atlas. It opens and closes on a key by itself, so a menu needs no graph nodes unless a button does something custom.

### Setting it up

| Step | Do this |
| --- | --- |
| 1 | Save the menu layout and the atlas XML in the Assets folder, and import the atlas PNG in Sandbox to make the .dds (chapter 2.2). |
| 2 | In the Menu Editor, **File > Copy game paths**. |
| 3 | In Sandbox, add **Simple UI Menu** to an entity and paste the two paths into **Layout File** and **Atlas File**. |
| 4 | Enter game mode and press **Tab**. |

Don't leave the old **Simple UI Button** and an Input component toggling on Tab on the same entity, or Tab opens two menus.

### Properties

| Property | Meaning |
| --- | --- |
| Layout File | The .menu.xml, from the Assets folder. Default **Textures/UI/menu.menu.xml**. |
| Atlas File | The atlas XML for this menu only. Default **Textures/UI/ui_atlas.xml**. Empty draws plain rectangles. |
| Toggle Key | Key that opens and closes the menu, for example **tab**, **f1** or **p**. Empty for none. |
| Open On Start | Opens as soon as the game starts, for a main menu. |
| Keyboard Navigation | Arrow keys, Enter and Back, plus gamepad D-pad, A, B and Start. |
| Show Cursor | Shows the mouse cursor while open. |
| Block Player Input | Turns off the action maps below while open, and puts them back on close. |
| Input Action Map | The action-map group switched off while open. Default **inputbindings**. |
| Second Input Action Map | Another group switched off at the same time, for example **vehiclebindings** so the menu doesn't drive the car. Empty for none. |
| Hide HUD While Open | Hides every Simple HUD while open. It returns exactly as it was. |
| Blur Background / Blur Amount | Blurs the game behind the menu. |
| Color Look / Brightness / Contrast /Saturation | Darkens and greys the game behind the menu. 1 is unchanged. |


### Keys

| Key | Gamepad | Effect |
| --- | --- | --- |
| Toggle Key (Tab) | Start | Opens or closes the menu. |
| Arrow keys | D-pad | Moves the selection between buttons. |
| Enter | A | Presses the selected button, or starts typing in a selected field. |
| Backspace or Esc | B | Goes back a page; closes the menu on the first page. |

In Sandbox, **Esc** also leaves game mode. Use **Backspace** to go back while testing in the editor.

### Nodes and signals

| Node | What it does |
| --- | --- |
| Show Menu / Hide Menu / Toggle Menu | Opens or closes the menu from a graph. Only needed when the toggle key isn't enough. |
| Is Menu Open | True while the menu is showing. |
| Go To Menu Page | Shows a page by name, opening the menu first if needed. |
| Set Menu Button Text | Changes the text of every button with that name. Kept when the layout reloads. |
| Set Menu Label Text | The same for labels: changes the text of every label with that name, on any page. Kept when the layout reloads. |
| Set Menu Button Enabled | Greys out or re-enables every button with that name. |
| Set Menu Sprite | Swaps the picture on every panel or button with that name to another sprite from the menu's atlas. Kept when the layout reloads. |
| Get Menu Field Text | What is currently typed in a field. |
| Set Menu Field Text | Fills in a field, for example with a suggested save name. |


| Signal | Sent when |
| --- | --- |
| Menu Button Clicked | A button is pressed. Carries **Button Name**, **Page** and **Text**. The button's own action runs as well. |
| Menu Text Entered | A field is finished with Enter. Carries **Field Name** and **Text**. |
| Menu Opened / Menu Closed | The frame after the menu opens or closes. |
| Menu Page Changed | The menu shows a different page. Carries **Page**. |


### Doing something custom from a button
Give the button action **none** and a clear Name. In the entity's graph, start from **Menu Button Clicked**. If only one button uses action none you can connect your nodes straight to it; with several, run **Button Name** into a **Switch [String]** and give each button its own output.

### Changing a label while the game runs
**Set Menu Label Text** writes into a named label, so a menu can show live numbers: a health readout, a potion count, a slot's item name. The text input is a string, so a number from a game token goes through **ToString** first. **Found** is false when no label has that name.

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

### The layout file
The Menu Editor writes this for you. It is plain XML, so small edits by hand are fine, and the menu picks up a saved change within half a second while it is open, keeping the current page.

```cpp
<Menu refWidth="1920" refHeight="1080" startPage="main" backdropA="120">
  <Page name="main">
    <Panel  name="frame"  anchor="Center" width="560" height="500"/>
    <Label  name="title"  anchor="Center" offsetY="-180" fontSize="44" text="MENU"/>
    <Button name="resume" anchor="Center" offsetY="-80" width="360" height="64"
            text="Resume" fontSize="28" action="close"/>
  </Page>
</Menu>
```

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

## 2.9 Simple UI Menu: newer properties
The look behind the menu, the grid, split-screen halves, and swapping the layout from a graph.

| Property | Default | Meaning |
| --- | --- | --- |
| **Second Input Action Map** | empty | A second action-map group switched off while open, for example **vehiclebindings**, so the menu doesn't drive the car. |
| **Blur Background** | off | Blurs the game behind the menu while it is open. |
| **Blur Amount** | 0.5 | Blur strength, held to 0 to 1. |
| **Color Look** | off | Changes the colour of the game behind the menu while it is open. |
| **Look Brightness** | 0.6 | 1 is unchanged; lower is darker. |
| **Look Contrast** | 1 | 1 is unchanged. |
| **Look Saturation** | 0.35 | 1 is unchanged, 0 is grey. |
| **Snap To Grid** | off | Moved elements land on the middle of the nearest grid cell. |
| **Grid Columns / Grid Rows** | 8 / 8 | How many cells across and down. |
| **Grid Element** | empty | Empty: the grid covers the whole screen. A panel's name: the grid covers that panel only (chapter 2.12). |
| **Screen Half** | Auto (Owner's Half) | Which part of the screen the menu uses in split screen: Auto, Full, Player 1 or Player 2. |


### Screen Half
- **Auto (Owner's Half)**: a menu on Local Player 2's entity (or anything attached to it) uses the right half, one on Local Player's entity the left half. Anything else uses the whole screen.
- With split screen off, every setting uses the whole screen.
- A menu drawn on a Screen Kiosk always fills its mesh.
- Simple HUD has the same property (chapter 9.3).


> **Tip**
> Blur and Color Look only apply while the menu is open. Closing it puts the game's look back exactly as it was.


### Swapping the layout from a graph
The **Set [Simple UI Menu.Layout File]** node comes from the engine change in chapter 3.17 (Set on component properties). Connect **In** and give **Value** a .menu.xml path from the Assets folder. The new layout shows on the next frame. Like the other Set nodes, the change is undone when game mode ends.
From C++: **SetLayoutFile**, **SetBlurBackground**, **SetBlurAmount**, **SetColorLook**, **SetLookBrightness**, **SetLookContrast**, **SetLookSaturation**, **SetScreenHalf**, and a Get for each (chapter 3.26).

## 2.9 Simple UI Menu: in game and its properties

| Property | What it does |
| --- | --- |
| **Layout File**, **Atlas File** | The menu layout and the atlas the game draws it with. |
| **Toggle Key** | A key that opens and closes the menu. |
| **Open On Start** | Opens the menu when the game starts. |
| **Keyboard Navigation** | Arrow keys and pad move between buttons. |
| **Start Toggles Menu** | The pad's Start opens and closes the menu by itself. Turn it off when a graph opens the menu. |
| **Show Cursor**, **Block Player Input** | While open: mouse cursor on, player keys off. |
| **Input Action Map**, **Second Input Action Map** | The action maps blocked while open (e.g. inputbindings, vehiclebindings). |
| **Hide HUD While Open** | Hides the HUD while the menu is on screen. |


