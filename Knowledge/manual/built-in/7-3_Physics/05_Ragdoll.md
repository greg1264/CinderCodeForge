# 7.3 Physics: Ragdoll
tags: physics, built-in, svfire, manual, cryengine
about: Physicalizes a single animated mesh or advanced animation component as a ragdoll.
status: reference (svfire manual v48)
---
### Ragdoll
Physicalizes a single animated mesh or advanced animation component as a ragdoll. (one per entity) Cannot share an entity with Rigidbody, Character Controller, Vehicle Physics or Area. Works with Animated Mesh or Advanced Animations on the same entity.
**C++:** Cry::DefaultComponents::CRagdollComponent, in <DefaultComponents/Physics/RagdollComponent.h>.

| Property | What it sets |
| --- | --- |
| Network Synced | Syncs the physical entity over the network, and keeps it in sync with the server. |
| Resting | If resting is enabled the object will only start to be simulated if it was hit by something else. |
| Buoyancy Parameters | Fluid behavior related to this entity. |
| Simulation Parameters | Parameters related to the simulation of this entity. |
| Stiffness | If >0, allows ragdoll to play animations by applying torques at joints. |
| Extra Stiff Mode | Much more stable with high stiffness values, but uses the same stiffness for playing animation and enforcing locked axes/limits. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: enable'] | Enables the physical collider. |
|  |  |
| **IsEnabled** ['m', 'Out: enabled'] | Checks if the physical collider is enabled. |
|  |  |
| **SetVelocity** ['m', 'In: velocity, part id'] | Set Entity Velocity. |
|  |  |
| **GetVelocity** ['m', 'In: part id'] ['m', 'Out: velocity'] | Get Entity Velocity. |
|  |  |
| **SetAngularVelocity** ['m', 'In: angular velocity, part id'] | Set Entity Angular Velocity. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetAngularVelocity** ['m', 'In: part id'] ['m', 'Out: angular velocity'] | Get Entity Angular Velocity. |
|  |  |
| **ApplyImpulse** ['m', 'In: Force, Point, Part Id'] | Applies an impulse to the physics object. |
|  |  |
| **ApplyAngularImpulse** ['m', 'In: Force, Part Id'] | Applies an angular impulse to the physics object. |
|  |  |
