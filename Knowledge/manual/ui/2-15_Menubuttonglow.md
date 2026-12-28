# 2.15 Menu button glow
tags: menu, button, glow, ui, svfire, manual, cryengine
about: A soft halo behind a menu panel, button or field, like the HUD bar glow. Always on, or only when the mouse or pad is on it (or only when it 
status: reference (svfire manual v48)
---

# 2.15 Menu button glow
A soft halo behind a menu panel, button or field, like the HUD bar glow. Always on, or only when the mouse or pad is on it (or only when it is not).

> **Quick start**
> 1. **Tools > SimpleUI**, **Menu** tab, open the layout, pick a button.
> 2. Glow group: **Glow** On when hovered (or Always on / Off when hovered).
> 3. **Glow sprite**: a soft sprite in the layout's atlas (pill, glow). The hint says Found in atlas.
> 4. Set **Glow colour**, **Glow alpha** and **Glow size**. The preview shows it at once.
> 5. Save the layout. Ctrl+G and open the menu.


> **Tip**
> No glow sprite in the atlas? Atlas tab > Make sprite > Soft glow 64 makes one called glow. Empty Glow sprite uses glow, then bar_glow.


> **Common Mistake**
> Glow in the editor but not in game: the game needs the menu glow code (Code_MenuGlow1) built into Game.dll. Rebuild Game and restart Sandbox.


### It works if…

**It works if…**
- On when hovered: only the button under the mouse or pad focus glows.
- Disabled buttons never glow.
- Set Menu Glow from a graph switches it in game.

*Every setting and node is on the next pages: "2.15 Menu button glow: in detail".*

## 2.15 Menu button glow: in detail
The glow is drawn behind the element's box as a nine-slice: the sprite's corners stay round, the halo grows by Glow size on every side. Layouts without glow are saved exactly as before.

| Setting | Default | What it does |
| --- | --- | --- |
| **Glow** | Off | Off / Always on / On when hovered / Off when hovered. Panels, buttons, fields. |
| **Glow sprite** | empty | Atlas sprite. Empty = glow, else bar_glow. Missing = no glow (F7 lists it). |
| **Glow colour, alpha** | white, 140 | Tint of the halo. |
| **Glow size** | 12 | How far it reaches past the box, in layout pixels. |


## 2.15 Menu button glow: pulse and art shape
Two newer glow settings: a **pulse** and a glow that **follows the art's shape** instead of a box.

### Pulse (Glow group)

| Setting | Default | What it does |
| --- | --- | --- |
| **Pulse** | off | The glow breathes. It starts bright when the glow turns on. |
| **Pulse speed** | 1 | Pulses per second (0.1 to 5). |
| **Fades to** | 40 % | How dim it gets, as a percent of Glow alpha. |
| **Pulse grow** | 0 | Extra layout pixels at the brightest point. |


### Glow that follows the art
1. Atlas tab, select the sprite (e.g. a logo).
2. **Tools > Make glow from sprite (follows its shape)…** (Ctrl+G). Name it SPRITE_glow, set Spread and Strength, **Add to atlas**.
3. Menu tab, the element's Glow group: **Shape** = Follow the art.
4. Save the atlas and the layout.


> **Tip**
> With Shape Follow the art, Glow size is greyed out: the spread is baked into the glow sprite. Make it again with a bigger Spread for a wider glow.


> **Common mistake**
> A square glow around a round logo: Shape is still Box. Box glow is a nine-slice around the element's box.


### Nodes

| Node and pins | What it does |
| --- | --- |
| **Set Menu Glow** ['m', 'Element Name, Glow. Out: Found'] | Glow as text: off, always, hover or hoveroff. Another word = warning. |
| **Set Menu Glow Color** ['m', 'Element Name, Red, Green, Blue, Alpha'] | 0 to 1, or 0 to 255 when any is above 1. |
| **Set Menu Glow Size** ['m', 'Element Name, Size'] | Layout pixels. |
| **Get Menu Glow** ['m', 'In: Element Name. Out: Found, Glow, Red, Green,'] ['m', 'Blue, Alpha, Size'] | What that element uses now. |

Changes from nodes stay through layout reloads and go back when game mode ends. Flow Graph: **SimpleUI:MenuGlow**. From C++: the same calls on **CSimpleUIMenuComponent** (Components/SimpleUIMenu.h); UISprite::DrawGlow draws it.

