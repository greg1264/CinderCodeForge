# 5.15 Engine change: glTF and GLB import: When it goes wrong
tags: engine, change, gltf, and, glb, import, tools, svfire, manual, cryengine
about: When it goes wrong: Symptom, Clips won't play; the timeline is 0.03 s, The model is invisible, about 2 cm tall, Default.mtl errors in the console, One clip keeps playing, "Invalid matrix ignored"
status: reference (svfire manual v48)
---
### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| 0 clips: "it has bones and animation but no skinned mesh" | An animation-only file. Set Skin from to the character's file, or export with Contents Default. |
| Clips won't play; the timeline is 0.03 s | Character Tool's Bind Pose is on. Turn it off. |
| The model stands on its tail when a clip plays | Imported with an older converter. Import again into a fresh folder. |
| The model is invisible, about 2 cm tall | That was Mesh2Motion's own FBX export (centimetre label, metre values). Use its GLB. |
| Default.mtl errors in the console | The Animated Mesh Material field says Default. Clear it. |
| One clip keeps playing | Animated Mesh Default Animation is set. Clear it. |
| "Invalid matrix ignored" | An odd entity or component scale. Reset scales, then scale the Animated Mesh only. |
| A .glb dragged into the Asset Browser does nothing | Only the batch importers read glTF. Use Batch import. |
