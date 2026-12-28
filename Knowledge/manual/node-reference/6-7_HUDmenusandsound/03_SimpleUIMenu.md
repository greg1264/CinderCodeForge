# 6.7 HUD, menus and sound: Simple UI Menu
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: C++: CSimpleUIMenuComponent, in Components/SimpleUIMenu.h.
status: reference (svfire manual v48)
---
### Simple UI Menu
**C++:** CSimpleUIMenuComponent, in Components/SimpleUIMenu.h. Get it with GetComponent<CSimpleUIMenuComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Show Menu** ['m', 'Out: Opened'] | Opens the menu on its start page; only needed when the toggle key is not enough. |
|  |  |
| **Hide Menu** ['m', 'Out: Closed'] | Closes the menu and restores input, cursor, HUD and screen effects. |
|  |  |
| **Toggle Menu** ['m', 'Out: Open'] | Opens the menu if closed, closes it if open. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Menu Open** ['m', 'Out: Open'] | True while the menu is showing. |
|  |  |
| **Go To Menu Page** ['m', 'In: Page'] ['m', 'Out: Found'] | Shows a page by name, opening the menu first if needed. |
|  |  |
| **Set Menu Button Text** ['m', 'In: Button Name, Text'] ['m', 'Out: Found'] | Changes the text of every button with this name; kept across layout reloads. |
|  |  |
| **Set Menu Label Text** ['m', 'In: Label Name, Text'] ['m', 'Out: Found'] | Changes the text of every label with this name, on any page; kept across layout reloads. |
|  |  |
| **Set Menu Sprite** ['m', 'In: Element Name, Sprite'] ['m', 'Out: Found'] | Changes the picture of every panel or button with this name to a sprite from the menu's atlas; kept across layout reloads. An empty sprite draws a plain box, none draws nothing. |
|  |  |
| **Set Menu Button Enabled** ['m', 'In: Button Name, Enabled'] ['m', 'Out: Found'] | Greys out or re-enables every button with this name; disabled buttons cannot be clicked or selected. |
|  |  |
| **Get Menu Field Text** ['m', 'In: Field Name'] ['m', 'Out: Text'] | What is currently typed in a menu field. |
|  |  |
| **Set Menu Field Text** ['m', 'In: Field Name, Text'] ['m', 'Out: Found'] | Fills in a menu field, for example with a suggested save name. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Menu Button Clicked** ['m', 'Pins: Button Name, Page, Text'] | Sent when a Simple UI Menu button is activated; the button's own action has already been queued. |
| **Menu Text Entered** ['m', 'Pins: Field Name, Text'] | Sent when the player finishes typing in a menu field, for a character or save name. |
| **Menu Opened** ['m', 'No pins'] | Sent after the Simple UI Menu opens. |


| Signal and pins | When it is sent |
| --- | --- |
| **Menu Closed** ['m', 'No pins'] | Sent after the Simple UI Menu closes. |
| **Menu Page Changed** ['m', 'Pins: Page'] | Sent when the Simple UI Menu shows a different page. |
