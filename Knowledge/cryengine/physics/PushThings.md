# Push with an impulse: force times time
tags: impulse, force, push, pe_action_impulse, mass, acceleration, thrust, torque, knockback, explosion, jump pad, launch
about: Impulses scaled by mass and frame time, so a setting feels the same on every object.
status: from the user's own working code (Components/BoatDriver.cpp, Components/MudZone.cpp)
---
```cpp
pe_status_dynamics dynamics;
if (!pPhysics->GetStatus(&dynamics)) return;            // v = speed, w = turning, mass, centerOfMass
const float mass = std::max(1.0f, dynamics.mass);

pe_action_impulse push;
push.impulse    = force * frameTime;                    // every frame: force (N) x seconds
push.angImpulse = torque * frameTime;
pPhysics->Action(&push);
```

- A setting in m/s2 times mass is the force: `direction * acceleration * mass`. Without the mass a crate flies and a car doesn't move.
- One kick (explosion, jump pad): impulse = change of speed x mass, **no** frame time.
- push.point is a **world** position. Leave it out to push the middle. Vec3(ZERO) means the middle of the map: the thing spins wildly.
- Drag that never reverses: use the share `1 - expf(-drag * frameTime)` of the speed.
- Don't push a thing that stands still by next to nothing: it never goes to sleep and costs time for ever.
- Characters (PE_LIVING) are moved with pe_action_move or the Character Controller's AddVelocity.
