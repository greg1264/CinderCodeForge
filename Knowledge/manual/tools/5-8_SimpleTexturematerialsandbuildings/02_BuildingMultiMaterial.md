# 5.8 Simple Texture: materials and buildings: Building / multi-material
tags: simple, texture, materials, and, buildings, tools, svfire, manual, cryengine
about: A building or other large model often has several material slots: walls, trim, glass, and invisible physics proxies.
status: reference (svfire manual v48)
---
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
