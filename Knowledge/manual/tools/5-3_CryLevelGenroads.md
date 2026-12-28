# 5.3 CryLevelGen: roads
tags: crylevelgen, roads, tools, svfire, manual, cryengine
about: Carve roads into the terrain, paint them and line them.
status: reference (svfire manual v48)
---

# 5.3 CryLevelGen: roads
Carve roads into the terrain, paint them and line them.

> **Quick start**
> 1. Roads tab: add a road and set its **Width**.
> 2. Left-click to lay points. Drag to move. Right-click to delete.
> 3. Click near another road to join onto it.
> 4. Optional: a **Paint terrain layer** and an edge model.
> 5. Generate.


> **Tip**
> The steepest grade shows live, with a warning above 15%.


> **Common Mistake**
> Road paint needs the level to have layer data. Paint any layer once in Sandbox, save, then generate again.


### It works if…

**It works if…**
- The road is flat across and smooth along.
- Scatter stays off it.

*Every setting and node is on the next pages: "5.3 CryLevelGen: roads: in detail".*

## 5.3 CryLevelGen: roads: in detail
Roads are shaped into the terrain itself, then optionally painted with a terrain layer and lined with an edge model. They are built straight after terrain, so models, fences and layer rules all see the finished road, and Models-tab scatter keeps off them.

### Drawing a road
• **Left-click** adds a point. The first point is drawn green. • **Drag a point** to move it; **right-click** a point to delete it. • **Junctions:** a click within a few pixels of another road snaps onto its centre line. Other roads are drawn
faintly at their real width, so you can see where they are. • **The steepest grade** is shown live, with a warning above 15%.

### How a road is made
A smooth curve is run through your points (it cannot loop or form kinks). The ground height along it is averaged over **Grade smoothing** metres, so the road cuts through bumps and builds up over dips. Every bit of ground within half the **Width** is set to that height, level across the road, and beyond the edge **Shoulder blend** eases back to the natural ground. The ends of an open road ease back to the real ground, so a road drawn to end on another one meets its surface exactly.

| Setting | Effect |
| --- | --- |
| Name | How the road is listed on the tab. |
| Width (m) | The flat road surface. |


| Setting | Effect |
| --- | --- |
| Shape the terrain | Off leaves the ground alone; paint and edge models still apply. |
| Shoulder blend (m) | Soft cut and embankment sides. 0 is a hard edge. |
| Grade smoothing (m) | Metres of height averaging along the road. 0 follows the ground exactly. |
| Smooth curves through the points | Off gives straight lines between points. |
| Closed loop | Ring roads and race tracks. |
| Paint terrain layer | Painted under the road surface, over whatever the layer rules chose. |
| Keep scatter clear (m) | Models-tab scatter stays this far beyond the road edge. |
| Model, Spacing, Offset from edge, Sides | An edge model repeated along one or both edges: posts, lamps, markers. |
| Extra yaw, Sink, Placed as | Turn, sink and object type for the edge models, as on the Models tab. |


### Order and overlaps
Generate runs terrain, then **roads**, then layer rules, models, fences and flatten pads. After the pads, the road surface is stamped again, so a pad or fence next to a road cannot dent it. Where roads overlap, the later one in the list wins. Edge models that would land on another road are skipped, so posts do not march across a junction, and the left-hand row is turned to face the road like the right.
Road paint needs the level to already have layer data. If it has none, paint any layer once in Sandbox, save, and generate again. Painting roads with a layer that has no vegetation keeps grass and trees off them for free.

