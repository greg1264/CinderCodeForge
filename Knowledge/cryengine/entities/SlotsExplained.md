# Slots: the meshes, lights and effects of an entity
tags: slot, loadgeometry, loadcharacter, freeslot, setslotlocaltm, mesh, geometry, getslotcount, component slot, slot flags
about: What a slot is, how a component gets its own one, and how to move or hide it.
status: names checked against the CRYENGINE 5.7 headers (IEntity.h); written for this note, not run in a game
---
An entity has numbered slots. Each holds one thing: a mesh, a character, a light, a particle emitter.

```cpp
const int slot = GetOrMakeEntitySlotId();                       // this component's own slot
m_pEntity->LoadGeometry(slot, "objects/props/crate.cgf");
m_pEntity->SetSlotLocalTM(slot, Matrix34::Create(Vec3(1.0f), Quat(IDENTITY), Vec3(0.0f, 0.0f, 0.5f)));
m_pEntity->SetSlotFlags(slot, m_pEntity->GetSlotFlags(slot) | ENTITY_SLOT_RENDER);
m_pEntity->SetSlotFlags(slot, m_pEntity->GetSlotFlags(slot) & ~ENTITY_SLOT_RENDER);   // hide only this one
FreeEntitySlot();                                                // when the component is done with it
```

What goes wrong:
- A fixed number (LoadGeometry(0, ...)) overwrites what another component put there. Ask for your own slot.
- Looking for "the" character in slot 0: it can be in any. Go through all up to GetSlotCount().
- LoadGeometry returns the slot, or -1 when loading failed. Check it, and check the path (no leading slash, forward slashes).
- The mesh is there but has no collision: loading is not physicalizing. See cryengine/physics/PhysicalizeAMesh.
