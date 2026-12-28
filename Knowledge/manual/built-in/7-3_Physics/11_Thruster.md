# 7.3 Physics: Thruster
tags: physics, built-in, svfire, manual, cryengine
about: Allows for applying thrust on a specific point, requires a Simple Physics or Character Controller component.
status: reference (svfire manual v48)
---
### Thruster
Allows for applying thrust on a specific point, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CThrusterComponent, in <DefaultComponents/Physics/ThrusterComponent.h>.

| Property | What it sets |
| --- | --- |
| Constant | Whether to continuously apply the thrust each frame. |
| Constant Thrust | The impulse to apply every frame if constant thrust is enabled. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ApplySingleThrust** ['m', 'In: Impulse'] | Applies one impulse through the thruster. |
|  |  |
| **EnableConstantThrust** ['m', 'In: Enable'] | Enables automatically thrusting every frame. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **IsConstantThrustEnabled** ['m', 'Out: Enabled'] | Checks whether automatic thrust is on. |
|  |  |
