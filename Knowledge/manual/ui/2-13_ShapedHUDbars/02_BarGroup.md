# 2.13 Shaped HUD bars: Bar group
tags: shaped, hud, bars, ui, svfire, manual, cryengine
about: A name that isn't in the atlas draws a plain box, the same as before.
status: reference (svfire manual v48)
---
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
