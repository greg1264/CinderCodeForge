# Aim at the middle of a thing, not at its origin
tags: bounds, aabb, getworldbounds, centre, center, middle, origin, nearest point, distance to door
about: An origin is often at a corner or on the floor: use the bounds for aiming and for distance.
status: from the user's own working code (Components/InPlayerSight.cpp, Components/Door.cpp)
---
```cpp
Vec3 MiddleOf(IEntity* pEntity)
{
	AABB bounds;
	pEntity->GetWorldBounds(bounds);
	return (bounds.IsReset() || bounds.IsEmpty()) ? pEntity->GetWorldPos() : bounds.GetCenter();
}
```

Distance to the nearest point of a big thing (a door, a car), not to its origin:

```cpp
nearest.x = clamp_tpl(targetPos.x, bounds.min.x, bounds.max.x);
nearest.y = clamp_tpl(targetPos.y, bounds.min.y, bounds.max.y);
nearest.z = clamp_tpl(targetPos.z, bounds.min.z, bounds.max.z);
const float distance = targetPos.GetDistance(nearest);
```

- Always check IsReset() and IsEmpty(): an entity with no mesh has no bounds, and the centre of that is nonsense.
- A light or an effect on the entity stretches its bounds to the light's radius.
