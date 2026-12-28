# Walk along the navmesh
tags: navigation, navmesh, pathfinding, walk, navigateto, requested velocity, character controller, move ai, path
about: The navigation component only plans: you move the character with the velocity it asks for.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
// once, when the goal changes
pNavigation->NavigateTo(destination);          // IEntityNavigationComponent
m_moving = true;

// every frame while m_moving
Vec3 desired = pNavigation->GetRequestedVelocity();
desired.z = pController->GetVelocity().z;      // CCharacterControllerComponent
pController->SetVelocity(desired);

// arrived
pNavigation->StopMovement();
m_moving = false;
Vec3 stop = pController->GetVelocity();
stop.x = stop.y = 0.0f;
pController->SetVelocity(stop);
```

What goes wrong:
- The AI slides in place or stands still: nothing applies the requested velocity. Navigation alone never moves an entity.
- It floats or falls slowly: SetVelocity replaces the whole vector and path velocities are flat. Keep the controller's own z.
- Animations with their own motion look dead: SetVelocity runs every frame, also with zero. Only drive while a move is under way.
- No path at all: no navigation area in the level, or the agent type in it isn't the one on the component.
