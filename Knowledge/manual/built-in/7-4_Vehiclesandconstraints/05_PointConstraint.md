# 7.4 Vehicles and constraints: Point Constraint
tags: vehicles, and, constraints, built-in, svfire, manual, cryengine
about: Constrains the physical object to a point.
status: reference (svfire manual v48)
---
### Point Constraint
Constrains the physical object to a point.
**C++:** Cry::DefaultComponents::CPointConstraintComponent, in <DefaultComponents/Constraints/PointConstraint.h>.

| Property | What it sets |
| --- | --- |
| Active | Whether or not the constraint should be added on component reset. |
| Axis | Axis around which the physical entity is constrained. |
| Free Position | Only affect constrain relative rotation; leave the position free. |
| Minimum X Angle | — |
| Maximum X Angle | — |
| Maximum YZ Angle | — |
| Damping | — |
| Attachment Parameters | Inside: No Attachment Collisions, Auto Attachment DIstance, Target Link Name, Helper Link Name. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ConstrainToEntity** ['m', 'In: Target Entity, Ignore Collisions With'] | Adds a constraint, tying this component's physical entity to the specified entity. |
|  |  |
| **ConstrainToPoint** ['m', 'No pins'] | Adds a constraint, tying this component's physical entity to the point. |
|  |  |
| **Remove** ['m', 'No pins'] | Removes the constraint. |
|  |  |
