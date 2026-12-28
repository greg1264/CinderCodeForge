# 7.3 Physics: Sample Rigidbody Actor
tags: physics, built-in, svfire, manual, cryengine
about: Very basic sample support for the new actor (walking rigid) entity in physics.
status: reference (svfire manual v48)
---
### Sample Rigidbody Actor
Very basic sample support for the new actor (walking rigid) entity in physics.
**C++:** Cry::DefaultComponents::CSampleActorComponent, in <DefaultComponents/Physics/SampleRigidbodyActorComponent.h>.

| Property | What it sets |
| --- | --- |
| Friction | Ground friction when standing still. |
| MinGroundMass | Only check ground colliders with this or higher masses. |
| LegStiffness | Leg stiffness. |
| SkelStiffness | Defines stiffness of the attached alive skeleton of animated mesh components. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetMoveVel** ['m', 'In: Velocity'] | Sets the desired movement velocity. |
|  |  |
| **GetMoveVel** ['m', 'Out: velocity'] | Get the desired movement velocity. |
|  |  |
| **Jump** ['m', 'In: Height'] | Requests jump to the specified height. |
|  |  |
