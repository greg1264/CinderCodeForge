# 2.13 Shaped HUD bars
tags: shaped, hud, bars, ui, svfire, manual, cryengine
about: A bar can be any shape: a heart, a body, a curved strip. Two sprites make it: a track for the empty part, and a fill that is cut at the valu
status: reference (svfire manual v48)
---

# 2.13 Shaped HUD bars
A bar can be any shape: a heart, a body, a curved strip. Two sprites make it: a track for the empty part, and a fill that is cut at the value.

> **Quick start**
> 1. In SimpleUI's HUD tab, select the bar.
> 2. In the Bar group click **Bar shape from picture...** and pick a picture (a see-through PNG works best).
> 3. Type a **Sprite name**, then **Add to atlas and use on the bar**.
> 4. Pick **Fill dir**: **Up** for a body or a heart.
> 5. Save the layout, then restart Sandbox so the game loads the new atlas pixels.


> **Tip**
> **Set HUD Bar Sprites** swaps the shape while the game runs (a poisoned body, a broken shield). Empty keeps the layout's sprite.


> **Common Mistake**
> A stretched shape. The bar's Width and Height must match the sprite's shape. Tick **Match the bar's** **width to the shape**, or set Width = Height x the shape's width / height.


### It works if…

**It works if…**
- The shape shows in the HUD preview and in game.
- At 55 / 100 the fill stops halfway, from the Fill dir edge.
- F7 in the Atlas tab finds no missing bar sprites.

*Every setting and node is on the next pages: "2.13 Shaped HUD bars: in detail".*

## 2.13 Shaped HUD bars: in detail
Every bar draws two sprites from Simple HUD's atlas: the **track** over the whole bar and the **fill** over the filled part. Each bar can name its own pair. The fill sprite is cut at the value, never squashed, so a shape reads right at any value.

### Bar group

| Field | What it does |
| --- | --- |
| Fill dir | Right grows from the left edge, Left from the right, Up from the bottom, Down from the top. |
| Track sprite | Atlas name for the empty part. Empty = bar_bg (bar_bg_tall on bars over 64 px when the atlas has it). none = no track. |
| Fill sprite | Atlas name for the filled part. Empty = bar_fill. none = no fill. |
| Glow behind the fill | The soft bar_glow halo. Untick it for shapes: the glow is a pill. Simple HUD's Bar Glow sets its strength. |
| Track col, Track a | Tint and opacity of the track. White art takes the colour. |
| Colour, Alpha (Element group) | Tint and opacity of the fill. |
| Text X, Text Y | Moves the label and value off the bar's centre, e.g. beside a body. |
| Bar shape from picture... | Traces a picture into a track + fill pair (next page). |

A name that isn't in the atlas draws a plain box, the same as before. F7 lists named bar sprites the atlas doesn't have.

> **Changed**
> The game now reads **Fill dir**. Before, every bar filled Right whatever the layout said. A layout saved with another Fill dir now fills that way.


## 2.13 Shaped HUD bars: from a picture

| Step | Do this |
| --- | --- |
| 1 | **Picture**: any picture. A PNG with a see-through background works best; an outline drawn on white works too. |
| 2 | **Shape from**: Auto, Alpha (pixels more opaque than the first number) or Background (colours further than the second number from the picture's edge colour). **Fill holes** makes an outline drawing solid; **Invert** swaps shape and background. |
| 3 | **Sprite name** makes NAME_track and NAME_fill. **Width, height**: the shape is fitted inside, keeping its proportions. **Width from the shape** removes empty sides. |
| 4 | **Padding, grow**: empty pixels around it; fatter or thinner. **Edge softness**: 1 = crisp. |
| 5 | Track: **Outline** (a white line just inside the edge) and **inside** alpha (0 = see-through, 255 = solid). |
| 6 | Fill: **Keep the picture's colours**, or white for the bar's colour to tint. |
| 7 | **Match the bar's width to the shape**, then check **On the HUD** with the Value slider and Fill dir. |
| 8 | **Add to atlas and use on the bar**. Save the layout. |

Step 8 packs both sprites into the layout's atlas (Replace or Keep both on a name clash), saves the atlas, then sets Track sprite, Fill sprite and Fill dir on the bar and turns its Glow off. **Save as PNGs...** writes the two files instead.

### Nodes
On the Simple HUD component. Index is the bar's slot, 1 to 6.

| Node and pins | What it does |
| --- | --- |
| **Set HUD Bar Sprites** ['m', 'In: Index, Track Sprite, Fill Sprite. Out:'] ['m', 'Success'] | Draws this pair from the HUD's atlas. Empty keeps the layout's sprite for that part; none draws nothing. |
| **Get HUD Bar Sprites** ['m', 'In: Index. Out: Found, Track Sprite, Fill Sprite'] | The names it draws now: a Set change, else the layout's, else bar_bg /bar_fill. |
| **Set HUD Bar Fill Direction** ['m', 'In: Index, Direction. Out: Success'] | Right, Left, Up or Down. |
| **Get HUD Bar Fill Direction** ['m', 'In: Index. Out: Direction'] | A Set change, else the layout's Fill dir. |

Set changes stay through Apply HUD Layout and go back when game mode ends.
From C++: **CSimpleHUDComponent** in GameTokenSchematyc.h has SetHUDBarSprites, GetHUDBarSprites, SetHUDBarFillDirection and GetHUDBarFillDirection (EHUDBarFill Right, Left, Up, Down).

### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| A plain box instead of the shape | The name isn't in Simple HUD's Atlas File, or the game still has the old texture: restart Sandbox after saving the atlas. |
| The shape looks squashed | Bar Width / Height don't match the sprite: Match the bar's width to the shape. |
| A pill-shaped glow around the shape | Glow behind the fill is ticked. |
| An old bar fills the wrong way | Its layout had a Fill dir other than Right, which the game used to ignore. Set it back to Right. |
| The fill looks dark | Keep the picture's colours is on but the bar's Colour isn't white. |
| Icons drawn inside the minimap after Repack | The layout's Atlas image points at a .thmb.png. Clear that field. |


