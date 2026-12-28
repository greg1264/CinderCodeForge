# 5.7 Simple Texture: making a texture
tags: simple, texture, making, tools, svfire, manual, cryengine
about: Make a CRYENGINE-ready texture set from a photo or noise, inside Sandbox.
status: reference (svfire manual v48)
---

# 5.7 Simple Texture: making a texture
Make a CRYENGINE-ready texture set from a photo or noise, inside Sandbox.

> **Quick start**
> 1. **Tools > Simple Texture**. **Source**: Generate from noise, or Start from a photo.
> 2. Move the sliders. Check **View > Lit** and **Tile 2x2**.
> 3. Read the checker list. Fix the orange lines.
> 4. **Size**: **Use it** applies the suggested pixel size.
> 5. Pick a folder in Assets, a lowercase name, and **Export textures**.


> **Tip**
> The pane brings back your last settings and photo when it opens. **Save settings...** keeps them in a file, so the texture can be regenerated later.


> **Common Mistake**
> Bigger is not better: 4096 costs sixteen times the memory of 1024.


### It works if…

**It works if…**
- No orange lines in the checker.
- Bumps read as bumps under Lit.
- Sandbox turns the exported .tif files into .dds without errors.

*Every setting and node is on the next pages: "5.7 Simple Texture: making a texture: in detail".*

## 5.7 Simple Texture: making a texture: in detail
Simple Texture makes CRYENGINE-ready texture sets. It is a Sandbox pane, **Tools > Simple Texture**, and replaces the CryTexGen exe: same settings, same checker, same files. Start from a photo or from generated noise, adjust with sliders, and export. The checker says what is wrong and how to fix it, including what pixel size to use.

| Step | Do this |
| --- | --- |
| 1 | Open **Tools > Simple Texture** and stay on the **Texture** tab. **Source**: Generate from noise, or Start from a photo and **Import image...** (PNG, JPG, TIF or BMP). |
| 2 | Adjust the sliders. The preview updates a moment after you stop moving one. |
| 3 | Use **View** to look at each map. **Lit** is the useful one: swing **Light direction** round and check that bumps read as bumps. Tick **Tile 2×2** to spot seams. |
| 4 | Read the checker list. Orange lines are worth fixing, and each one says how. |
| 5 | **Size**: how many metres one repeat covers and how close the player gets. **Use it** applies the suggested size. |
| 6 | **Material** : Object or Terrain layer, and a surface type (chapter 5.8). |
| 7 | **Export**: pick a folder inside your project's Assets, give a lowercase name, and press **Export textures**. |


### Noise and photo

| Noise type | Good for |
| --- | --- |
| Clouds | Dirt, mud, sand, general ground. |
| Ridged | Rock, bark, cracked earth. |
| Pebbles | Gravel. |
| Stones | Cobbles, flagstones, dried mud. |
| **Scale** is how many features fit across one repeat; it is a whole number so the texture always tiles. **Detail layers** and **Roughness** add and strengthen finer grit. **Low colour** and **High colour** colour the low and high areas, and **Colour variation** adds broad patches so it is not flat. **New seed** rolls a different pattern. |  |
| • **Remove lighting** divides out the photo's own light and shadow, so it does not look lit twice in game. |  |
| • **Make seamless** blends each edge with the opposite one so the photo tiles. 0.15 to 0.25 is usually enough. |  |
| • **Crop to square** uses the centre square; untick it to stretch instead. |  |


### Colour, height and gloss

| Setting | What it does |
| --- | --- |
| Brightness, Contrast, Saturation | Colour corrections. 0 is unchanged. |
| Height blur | Softens bumps. The height map comes from brightness; normals and gloss come from the height. |
| Invert height | Dark areas become raised instead of sunk. |
| Normal strength | How deep the bumps look. |
| Flip green channel | Only if bumps look lit from the wrong side in game. CRYENGINE expects DirectX-style normals, which is the default. |
| Gloss base, Gloss variation | How shiny the surface is, and how much raised areas differ from low ones. White is shiny. |
| Low areas shinier | Puddles and polished dips: the low areas get the shine instead. |


### What gets written

| File | Holds | Used as |
| --- | --- | --- |
| name_diff.tif | Colour | Diffuse |
| name_ddna.tif | Normal in RGB, gloss in alpha | Normal |
| name_displ.tif | Height (tick Also export height) | Height, for parallax |
| name.mtl | A material (tick Also write a material) | See chapter 5.8 |

Plain .tif is enough. Sandbox converts each to .dds the first time it is used, and picks the right settings from the _diff, _ddna and _displ endings.

### Size guidance

| How close | Pixels per metre |
| --- | --- |
| Low: distant or large ground | 256 |
| Medium: most surfaces | 512 |
| High: close-up, first person | 1024 |
| Suggested size is metres covered × pixels per metre, rounded up to a power of two between 256 and 4096. A 2 m ground tile at Medium gives 1024. Memory goes up four times with each step: 4096 costs sixteen times what 1024 does. |  |


### The checker
For photos it checks size, squareness, upscaling, JPEG blocks, transparency, a normal map imported by mistake, clipped blacks and whites, low contrast, uneven lighting and edges that will not tile. For the result it checks colour that is too dark or too bright for engine lighting, normals too strong or too flat, gloss extremes, seams, the size against the pixels per metre you picked, and name and folder problems. The judgements about lighting and seams are measured from the pixels and can be wrong, so they are only ever warnings.
**Save settings...** writes a readable **.texgen.json** with every slider, so a texture can be regenerated or tweaked later; **Load settings...** brings it back.

