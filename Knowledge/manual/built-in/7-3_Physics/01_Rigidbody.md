# 7.3 Physics: Rigidbody
tags: physics, built-in, svfire, manual, cryengine
about: Creates a physical representation of the entity: static, or rigid and simulated.
status: reference (svfire manual v48)
---
## 7.3 Physics: in detail

### Rigidbody
Creates a physical representation of the entity: static, or rigid and simulated. (one per entity) Cannot share an entity with Character Controller, Vehicle Physics or Area. Works with Mesh on the same entity.
**C++:** Cry::DefaultComponents::CRigidBodyComponent, in <DefaultComponents/Physics/RigidBodyComponent.h>.

| Property | What it sets |
| --- | --- |
| Network Synced | Syncs the physical entity over the network, and keeps it in sync with the server. |
| Enabled by Default | Whether the component is enabled by default. |
| Resting | If resting is enabled the object will only start to be simulated if it was hit by something else. |
| Type | Type of physicalized object to create. Choices: Static, Rigid. |
| Send Collision Signal | Whether or not this component should listen for collisions and report them. |
| Buoyancy Parameters | Fluid behavior related to this entity. Inside: Damping, Density, Resistance. |
| Simulation Parameters | Parameters related to the simulation of this entity. Inside: Maximum Time Step, Sleep Speed, Damping. |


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


| Signal and pins | When it is sent |
| --- | --- |
| **On Collision** ['m', 'Pins: OtherEntityId, SurfaceType'] | Sent when the entity collided with another object. |
