# 5.20 Engine change: auto physics proxies
tags: engine, change, auto, physics, proxies, tools, svfire, manual, cryengine
about: Import Mesh: Add Auto Proxies now covers the whole model, even big multi-part ones, and can make simple boxes and cylinders instead of lumpy
status: reference (svfire manual v48)
---

# 5.20 Engine change: auto physics proxies
Import Mesh: Add Auto Proxies now covers the whole model, even big multi-part ones, and can make simple boxes and cylinders instead of lumpy meshes.

> **Quick start**
> 1. Import Mesh window, open the FBX (or glTF / GLB).
> 2. Right-click the top node: **Generate Auto Proxies for Every Mesh**.
> 3. Optional before that: tick **Simple Shapes (Box / Cylinder per Part)**.
> 4. Set **Other parts** to Solid to see every proxy at once.
> 5. Save the mesh, place it, walk on it and bump into it.


> **Tip**
> Simple shapes are cheap and stable: posts become cylinders, planks and walls boxes. Odd pieces keep a small mesh proxy.


> **Common Mistake**
> Only part of a big model got a proxy: that is the stock limit (32766 triangles, 64 pieces per proxy). Use Generate Auto Proxies for Every Mesh, not one Add Auto Proxies on the whole model.


### It works if…

**It works if…**
- Every part shows a proxy with Other parts on Solid.
- The Console says how many proxy sets and geometries it made.
- In the level you stand on decks and stairs and can't walk through walls.

*Every menu item and setting is on the next page: "5.20 Engine change: auto physics proxies: in detail".*

## 5.20 Engine change: auto physics proxies: in detail
Stock Add Auto Proxies glued every mesh under the node into one physics mesh. The physics code only handles 32766 triangles and 64 pieces in one go, so a 95,000-triangle house got proxies on about a third of it. Now a model that is too big is split: one proxy set per mesh, big meshes cut between pieces.

### Node menu (right-click)

| Item | What it does |
| --- | --- |
| **Add Auto Proxies** | One set like stock when it fits; split into parts when it doesn't. |
| **Generate Auto Proxies for Every Mesh** | One click: a set per mesh, all generated, simple shapes where a mesh proxy comes out empty. |
| **Generate Remaining Auto Proxies** | Only the sets not generated yet. |
| **Simple Shapes (Box / Cylinder per Part)** | Tick: new sets make boxes and cylinders. |
| **Remove All Auto Proxies** | Clears them (Remove, or Remove and Re-generate). |


### Physics Proxies panel

| Setting | What it does |
| --- | --- |
| **Simple shapes (box / cylinder per part)** | This set uses simple shapes. |
| **Simple shapes: join boxes closer than** **(m)** | Lined-up boxes join (0.05). |
| **Simple shapes: box fill needed** | How much of the box the piece must fill (0.9). |
| **Show: Other parts** | Solid / Transparent / Hidden: the proxies of the other sets. |

Engine files: Sandbox/Plugins/MeshImporter (ProxyGenerator, PhysicsProxies, ProxyData, ProxySceneHelper, PhysProxiesControlsWidget, MainDialog, new header ProxyShapes.h). Edited files and one new header only: no CMake, build MeshImporter.

### Before and after

