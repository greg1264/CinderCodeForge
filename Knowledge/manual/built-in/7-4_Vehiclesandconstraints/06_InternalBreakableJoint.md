# 7.4 Vehicles and constraints: Internal Breakable Joint
tags: vehicles, and, constraints, built-in, svfire, manual, cryengine
about: Holds parts of the entity together until broken.
status: reference (svfire manual v48)
---
### Internal Breakable Joint
Holds parts of the entity together until broken. Works with Mesh on the same entity.
**C++:** Cry::DefaultComponents::CBreakableJointComponent, in <DefaultComponents/Constraints/BreakableJoint.h>.

| Property | What it sets |
| --- | --- |
| Max Push Force | Push force limit along the normal. |
| Max Pull Force | Pull force limit along the normal. |
| Max Shift Force | Force limit orthogonal to the normal. |
| Max Bend Torque | Normal bend torque limit. |
| Max Twist Torque | Twist torque limit around the normal. |
| DefaultDamageAccum | Use default damage accum and threshold (from CVar). |
| Damage Accumulation Fraction | Accumulated fraction of damage. |
| Damage Accumulation Threshold | Threshold of damage accumulation, normalized to 0..1. |
| Breakable | — |
| Direct Breaks Only | Break only if impulse was applied to one of the connected parts. |
| Sensor Size | Sensor sphere diameter for attachment and re-attachment. |
| Dynamic Constraint | Properties of the constraint created after joint breaking. Inside: Min Angle, Max Angle, Force Limit, Ignore Collisions, Damping. |


| Signal and pins | When it is sent |
| --- | --- |
| **On Break** ['m', 'Pins: Joint Id, Location, Normal'] | Sent when the joint breaks. |
