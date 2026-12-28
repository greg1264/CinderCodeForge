# 5.5 CryLevelGen: fences and walls
tags: crylevelgen, fences, and, walls, tools, svfire, manual, cryengine
about: Draw a path and fill it with a repeating fence or wall.
status: reference (svfire manual v48)
---

# 5.5 CryLevelGen: fences and walls
Draw a path and fill it with a repeating fence or wall.

> **Quick start**
> 1. **New run...** opens the builder.
> 2. Left-click to lay points. Tick **Closed loop** to join the ends.
> 3. Set the **Segment model** and its real **length** and **axis**.
> 4. Optional: **Place openings** for gates, and a corner post model.
> 5. Generate.


> **Tip**
> Draw the path before the openings. Openings are measured along it and slide if points move.


> **Common Mistake**
> Wrong **Model length axis** lays every segment sideways. Wrong length leaves gaps at every joint.


### It works if…

**It works if…**
- Segments meet with no gaps and follow the ground.

*Every setting and node is on the next pages: "5.5 CryLevelGen: fences and walls: in detail".*

## 5.5 CryLevelGen: fences and walls: in detail
A run is a path you draw on a top-down view of the terrain, filled with a repeating segment model. **New run...** opens the builder and **Edit...** reopens a run you already made.

### Drawing
• **Left-click** on the canvas to lay points. **Closed loop** joins the last point back to the first; nothing snaps, so
do not try to land the final click on the first point. • **Undo point** removes the last point in Draw path mode, or the last opening in Place openings mode. • **Place openings:** switch mode and click near the path. Each click drops a gap of **Opening width**, drawn as a red bar, and any segment overlapping it is skipped. Draw the path first: openings are stored as a distance along it, so moving points afterwards makes them slide. • **The cursor readout** gives live world coordinates you can check against Sandbox.

### Settings

| Setting | Meaning |
| --- | --- |
| Segment model / length (m) | The repeating piece and its real length along its own axis. A wrong length shows as gaps or overlaps at every joint. |
| Model length axis | Which local axis the model runs along. The wrong choice lays every segment sideways. |
| Segment width (m), Extra corner gap (m) | How wide the model is, and extra space for chunky corner posts. Used to pull segments back from corners so they do not overlap. 0 keeps the old behaviour. |
| Pivot along length, Pivot across (m) | Where the model's origin sits. If it is at a corner, pick Start or End, or every panel sits half a length off. |
| Extra yaw (deg) | Only if the model is not built facing along its axis. |
| Stretch segments to fit each edge | Scales slightly so whole segments fill each edge. Off keeps exact size and splits the leftover at both ends. |
| Pitch segments to match the slope | Tilts each segment to the ground. Off leaves them level, which stair-steps on a slope. |
| Gap / overlap (m) | 0 is flush. Positive leaves gaps for spaced palings; negative overlaps to hide seams. |
| Second model, its length | A second model mixed into the run, such as a post between panels. Each model uses its own real length. |
| Mix pattern, Every N segments, Random chance (%), Mix seed | Every Nth segment (2 alternates, 3 gives two panels then a post), or a random mix with a seed so it comes out the same every time. |
| Corner post model | Optional. Dropped at every point to hide the join; posts follow the corner's bisector and stay upright. |
| Placed as, Sink (m) | Object type, and how far segments sink into uneven ground. |
| Flatten radius / blend (m) | Levels the ground under each segment; overlapping discs cut a level corridor for a wall. |
| Segments are placed per edge and never span a corner, and each samples the ground at its two ends, so neighbours meet at exactly the same height instead of stepping. |  |


