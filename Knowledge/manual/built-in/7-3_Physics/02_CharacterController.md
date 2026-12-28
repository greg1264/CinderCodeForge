# 7.3 Physics: Character Controller
tags: physics, built-in, svfire, manual, cryengine
about: Functionality for a standard FPS / TPS style walking character.
status: reference (svfire manual v48)
---
### Character Controller
Functionality for a standard FPS / TPS style walking character. (one per entity) Cannot share an entity with Rigidbody, Vehicle Physics or Area.
**C++:** Cry::DefaultComponents::CCharacterControllerComponent, in <DefaultComponents/Physics/CharacterControllerComponent.h>.

| Property | What it sets |
| --- | --- |
| Network Synced | Syncs the physical entity over the network, and keeps it in sync with the server. |
| Physics | Physical properties for the character. Inside: Mass, Collider Radius, Collider Height, Use Capsule, Ground Contact Epsilon, Send Collision Signal. |
| Movement | Movement properties for the character. Inside: Air Control Ratio, Air Resistance, Inertia Coefficient, Inertia Acceleration Coefficient, Maximum Climb Angle, Maximum Jump Angle, Minimum Angle For Slide, Minimum Angle For Fall, Maximum Surface Velocity. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **IsOnGround** ['m', 'Out: OnGround'] | Checks whether or not the character is on ground. |
|  |  |
| **GetGroundNormal** ['m', 'Out: Normal'] | Gets the latest ground normal, returns last ground normal if in air. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **IsWalking** ['m', 'Out: Walking'] | Checks whether or not the player is moving on ground. |
|  |  |
| **AddVelocity** ['m', 'In: Velocity'] | Adds velocity to that of the character. |
|  |  |
| **SetVelocity** ['m', 'In: Velocity'] | Overrides the character's velocity. |
|  |  |
| **ChangeVelocity** ['m', 'In: Velocity, Mode'] | Changes the character velocity using specified mode. |
|  |  |
| **GetMovementDirection** ['m', 'Out: Direction'] | Gets the direction the character is moving in. |
|  |  |
| **GetVelocity** ['m', 'Out: Velocity'] | Gets the character's velocity. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **On Collision** ['m', 'Pins: OtherEntityId, SurfaceType'] | Sent when the entity collided with another object. |
