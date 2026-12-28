# Find the ground under a point
tags: ground, floor, terrain, height, snap, place, spawn point, slope, roof, down, getterrainelevation
about: A ray straight down from above the spot, so things stand on the ground and not in it.
status: from the user's own working code (Components/AISpawnZone.cpp, Components/Climb.cpp, Components/MudZone.cpp)
---
```cpp
ray_hit hit;
const Vec3 from = point + Vec3(0.0f, 0.0f, 5.0f);       // start above it
if (gEnv->pPhysicalWorld->RayWorldIntersection(from, Vec3(0.0f, 0.0f, -20.0f),
	ent_terrain | ent_static, rwi_stop_at_pierceable, &hit, 1) > 0)
{
	point.z = hit.pt.z + 0.05f;                          // a little above, never in it
}
```

- gEnv->p3DEngine->GetTerrainElevation(x, y) only knows the terrain: not bridges, roofs or floors.
- Start the ray above the spot, not in it: a ray that starts inside a solid misses its top. For a car on a slope start at the middle of its bounds, not at its lowest point.
- In a building with a roof, start less than one storey up, or you land on the roof.
- No hit is possible (a hole, the sea): keep the old height and don't move it to 0.
- A character put inside the ground falls through it: add 0.05 to 0.1.
