# 7.3 Physics: Cylinder Collider, Sphere Collider
tags: physics, built-in, svfire, manual, cryengine
about: Adds a cylinder collider to the physical entity, requires a Simple Physics or Character Controller component.
status: reference (svfire manual v48)
---
### Cylinder Collider
Adds a cylinder collider to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CCylinderPrimitiveComponent, in <DefaultComponents/Physics/CylinderPrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Radius | Radius of the cylinder. |
| Height | Height of the cylinder. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| React to Collisions | Whether the part will react to collisions, or only report them. |


### Sphere Collider
Adds a sphere primitive to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CSpherePrimitiveComponent, in <DefaultComponents/Physics/SpherePrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Radius | Radius of the sphere. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |


| Property | What it sets |
| --- | --- |
| React to Collisions | Whether the part will react to collisions, or only report them. |
