# 5.6 CryLevelGen: vegetation, setups and safety
tags: crylevelgen, vegetation, setups, and, safety, tools, svfire, manual, cryengine
about: Grow grass and trees from painted layers, and save your setup.
status: reference (svfire manual v48)
---

# 5.6 CryLevelGen: vegetation, setups and safety
Grow grass and trees from painted layers, and save your setup.

> **Quick start**
> 1. Paint the layers first (Terrain tab).
> 2. Vegetation tab: **Add .cgf...** for each plant.
> 3. Tick which **Terrain layers** it grows on.
> 4. Set **Spacing**: lower is denser. Grass 0.5 to 2, forest 8 to 15.
> 5. Generate, then **Save config...**.


> **Tip**
> Damaged level? Close Sandbox and copy **heightmap.dat.levelgen.bak** over heightmap.dat.


> **Common Mistake**
> Nothing grows until a plant has a layer ticked and that layer is really painted. The log warns.


### It works if…

**It works if…**
- Grass and trees show on their layers in Sandbox.
- Load config... brings the whole setup back.

*Every setting and node is on the next pages: "5.6 CryLevelGen: vegetation, setups and safety: in detail".*

## 5.6 CryLevelGen: vegetation, setups and safety: in detail
The Vegetation tab writes **engine vegetation**, not objects. The engine grows plants from the terrain layers you name here when the level loads, so a whole map of grass costs nothing per plant. Paint the layers first (Terrain tab), then choose which layers each plant grows on.

| Column | Meaning |
| --- | --- |
| CGF path | The plant or tree model. Use Add .cgf... |
| Terrain layers | Click the cell and tick which painted layers it grows on. Nothing grows until at least one layer is ticked and actually painted; the log says so if not. |
| Spacing | Metres between plants, so **lower is denser**. Grass 0.5 to 2, scrub 2 to 5, forest 8 to 15, single large trees 20 to 40. |
| Size, Size var | Base scale (1 is the model's own size) and random variation. 0.3 gives a natural spread. |
| Elev from / to | Height range in metres. Keep the bottom above the water level. |
| Slope from / to | Degrees. Raise the first to keep a plant off flat ground; lower the second to keep it off cliffs. |
| Tilt | Lean towards the slope. 0 stands upright, right for trees; raise it for grass that follows the ground. |
| Bending | Wind sway. 0 is rigid. |
| Rand rot | Random spin about the vertical. |
| Shadow | Casts shadows. Expensive across a dense field; consider off for grass. |
| Merged | Merged into the terrain for cheaper drawing, but plants stop being individual objects. |

The tool warns when a plant's layer covers less than half a percent of the map, because vegetation on a barely painted layer is invisible however dense it is. Plants the tool writes are tagged so it can find them again; vegetation you set up in Sandbox is left alone.

### Saving a setup
**Save config...** writes everything to a readable **.clgen.json** file: terrain, layer rules, roads, models, fence runs with their points and openings, and vegetation. **Load config...** brings it back. Layer rules are matched to the current level by layer id; rules for missing layers are dropped with a note in the log. Roads and fences are stored in world coordinates, so on a different level they land at the same coordinates.

### Safety
• **Read, edit, rewrite.** Every Generate re-reads the level from disk rather than trusting anything remembered,
and says so if Sandbox has saved it since you picked it. If the level size changed, the run stops. • **Checked before it is swapped in.** The rebuilt file is read back and checked; if anything does not add up, it is deleted and the level is left untouched. • **Atomic, with a backup.** The new file replaces the old in one step, and the old one is kept as **.levelgen.bak**. • **Parts it does not understand** are copied through untouched.

| File in the level | What CryLevelGen writes there |
| --- | --- |
| leveldata/heightmap.dat | Terrain heights, painted layers, and the links between layers and vegetation. |
| leveldata/vegetationmap.dat | The Vegetation tab's plants. |
| layers/*.lyr | Models, road edge models and fence segments, added as text so hand-placed objects stay as they were. |

If a level does get damaged: close Sandbox and, in the level's leveldata folder, copy heightmap.dat.levelgen.bak over heightmap.dat (and vegetationmap.dat the same way if needed). Sandbox's own .bak and .bak2 files are older snapshots and work as a second fallback.

### Not done yet
• Hand-placed vegetation instances are not written; the Vegetation tab uses layer-grown vegetation only. • filelist.xml checksums are not updated. • Placement tries random spots, so very high counts with large radii fall short. The log says by how many.

