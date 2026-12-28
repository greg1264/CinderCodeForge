# 5.6 CryLevelGen: vegetation, setups and safety: Safety
tags: crylevelgen, vegetation, setups, and, safety, tools, svfire, manual, cryengine
about: • Read, edit, rewrite.
status: reference (svfire manual v48)
---
### Safety
• **Read, edit, rewrite.** Every Generate re-reads the level from disk rather than trusting anything remembered,
and says so if Sandbox has saved it since you picked it. If the level size changed, the run stops. • **Checked before it is swapped in.** The rebuilt file is read back and checked; if anything does not add up, it is deleted and the level is left untouched. • **Atomic, with a backup.** The new file replaces the old in one step, and the old one is kept as **.levelgen.bak**. • **Parts it does not understand** are copied through untouched.

| File in the level | What CryLevelGen writes there |
| --- | --- |
| leveldata/heightmap.dat | Terrain heights, painted layers, and the links between layers and vegetation. |
| leveldata/vegetationmap.dat | The Vegetation tab's plants. |
| layers/*.lyr | Models, road edge models and fence segments, added as text so hand-placed objects stay as they were. |

If a level does get damaged: close Sandbox and, in the level's leveldata folder, copy heightmap.dat.levelgen.bak over heightmap.dat (and vegetationmap.dat the same way if needed). Sandbox's own .bak and .bak2 files are older snapshots and work as a second fallback.
