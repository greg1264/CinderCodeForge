# 2.10 Minimap and world map: When it goes wrong
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: When it goes wrong: Symptom, Blips or arrow are plain squares, Map is black or missing, Re-made picture looks the same, Stripes, map slides off its picture, Blips in the wrong place, Colours all one shade
status: reference (svfire manual v48)
---
### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Blips or arrow are plain squares | The sprite is not in that layout's atlas. Add map_arrow, blip and blip_diamond to it in the Atlas Editor, then restart Sandbox. |
| Map is black or missing | Map picture is a .png, or the .dds failed to load. A picture that failed stays failed until Sandbox restarts. |
| Re-made picture looks the same | Same file name: the old one is still loaded. Restart Sandbox. |
| Stripes, map slides off its picture | The centre is off the picture. Editor.log shows [Minimap] centre is off the picture. Check World corner and World size m. |
| Blips in the wrong place | Change Picture turn or Mirror until they match the ground. |
| Colours all one shade | Max height doesn't match Terrain > Resize. Make the picture again. |
| Screen jerks when turning | Not the minimap. Dense trees and grass need Auto Merged; save and reload the level. |
