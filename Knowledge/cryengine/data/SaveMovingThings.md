# Save things that move
tags: save game, save position, velocity, load, restore, physics state, checkpoint, snapshot, serialize entity
about: Save place, turn and speed, and put them back in the right order.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
// save
node->setAttr("guid", pEntity->GetGuid());
node->setAttr("pos", pEntity->GetPos());
node->setAttr("rot", pEntity->GetRotation());
pe_status_dynamics dynamics;
if (pEntity->GetPhysics() != nullptr && pEntity->GetPhysics()->GetStatus(&dynamics))
	node->setAttr("velocity", dynamics.v);

// load: properties first, then the place, the speed last
pEntity->SetPosRotScale(position, rotation, pEntity->GetScale());
if (IPhysicalEntity* pPhysics = pEntity->GetPhysics())
{
	pe_action_set_velocity motion;
	motion.v = velocity;
	motion.w = Vec3(ZERO);
	pPhysics->Action(&motion);
}
```

- The other way round, the component's start code puts it back to its placed position after you moved it.
- Forgotten speed: a crate loaded in mid-air hangs, or keeps the speed it had before loading.
- Skip static things. Everything that can't move only makes the file big.
- Things removed during play need a list of their own ("these are gone"), and spawned ones must be spawned again.
- Find entities again by GUID: cryengine/entities/NameGuidOrId.
