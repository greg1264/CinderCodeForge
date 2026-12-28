# 7.3 Physics: Box Collider, Capsule Collider
tags: physics, built-in, svfire, manual, cryengine
about: Adds a box primitive to the physical entity, requires a Simple Physics or Character Controller component.
status: reference (svfire manual v48)
---
### Box Collider
Adds a box primitive to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CBoxPrimitiveComponent, in <DefaultComponents/Physics/BoxPrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Size | Size of the box. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| React to Collisions | Whether the part will react to collisions, or only report them. |


### Capsule Collider
Adds a capsule collider to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CCapsulePrimitiveComponent, in <DefaultComponents/Physics/CapsulePrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Radius | Radius of the capsule. |
| Height | Height of the capsule. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| React to Collisions | Whether the part will react to collisions, or only report them. |
