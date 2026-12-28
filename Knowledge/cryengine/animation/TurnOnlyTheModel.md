# Turn the picture, not the entity
tags: visual rotation, slot transform, setslotlocaltm, lean, tilt, turn model, facing, controller jitter
about: Rotate the mesh in its slot, so physics, camera and navigation stay untouched.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
Writing the entity's rotation every frame moves its physics too. A character controller then jitters or slides off the navmesh.

```cpp
Matrix34 slotTM = m_pEntity->GetSlotLocalTM(slot, false);
const Vec3 offset = slotTM.GetTranslation();             // keep where the mesh sits
slotTM = Matrix34(Matrix33::CreateRotationZ(m_visualYaw));
slotTM.SetTranslation(offset);
m_pEntity->SetSlotLocalTM(slot, slotTM);
```

- Keep the yaw in a member. The entity's own rotation doesn't change, so it can't be read back.
- GetForwardDir() is still the entity's. "Where does it look?" must use your yaw too (sight cone, shots).
- The scale of the slot is lost here. Multiply it back in if the mesh is scaled in its component.
- Good for leaning into curves, a wobbling pickup, a turret head made of one mesh.
