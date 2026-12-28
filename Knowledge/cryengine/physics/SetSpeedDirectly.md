# Set the speed instead of pushing
tags: set velocity, pe_action_set_velocity, speed, launch, throw, dash, stop, impulse or velocity
about: Give a body an exact speed in one step, without knowing its mass.
status: names checked against the CRYENGINE 5.7 headers (physinterface.h); written for this note, not run in a game
---
```cpp
pe_action_set_velocity velocity;
velocity.v = direction * metresPerSecond;
velocity.w = Vec3(ZERO);                        // stop the spin too
pPhysics->Action(&velocity);
```

| Want | Use |
|---|---|
| exact speed, any mass (throw, launch) | pe_action_set_velocity |
| heavy things react less (explosion, kick) | pe_action_impulse, see cryengine/physics/PushThings |
| a character controller | its own SetVelocity / AddVelocity |

- Leave out `w` and the body keeps its spin.
- Setting the speed every frame overrides gravity and collisions. For a constant push, add to the current speed.
- To jump a height h: `sqrtf(2.0f * 9.81f * h)` upwards.
