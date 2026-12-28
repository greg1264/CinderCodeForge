# 2.7 The Atlas Editor: Sprite group
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: Sprite group: Field, Name, X, Y / Width, height, Left, right / Top, bottom, Margins scale with height (pills), Trim to art, Clear margins
status: reference (svfire manual v48)
---
### Sprite group

| Field | Meaning |
| --- | --- |
| Name | The name menus and HUD elements ask for. Names must be unique. |
| X, Y / Width, height | The rectangle in image pixels. |
| Left, right / Top, bottom | Nine-slice margins in image pixels. These edges keep their size when the sprite is stretched, so corners and borders stay sharp. All zero means the whole picture stretches. |
| Margins scale with height (pills) | Margins grow with the drawn height instead of staying fixed. Use it for rounded bars and pill buttons so the ends stay round at any size. Leave it off for panels. |
| Trim to art | Shrinks the rectangle to the visible pixels inside it (Ctrl+T). |
| Clear margins | All margins to zero. |
| Quarter margins | Each margin a quarter of the sprite's size. A good start for panels and square buttons. |
| Pill margins | Left and right margins half the height, top and bottom zero, scaling on. For rounded bars and pill buttons. |
