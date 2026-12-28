# 7.4 Vehicles and constraints: Plane Constraint
tags: vehicles, and, constraints, built-in, svfire, manual, cryengine
about: Constrains the physical object to a plane.
status: reference (svfire manual v48)
---
### Plane Constraint
Constrains the physical object to a plane.
**C++:** Cry::DefaultComponents::CPlaneConstraintComponent, in <DefaultComponents/Constraints/PlaneConstraint.h>.

| Property | What it sets |
| --- | --- |
| Active | Whether or not the constraint should be added on component reset. |
| Twist rotation min angle | — |
| Twist rotation max angle | — |
| Bend max angle | — |


| Property | What it sets |
| --- | --- |
| Axis | — |
| Free Position | Only affect constrain relative rotation; leave the position free. |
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
