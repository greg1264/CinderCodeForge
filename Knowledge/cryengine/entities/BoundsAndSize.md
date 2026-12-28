# How big is an entity, and where is its middle?
tags: bounds, bounding box, size, height, aabb, getworldbounds, getlocalbounds, top, half height
about: Read the box around an entity, with a fallback for entities that have none.
status: from the user's own working code (Components/ProximityTrigger.cpp, Components/InRange.cpp)
---
```cpp
AABB bounds;
pEntity->GetWorldBounds(bounds);
if (bounds.IsReset() || bounds.GetSize().IsZero())
	bounds = AABB(pEntity->GetWorldPos(), 0.5f);          // no mesh: a small box round its position

const Vec3 middle = bounds.GetCenter();
const float height = bounds.GetSize().z;
const Vec3 top(middle.x, middle.y, bounds.max.z);
```

- The world box is straight with the world, not turned with the entity. A long plank at 45 degrees has a big box.
- The local box (GetLocalBounds) doesn't change when the entity turns. Use it for sizes, and multiply by GetScale().
- Lights and particles can blow the box up. For "is it inside" with characters, use the middle instead of the whole box.
- In Initialize the mesh may not be loaded yet. Read the size when you need it, not once at the start.
