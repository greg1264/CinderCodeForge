# The skip list makes shots go through hills
tags: terrain, skip list, ray, hills, shoot through ground, phys_foreign_id_terrain, pass through
about: The whole terrain is a single physical body, so skipping it skips every hill.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
When a ray has to go on past something (a removed object, thin cover), putting the collider on the skip list is right for objects and wrong for terrain.

```cpp
const bool isTerrain = hit.pCollider != nullptr && hit.pCollider->GetiForeignData() == PHYS_FOREIGN_ID_TERRAIN;
if (isTerrain)
{
	travelled += hit.dist + 0.02f;                      // start again just behind the surface
	castOrigin = origin + direction * travelled;
	if (travelled >= range) return false;
}
else
{
	skipList[skipCount++] = hit.pCollider;              // mind the size of the array
}
```

- `hit.bTerrain` says the same for a single hit.
- After starting further on, hit.dist counts from the new start. Add `travelled` before you compare distances.
- Limit the number of passes (8). A ray stuck between two surfaces would loop for ever.
