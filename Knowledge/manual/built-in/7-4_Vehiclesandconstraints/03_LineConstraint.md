# 7.4 Vehicles and constraints: Line Constraint
tags: vehicles, and, constraints, built-in, svfire, manual, cryengine
about: Constrains the physical object to a line.
status: reference (svfire manual v48)
---
### Line Constraint
Constrains the physical object to a line.
**C++:** Cry::DefaultComponents::CLineConstraintComponent, in <DefaultComponents/Constraints/LineConstraint.h>.

| Property | What it sets |
| --- | --- |
| Active | Whether or not the constraint should be added on component reset. |
| Lock Rotation | — |
| Axis | Axis around which the physical entity is constrained. |
| Minimum Limit | — |
| Maximum Limit | — |
| Damping | — |
| Attachment Parameters | Inside: No Attachment Collisions, Auto Attachment DIstance, Target Link Name, Helper Link Name. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ConstrainToEntity** ['m', 'In: Target Entity, Ignore Collisions With,'] ['m', 'Allow Rotation'] | Adds a constraint, tying this component's physical entity to the specified entity. |
|  |  |
| **ConstrainToPoint** ['m', 'In: Allow Rotation'] | Adds a constraint, tying this component's physical entity to the point. |
|  |  |
| **Remove** ['m', 'No pins'] | Removes the constraint. |
|  |  |
