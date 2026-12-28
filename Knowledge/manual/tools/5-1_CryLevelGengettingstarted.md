# 5.1 CryLevelGen: getting started
tags: crylevelgen, getting, started, tools, svfire, manual, cryengine
about: Point CryLevelGen at a level Sandbox already made.
status: reference (svfire manual v48)
---

# 5.1 CryLevelGen: getting started
Point CryLevelGen at a level Sandbox already made.

> **Quick start**
> 1. In Sandbox, make the project and an empty level. Then **close Sandbox**.
> 2. Tab 1: **Project root**, then pick the **Level**.
> 3. **Confirm level size**. It is read from the level, not typed.
> 4. Run **Verify orientation** once. Check the spike and dome in the level.
> 5. Fill the other tabs, then **Generate**.


> **Tip**
> Every write keeps a **.levelgen.bak** next to the original. Read the Log after every run.


> **Common Mistake**
> Sandbox open while generating: it overwrites your changes the next time it saves.


### It works if…

**It works if…**
- The spike and dome are where Verify said.
- The Log finishes with no errors.

*Every setting and node is on the next pages: "5.1 CryLevelGen: getting started: in detail".*

## 5.1 CryLevelGen: getting started: in detail
CryLevelGen fills in CRYENGINE levels you have already created in Sandbox. It generates terrain, paints surface layers, carves roads, scatters models by rule, builds fence and wall runs along paths you draw, and grows engine vegetation.
It never creates a level from scratch. You make the project and an empty level in Sandbox, point the tool at them, and it patches the files Sandbox wrote. The parts nobody wants to reverse-engineer stay exactly as the editor left them.

### Before you start
• **Close Sandbox before generating.** If the level is open, the editor holds the files and overwrites your
changes the next time it saves. • **Run Verify orientation once per project.** It takes a minute and rules out a whole class of silent errors (below). • **Every write keeps a backup.** Files are written to a temporary name and swapped in atomically, leaving a **.levelgen.bak** beside the original.

### The window
Six tabs, left to right in the order you work. **Generate**, **Save config...**, **Load config...** and the **Log** sit below the tabs, so they stay visible whichever tab is open. The log reports everything the tool does and is the first place to look when a run does not do what you expected.

| Tab | What it holds | Chapter |
| --- | --- | --- |
| 1. Project & Level | Project folder, level, confirmed size, Verify orientation. | 5.1 |
| 2. Terrain | Fractal terrain settings and the terrain layer rules. | 5.2 |
| 3. Roads | Roads carved into the terrain, painted and lined with edge models. | 5.3 |
| 4. Models | Models to scatter, one row per model, with placement rules. | 5.4 |
| 5. Fences & Walls | Paths drawn on a map, filled with repeating segments. | 5.5 |
| 6. Vegetation | Engine vegetation grown from painted terrain layers. | 5.6 |


### Tab 1: project, level and size
**Project root**: browse to the folder holding the .cryproject file. The tool also checks one level down and one level up, so landing close is good enough. If it cannot find a project it lists the folders it did see, which usually makes the mistake obvious.
**Level**: every level under Assets/Levels that has a heightmap.
**Confirm level size**: read from the level, never typed. Size and resolution are fixed when Sandbox creates the level, so reading the real value makes this a check: every setting after it is bounded by a number known to be true.

### Verify orientation
Terrain is stored as a flat array, and which way its rows run was measured rather than documented. Verify orientation writes two unmistakable test shapes at known positions and tells you where to look.

| Marker | Shape | Expected position |
| --- | --- | --- |
| Spike | Tall and narrow, about 200 m | One quarter across, three quarters up |
| Dome | Low and wide, about 112 m | Three quarters across, one quarter up |
| The exact coordinates are printed to the log. Open the level and check both markers. If they are swapped, tick **Transpose X/Y (only if Verify says so)** and run it again. Once it is right you never touch it again for that project. |  |  |

A transposed axis is invisible in ordinary use: randomly scattered trees look right either way. You would only find out when a road or fence you drew landed in the wrong place, by which point the cause is far from obvious.

