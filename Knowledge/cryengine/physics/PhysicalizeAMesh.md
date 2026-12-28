# Give a loaded mesh collision
tags: physicalize, sentityphysicalizeparams, pe_static, pe_rigid, collider, mass, no collision, fall through
about: Turn a mesh in a slot into a static or a movable body from code.
status: names checked against the CRYENGINE 5.7 headers (IEntity.h); written for this note, not run in a game
---
```cpp
SEntityPhysicalizeParams params;
params.type = PE_RIGID;               // PE_STATIC = immovable, PE_NONE = take the physics away
params.nSlot = GetEntitySlotId();     // -1 = all slots
params.mass = 25.0f;                  // or density; leave the other alone
m_pEntity->Physicalize(params);
```

What goes wrong:
- Things fall through: the model has no physics proxy. Check it in the viewer, or make one: cryengine/physics/StaticColliderFromModel.
- Set mass or density. A negative value means "not set", and mass 0 makes the body immovable.
- Two components physicalize the same entity: the last one wins and wipes the other. One component per entity owns the physics.
- After loading another mesh into the slot, call Physicalize again. The old shape stays otherwise.
- PE_LIVING needs pPlayerDimensions and pPlayerDynamics. Use the Character Controller component.
