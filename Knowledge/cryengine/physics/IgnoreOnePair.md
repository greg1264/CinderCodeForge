# Two things that must not collide with each other
tags: ignore collision, no collision between, pair, constraint_ignore_buddy, weapon pushes player, carry, collide with owner
about: Switch off the contact between one pair and leave all other collisions alone.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
pe_action_add_constraint ignore;
ignore.pt[0] = Vec3(ZERO);
ignore.flags = constraint_ignore_buddy | constraint_inactive;    // holds nothing, only suppresses contacts
ignore.pBuddy = pOwnerPhysics;
m_idOnWeapon = pWeaponPhysics->Action(&ignore);
ignore.pBuddy = pWeaponPhysics;                                   // and the other way round
m_idOnOwner = pOwnerPhysics->Action(&ignore);

// undo
pe_action_update_constraint remove;
remove.bRemove = 1;
remove.idConstraint = m_idOnWeapon;
pWeaponPhysics->Action(&remove);
```

What goes wrong:
- The ids belong to the physics body. When either body is built again (ENTITY_EVENT_PHYSICAL_TYPE_CHANGED), the rule is gone: remove and add it again.
- Without `constraint_inactive` the two bodies are tied together.
- `remove` without an idConstraint takes away **all** constraints of the body.
- Turning the whole physics off is simpler if the thing needs no collision at all: EnablePhysics(false).
