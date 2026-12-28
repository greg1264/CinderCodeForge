# 2.8 The Menu Editor
tags: the, menu, editor, ui, svfire, manual, cryengine
about: Build menu pages with panels, labels, buttons and typing boxes.
status: reference (svfire manual v48)
---

# 2.8 The Menu Editor
Build menu pages with panels, labels, buttons and typing boxes.

> **Quick start**
> 1. Open it: **Tools > SimpleUI**, **Menu** tab.
> 2. Add a page. Add a **panel**, a **label** and some **buttons**.
> 3. Give every button a clear **Name**.
> 4. Pick each button's **Action**: close, back, page:NAME, command:..., or none.
> 5. **F7** to check, Save, then **File > Copy game paths**.


> **Tip**
> Use **Test mode** to click through your pages like the player would.


> **Common Mistake**
> Don't use **quit** while testing in Sandbox. It closes the editor.


### It works if…

**It works if…**
- F7 finds no problems.
- Test mode moves between pages.

*Every setting and node is on the next pages: "2.8 The Menu Editor: in detail".*

## 2.8 The Menu Editor: in detail
The Menu Editor makes the layout files the **Simple UI Menu** component reads. It is SimpleUI's **Menu** tab (Ctrl+M from the HUD tab). Menu layouts use the **.menu.xml** extension; keep them in the Assets folder, for example **Assets\Textures\UI\menu.menu.xml**.

### How a menu is built
A menu has one or more **pages**. Each page is a stack of **elements**, drawn in list order: the top of the list is drawn first, at the back.

| Element | What it is |
| --- | --- |
| Panel | A background box. Uses the sprite **panel** unless you pick another. A panel the size of the screen, with a picture sprite, is how a menu gets a full-screen background. |
| Label | Text only, such as a title. Give it a name and **Set Menu Label Text** can rewrite it while the game runs. |
| Button | A box with text that can be clicked or picked with the keyboard or gamepad. Has an **action**. Uses the sprite **button** unless you pick another. |
| Field | A box the player types into, added with **Add field**. Uses the sprite **field** unless you pick another. Chapter 2.9 covers what the graph sees. |

• **Pages list:** Add page, Duplicate page, Delete page, **Set as start page**. **(start)** = first page. • **Renaming a page:** select it, edit **Name** in the Page group and press **Enter**. Every button with **page:**
pointing at the old name is updated. • **Elements list:** Duplicate element, Delete element, Up / Down (draw order), **Copy to page...**

### Toolbar and canvas

| Control | What it does |
| --- | --- |
| Add panel / Add label / Add button / Add field / Add map | Adds an element to the current page. |
| Duplicate element / Delete element | Copies or removes the selected element (buttons under the list). |
| Selected button shows as | Previews the selected button as **Normal**, **Hover** or **Press**, so you can check its state art. |
| Test mode | Hover and click buttons like the player would. **page:** and **back** really change pages; other actions are reported in the status bar. |
| Canvas | Drag to move. Drag the small handle at a box's bottom-right corner to resize. Arrow keys nudge 1 px (Shift = 10 px). |


### Page and Menu groups

| Field | Meaning |
| --- | --- |
| Reference | The screen size you design at (1920 x 1080). In game, sizes scale with screen height, as on the HUD. |
| Start page | The page the menu opens on. |
| Dim colour / Dim amount | A colour laid over the game behind the menu. Amount 0 is off; around 120 is a good darkening. |
| Atlas XML / Atlas image | The atlas used for the preview. Stored in the layout for the editor; the game uses the component's **Atlas File** instead. |
| Edit atlas... / Reload atlas | Opens this atlas in the Atlas Editor, or re-reads it (F5). |
| Preview font | Editor preview only. |
| Snap to grid | Snaps dragging to the grid size in reference pixels. |


### Element, Look and Text groups

| Field | Meaning |
| --- | --- |
| Name | The name **Menu Button Clicked** reports, and the name **Set Menu Sprite** and **Set Menu Label Text** look for. Give every button, every label whose text changes and every panel whose picture changes a clear name. |
| Anchor / Keep screen position | Same as on the HUD: the corner, edge or centre the element is pinned to. |
| Nearest anchor / Centre across | Pick the closest anchor, or centre the element across the screen. |
| Offset X, Y / Width, height | Position and size in reference pixels. |
| Visible | Starting visibility. |
| Sprite | Atlas sprite for the box. **none** draws no box (text-only button); empty draws a plain rectangle. The line below shows which state sprites (hover, press, disabled) the atlas has. |
| Use sprite's own size | Sets width and height to the sprite's rectangle. |
| Tint the art / Tint / Tint alpha | Colour multiplied into the art. Untinted art shows as painted; white art needs a tint to get colour. |
| Text / Font size / Text colour / Text alpha | The text and how it looks. |
| Align | Labels only: left, centre or right. By default it follows the anchor side. |
| Shadow / Shadow px / Shadow a | Drop shadow on or off, its distance and its opacity. |


### Button group and actions

| Field | Meaning |
| --- | --- |
| Enabled | Disabled buttons grey out and can't be clicked or picked. |
| Action | What the button does. You can type it, but the **Build** row is easier: pick a kind, fill in the box next to it if needed, then **Set** (replace) or **Add after** (chain). |
| Up / Down, Left / Right | Which button the arrow keys go to from this one. Empty moves through the buttons in list order. |


| Action | Effect |
| --- | --- |
| close | Closes the menu. |
| back | Goes to the previous page, or closes the menu on the first page. |
| page:NAME | Opens the page called NAME. |
| command:TEXT | Runs a console command, for example **command:map mplayer**. |
| quit | Quits the game. In Sandbox this closes the editor, so don't use it while testing there. |
| none | Does nothing by itself. Use it for buttons your graph handles. |
| Parts run left to right, joined with **\|**, for example **close\|command:map mplayer**. Every click also sends **Menu** **Button Clicked** with the button's Name, whatever the action. |  |


### Before you save
• **F7 (Check for problems)** lists: no pages, a missing start page, repeated page or button names, buttons
with no name, **page:** actions that point at missing pages, unknown actions, arrow-key targets that don't exist, and sprites that aren't in the atlas. • **File > Save** (Ctrl+S), then **File > Copy game paths**. This copies the Layout File and Atlas File paths, already in game form, ready to paste into the component.

## 2.8 The Menu Editor: actions, keys and pages

| Row | What it does |
| --- | --- |
| **Action** | What the button does. Parts run left to right, joined with \|, e.g. close\|command:map mplayer. |
| **Build** + **Set** / **Add after** | Pick an action from the list: Set replaces the Action, Add after adds it with a \|. |
| **Up / Down**, **Left / Right** | Where the arrow keys or pad go from this button. Empty = the next button in list order. |
| **Page Name** | Renaming a page also fixes every page: action that points to it. Press Enter to apply. |

Every click also sends **Menu Button Clicked** with the button's Name, so a graph can do more on top of the Action.

> **Tip**
> The in-game menu works best as its own layout file with its own atlas, apart from the main menu.


