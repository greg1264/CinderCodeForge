# 7.4 Vehicles and constraints: Wheel Collider
tags: vehicles, and, constraints, built-in, svfire, manual, cryengine
about: Adds a wheel collider to the vehicle.
status: reference (svfire manual v48)
---
### Wheel Collider
Adds a wheel collider to the vehicle.
**C++:** Cry::DefaultComponents::CWheelComponent, in <DefaultComponents/Physics/Vehicles/WheelComponent.h>.

| Property | What it sets |
| --- | --- |
| File | Determines the CGF to load. |
| Material | Specifies the override material for the selected object. |
| Cast Shadows | Sets whether the wheel will cast shadows (only works if cgf is specified). |
| Radius | Radius of the cylinder. |
| Width | Width of the cylinder. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| Axle Index | — |
| Driving | Whether the wheel is driving. |
| Hand Brake | Whether the wheel is locked by hand brake. |
| Suspension Length | — |
| Initial (Compressed) Suspension Length | — |
| Suspension Pivot | Suspension attachment point on the wheel, offset from the wheel's center in the entity space. |
| Suspension Damping | Damping of the suspension spring, normalized to 0..1 range. |
| Ray Cast | Whether to cast a ray downwards to find collisions, or to check for mesh intersections. |
