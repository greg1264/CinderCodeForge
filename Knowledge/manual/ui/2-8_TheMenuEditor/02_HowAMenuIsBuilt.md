# 2.8 The Menu Editor: How a menu is built
tags: the, menu, editor, ui, svfire, manual, cryengine
about: A menu has one or more pages.
status: reference (svfire manual v48)
---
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
