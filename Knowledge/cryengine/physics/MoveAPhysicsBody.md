# Teleport a physics object and stop it
tags: teleport, reset position, respawn, upright, pe_params_pos, pe_action_set_velocity, stop, velocity zero
about: Put a rigid body or a vehicle somewhere else without it being pulled back or keeping its speed.
status: from the user's own working code (Components/BoatDriver.cpp)
---
```cpp
// Physics first, then the entity, so neither pulls the other back.
pe_params_pos placement;
placement.pos = newPosition;
placement.q = newRotation;
pPhysics->SetParams(&placement);
m_pEntity->SetPosRotScale(newPosition, newRotation, m_pEntity->GetScale());

pe_action_set_velocity stop;
stop.v = ZERO;
stop.w = ZERO;
pPhysics->Action(&stop);
```

- Without the stop it goes on with its old speed from the new place.
- For "same heading but upright": take GetColumn1(), set z to 0, normalize, Quat::CreateRotationVDir(flatForward). Pointing straight up there is no heading: keep the last one.
- The positions here are world positions: the entity has no parent.
