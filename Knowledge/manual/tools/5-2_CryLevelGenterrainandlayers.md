# 5.2 CryLevelGen: terrain and layers
tags: crylevelgen, terrain, and, layers, tools, svfire, manual, cryengine
about: Make the ground, and paint layers by slope and height.
status: reference (svfire manual v48)
---

# 5.2 CryLevelGen: terrain and layers
Make the ground, and paint layers by slope and height.

> **Quick start**
> 1. Tick **Generate terrain**. Set **Base** above the water and pick an **Amplitude**.
> 2. **Feature size** for hill size. **Octaves** 5 or 6.
> 3. Tick **Paint terrain layers**. Add rules: layer, slope, height.
> 4. Put specific rules (rock on steep ground) above general ones.
> 5. Generate.


> **Tip**
> Same **Seed** and settings always give the same terrain. Change it to roll again.


> **Common Mistake**
> The tool only uses layers that already exist. Make them in Sandbox's Terrain Editor first.


### It works if…

**It works if…**
- Hills and the layers on them look right in Sandbox.

*Every setting and node is on the next pages: "5.2 CryLevelGen: terrain and layers: in detail".*

## 5.2 CryLevelGen: terrain and layers: in detail
The Terrain tab has two parts: the height of the ground, and the rules that paint surface layers on it. Tick **Generate terrain** and **Paint terrain layers** for whichever you want this run to do; both happen in one pass over the file.

### Terrain generation
Terrain is fractal noise: several layers of smooth noise added together, each finer and fainter than the last.

| Setting | What it does |
| --- | --- |
| Seed | Same seed and settings always give the same terrain. Change it to roll again. |
| Base (m) | The floor. Keep it above the level's water level or you get a flooded map. |
| Amplitude (m) | How far the highest peaks rise above the base. |
| Feature size (m) | Size of the largest landforms. Large values give broad rolling hills; small values a busy, noisy surface. |
| Octaves | Layers of detail. Five or six is the useful range. Beyond about seven you add detail finer than the terrain grid can show, so it costs time and shows nothing. |
| Island falloff | Lowers the ground towards the map edges, so land sits in the middle surrounded by water. |
| Only the height data is replaced. The compiled terrain data is copied through untouched and Sandbox rebuilds it the next time it loads the level. The file is streamed piece by piece, so even an 8192 level (about 960 MB on disk) uses only a small, fixed amount of memory. |  |


### Terrain layers
Rules assign the level's existing surface layers by slope and height. They are checked top to bottom and the **first match wins**, so specific rules go above general ones; use the arrow buttons to reorder. Untick **On** to skip a rule without deleting it. Ground matching no rule gets the layer chosen in **Unmatched ground**.

| Order | Layer | Min slope | Max slope | Min Z | Max Z | Effect |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | rock | 35 | 90 |  |  | Cliffs, wherever they occur |
| 2 | sand | 0 | 90 |  | 36 | Shoreline band below 36 m |
| 3 | grass | 0 | 35 |  |  | Everything else that is not steep |
| Layers come from the level's own layer table. Create them in Sandbox's Terrain Editor first: the tool assigns existing layers rather than creating them, because a new layer also needs a material, a texture and a header entry, and the editor already does that well. A Simple Texture terrain material (chapter 5.7) is a good source for one. |  |  |  |  |  |  |

Painting a layer does not by itself place grass. Grass and trees that grow on a layer come from the Vegetation tab (chapter 5.6), which ties each plant to the layers it grows on.

