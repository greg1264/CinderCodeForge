# Heavier, slower to fall, less slippery
tags: mass, damping, gravity, density, simulation params, pe_simulation_params, float, heavy, light, drag
about: Change mass, damping or gravity of one body while the game runs.
status: names checked against the CRYENGINE 5.7 headers (physinterface.h); written for this note, not run in a game
---
```cpp
IPhysicalEntity* pPhysics = m_pEntity->GetPhysics();
if (pPhysics == nullptr) return;

pe_simulation_params simulation;            // every field starts as "not set"
simulation.mass = 40.0f;                    // or density, never both
simulation.damping = 0.3f;                  // slows moving and turning
simulation.gravity = Vec3(0.0f, 0.0f, -4.0f);
pPhysics->SetParams(&simulation);

pe_action_awake wake;
pPhysics->Action(&wake);                    // a sleeping body doesn't notice the change
```

- Only the fields you set are used. Reading with GetParams fills them all.
- Gravity areas in the level win over the gravity here, unless the body has the flag pef_ignore_areas.
- Mass 0 makes a rigid body immovable; that is what "Immovable" does in the default collider components. A common reason why "it doesn't fall".
- Changing the mass on a compound body changes the sum. Single parts are set with pe_params_part.
