# 5.7 Simple Texture: making a texture: Simple Texture: making a texture: in detail
tags: simple, texture, making, tools, svfire, manual, cryengine
about: Simple Texture makes CRYENGINE-ready texture sets.
status: reference (svfire manual v48)
---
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
