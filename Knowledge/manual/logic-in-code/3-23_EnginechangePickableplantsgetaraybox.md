# 3.23 Engine change: Pickable plants get a ray box
tags: engine, change, pickable, plants, get, ray, box, logic-in-code, svfire, manual, cryengine
about: One change in the engine so a ray can hit small Pickable plants. Needs the source-built engine.
status: reference (svfire manual v48)
---

# 3.23 Engine change: Pickable plants get a ray box
One change in the engine so a ray can hit small Pickable plants. Needs the source-built engine.

> **Quick start**
> 1. Replace **Code\CryEngine\Cry3DEngine\Vegetation.cpp** with the svfire version.
> 2. Close Sandbox and build the engine solution (chapter 3.13).
> 3. In the Vegetation Editor, tick **Pickable** on the plants the player can use.
> 4. Reload the level, so its vegetation gets its physics again.
> 5. In game mode, type **p_draw_helpers 1** in the console: each Pickable plant shows a box.


> **Tip**
> Plants that already have a solid physics proxy, such as tree trunks, keep it and get no box. Their proxy stops rays already.


> **Common Mistake**
> Expecting it on a stock engine. There a plant without physics stays invisible to every ray, so Screen Raycast never reports it. The Code project still builds and runs.


### It works if…

**It works if…**
- p_draw_helpers 1 shows a box on each Pickable plant.
- The player walks through the box, and Screen Raycast stops on it.

*Every setting and node is on the next pages: "3.23 Engine change: Pickable plants get a ray box: in detail".*

## 3.23 Engine change: Pickable plants get a ray box: in

## detail
A ray only finds what has physics. CVegetation::Physicalize gave up on a plant whose model has no physics proxy, which is most small plants, and the soft foliage proxies it does make for bushes are left out of rays on purpose. So a mushroom could be painted, seen and walked through, but never aimed at.

| File | What changed |
| --- | --- |
| Vegetation.cpp (engine) | A Pickable group without a solid proxy gets a box: the model's bounds, at least 10 cm from the middle to each side, with only **geom_colltype_ray**. Rays hit it; the player, physics objects and AI do not. It takes the model's surface type. |
| Cry3DEngine headers | Unchanged. Only Cry3DEngine rebuilds. |
| Code project | Nothing needed for the box. Screen Raycast reads it like any static hit (chapter 3.22). |


```cpp
// Vegetation.cpp, CVegetation::Physicalize
const bool bPickableRayProxy = vegetGroup.bPickable
                               && !pBody->m_arrPhysGeomInfo[PHYS_GEOM_TYPE_DEFAULT]
                               && !(pBody->GetFlags() & STATIC_OBJECT_COMPOUND);
// ... the early return for "no physical geometry" now skips these plants ...
```

```cpp
if (bPickableRayProxy)
{
    primitives::box rayBox;                  // model bounds, 10 cm half-size at least
    // ... size, centre and surface type from the model ...
    pe_geomparams rayParams;
    rayParams.flags = geom_colltype_ray;     // rays only
    rayParams.flagsCollider = 0;
    rayParams.scale = fScale;
    m_pPhysEnt->AddGeometry(pRayGeom, &rayParams, 4096, 1);
}
```

### Where Pickable comes from

| Step | Where |
| --- | --- |
| The tick | Vegetation Editor, per object: IStatInstGroup::bPickable. |
| Saved | With the level's compiled terrain (terrain_compile.cpp, SIGC_PICKABLE), so the game sees it too, not only the editor. |
| At run time | Copied onto every plant of the group as the ERF_PICKABLE render flag, which svfire reads on a ray hit. |
| Physics | Plants painted from layers get theirs as soon as they are made. Hand-painted ones get it when something comes near (e_OnDemandPhysics). |


### What else stops on it
• Every ray that asks for ray collision: Screen Raycast, weapon aim, Basic Weapon shots and In Range's
Line Of Sight. • Not the player or other bodies: the box has no other collision type. If plants in the way of shots become a problem, the box can get a collision type of its own that only the use ray asks for.

