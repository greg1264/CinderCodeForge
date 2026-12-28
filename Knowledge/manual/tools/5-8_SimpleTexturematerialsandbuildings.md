# 5.8 Simple Texture: materials and buildings
tags: simple, texture, materials, and, buildings, tools, svfire, manual, cryengine
about: Write a material, or fill every slot of a building's material.
status: reference (svfire manual v48)
---

# 5.8 Simple Texture: materials and buildings
Write a material, or fill every slot of a building's material.

> **Quick start**
> 1. Tick **Also write a material (.mtl)** before exporting.
> 2. Pick **Object** or **Terrain layer**, and a **Surface type**.
> 3. Building: the **Building / multi-material** tab, then **Open model (.cgf)...**.
> 4. Pick an **Action** per slot: Keep, Textured, Proxy or Unused.
> 5. Read the checker, then **Write material**.


> **Tip**
> Existing slots default to Keep, so their detail maps and blend layers stay as they are.


> **Common Mistake**
> The export folder must be inside a project's Assets, or the material is skipped. The checker says why.


### It works if…

**It works if…**
- The material shows in the Material Editor.
- Footsteps and bullets use the right surface.

*Every setting and node is on the next pages: "5.8 Simple Texture: materials and buildings: in detail".*

## 5.8 Simple Texture: materials and buildings: in detail

### Writing a material
Tick **Also write a material (.mtl)** and the export writes a material next to the textures, with paths relative to the project's Assets folder. If the export folder is not inside a project's Assets, the textures are still written but the material is skipped, and the checker says why.

| Material type | Shader | Use it for |
| --- | --- | --- |
| Object: rocks, walls, props | Illum | Assign in the Material Editor, or drag onto a mesh. |
| Terrain layer | Terrain.Layer | Set as a layer's material in the Terrain Editor. |


| Setting | Meaning |
| --- | --- |
| Surface type | Footsteps and bullet impacts. Read from the project's own surface types. |
| Tiling | Repeats per unit. Defaults: 1 for objects, 0.3 for terrain, as in the project's terrain materials. |
| Reflectance | 0.01 to 0.04 for ground, stone and brick. |
| Parallax from height (POM) | Uses the height map for depth. Needs **Also export height**. |
| The format was matched against the project's own materials. Detail decals, blend layers, emissive and alpha are not written; add them in the Material Editor, and Sandbox keeps everything else as written. |  |


### Building / multi-material
A building or other large model often has several material slots: walls, trim, glass, and invisible physics proxies. The **Building / multi-material** tab fills in all of them at once. In the exe it was a separate window; in the pane it is the second tab, and it remembers the last model folder.

| Step | Do this |
| --- | --- |
| 1 | **Open model (.cgf)...** The slots are read from the model, and its existing .mtl is found where the engine looks for it and loaded. |
| 2 | Each row is one slot, in order. The engine matches slots by position, so the order is fixed. |
| 3 | Choose an **Action** for each slot (below). **Pick texture for slot...** or **Use last Simple Texture export** fills a textured slot; the matching _ddna and _displ are found automatically. |
| 4 | Read the checker list, then **Write material**. The previous file is kept as .mtl.texgen.bak. |


| Action | What happens to the slot |
| --- | --- |
| Keep | Copied through exactly as it is, detail maps, blend layers and all. |
| Textured | Uses a texture set from the Texture tab, written as an Illum sub-material. |
| Proxy | Never drawn; its Surface type decides bullet impacts and footsteps. |
| Unused | An invisible placeholder. |
| Existing slots default to Keep. Missing proxy slots become Proxy with a surface type guessed from the name (proxy_wood becomes mat_wood, if the project has it); missing drawn slots need a texture. The checker reports a slot count that does not match the model, drawn slots set invisible, proxies given textures, textured slots with no _ddna, and proxy surface types left at default. |  |


### What the pane adds

| Change | What it means |
| --- | --- |
| Open it from Sandbox | **Tools > Simple Texture**. Dock it or float it like any Sandbox pane. |
| Last session comes back | The last settings and photo are there when the pane opens again. |
| Dialogs start in Assets | Import, export and settings dialogs start in the open project's Assets. |
| Export in the background | Sandbox keeps responding while a big texture set is written. |
| Two tabs, one pane | Texture, and Building / multi-material. The second tab remembers the last model folder. |
| Settings files | **Save settings...** still writes .texgen.json (the filter is called Texture settings). Files saved by the exe load as they are. |


### Good to know
• Noise textures come out exactly as the exe made them. Photo textures can differ very slightly, because the
pane resizes photos with its own bicubic filter. • The .tif files are written with LZW compression, as RGB, or RGBA when there is an alpha. Colour is never premultiplied by the alpha. • The first time, check that Sandbox turns the new .tif files into .dds: look at the texture in the Asset Browser, and for errors in the console. • The texts say Simple Texture where the exe said CryTexGen. Everything else, including the checker's wording, is the same.
Simple Texture is a Sandbox plugin in the engine source (Code/Sandbox/Plugins/EditorSimpleTexture). Rebuild it with the engine solution, not the Code project (chapter 3.13).

