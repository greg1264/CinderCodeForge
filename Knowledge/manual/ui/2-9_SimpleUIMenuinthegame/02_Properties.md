# 2.9 Simple UI Menu in the game: Properties
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: Properties: Property, Layout File, Textures/UI/menu.menu.xml, Atlas File, Textures/UI/ui_atlas.xml, Toggle Key, tab
status: reference (svfire manual v48)
---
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
