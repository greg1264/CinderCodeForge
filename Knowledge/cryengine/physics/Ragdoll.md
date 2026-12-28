# Turn a character into a ragdoll
tags: ragdoll, death, fall down, pe_articulated, limp, body, stiffness, corpse, dies, collapse
about: Switch from animation to physics when a character dies.
status: names checked against the CRYENGINE 5.7 headers (IEntity.h); written for this note, not run in a game
---
```cpp
SEntityPhysicalizeParams params;
params.type = PE_ARTICULATED;
params.nSlot = characterSlot;
params.mass = 80.0f;
params.fStiffnessScale = 70.0f;           // strength of the joint springs, 0 = none
params.bCopyJointVelocities = true;       // carries the movement of the animation over
m_pEntity->Physicalize(params);

pe_action_impulse push;
push.impulse = shotDirection * 200.0f;
push.point = hitPosition;
m_pEntity->GetPhysics()->Action(&push);
```

- The skeleton (.chr) needs physics proxies on its bones. Without them nothing happens or the body vanishes into the ground.
- Stop the character controller and the AI first. They set position and speed every frame and fight the ragdoll.
- The entity's position stays where the character died; the body lies elsewhere. Read a bone when you need the place.
- Going back means physicalizing as a living body again and loading the character afresh is the safest way.
- The stock Ragdoll component does this for a mesh component without code.
