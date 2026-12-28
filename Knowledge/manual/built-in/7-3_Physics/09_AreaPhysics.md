# 7.3 Physics: Area (physics)
tags: physics, built-in, svfire, manual, cryengine
about: A physical area: custom gravity and buoyancy inside a box, sphere, cylinder, capsule, mesh or spline shape.
status: reference (svfire manual v48)
---
### Area (physics)
A physical area: custom gravity and buoyancy inside a box, sphere, cylinder, capsule, mesh or spline shape.
(one per entity) Cannot share an entity with Character Controller, Vehicle Physics or Rigidbody.
**C++:** Cry::DefaultComponents::CAreaComponent, in <DefaultComponents/Physics/AreaComponent.h>.

| Property | What it sets |
| --- | --- |
| Type | Whether to apply custom gravity in this area. Choices: Box, Sphere, Cylinder, Capsule, Geometry, Spline(from AreaShape). |
| Shape Properties | Dimensions of the area. |
| Custom Gravity | Whether to apply custom gravity in this area. |
| Gravity | The gravity value to use. |
| Buoyancy Parameters | Fluid behavior of the area. Inside: Damping, Density, Resistance. |
| Uniform | Flow and/or gravity is uniform rather than based on the position relative to the shape. |
| Falloff Start | For non-uniform shapes, start of falloff (1 = shape boundary). |
