# 7.4 Vehicles and constraints: Vehicle Physics
tags: vehicles, and, constraints, built-in, svfire, manual, cryengine
about: Physicalizes the entity as a wheeled vehicle.
status: reference (svfire manual v48)
---
## 7.4 Vehicles and constraints: in detail

### Vehicle Physics
Physicalizes the entity as a wheeled vehicle. Its wheels are Wheel Collider components on the same entity.
(one per entity) Cannot share an entity with Character Controller, Rigidbody or Area.
**C++:** Cry::DefaultComponents::CVehiclePhysicsComponent, in <DefaultComponents/Physics/Vehicles/VehicleComponent.h>.

| Property | What it sets |
| --- | --- |
| Engine Parameters | Inside: Power, Maximum RPM, Minimum RPM, Idle RPM, Start RPM. |
| Gear Parameters | Inside: Gears, Shift Up RPM, Shift Down RPM, Direction Switch RPM. |
| Send Collision Signal | Whether or not this component should listen for collisions and report them. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **UseHandbrake** ['m', 'In: Use'] | Activates the handbrake. |
|  |  |
| **IsUsingHandbrake** ['m', 'Out: Using'] | Checks whether the handbrake is active. |
|  |  |
| **SetThrottleRatio** ['m', 'In: Ratio'] | Sets the pedal ratio, 0 - 1 (0 being no pedal, 1 fully held down). |
|  |  |
| **GetThrottleRatio** ['m', 'Out: Ratio'] | Gets the current pedal ratio. |
|  |  |
| **SetBrakeRatio** ['m', 'In: Ratio'] | Sets the brake ratio, 0 - 1 (0 being no brake, 1 fully held down). |
|  |  |
| **GetBrakeRatio** ['m', 'Out: Ratio'] | Gets the current brake ratio. |
|  |  |
| **SetCurrentGear** ['m', 'In: Gear'] | Switches to the specified gear (-1 reverse, 0 neutral, 1 and above is forward). |
|  |  |
| **GetCurrentGear** ['m', 'Out: Gear'] | Gets the currently active gear (-1 reverse, 0 neutral, 1 and above is forward). |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GearUp** ['m', 'No pins'] | Switches to the next gear. |
|  |  |
| **GearDown** ['m', 'No pins'] | Switches to the previous gear. |
|  |  |
| **SetSteeringAngle** ['m', 'In: SteerAngle'] | Sets the current steering angle. |
|  |  |
| **GetSteeringAngle** ['m', 'Out: SteerAngle'] | Gets the current steering angle. |
|  |  |
| **GetEngineRPM** ['m', 'Out: RotationSpeed'] | Gets the engine's current rotation speed. |
|  |  |
| **GetTorque** ['m', 'Out: Torque'] | Gets the driving torque. |
|  |  |
| **HasWheelContact** ['m', 'Out: Contact'] | Checks whether one or more wheels is in contact with the ground. |
|  |  |
| **SetVelocity** ['m', 'In: velocity'] | Set Entity Velocity. |
|  |  |
| **GetVelocity** ['m', 'Out: velocity'] | Get Entity Velocity. |
|  |  |
| **SetAngularVelocity** ['m', 'In: angular velocity'] | Set Entity Angular Velocity. |
|  |  |
| **GetAngularVelocity** ['m', 'Out: angular velocity'] | Get Entity Angular Velocity. |
|  |  |
| **ApplyImpulse** ['m', 'In: Force'] | Applies an impulse to the physics object. |
|  |  |
| **ApplyAngularImpulse** ['m', 'In: Force'] | Applies an angular impulse to the physics object. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **On Collision** ['m', 'Pins: OtherEntityId, SurfaceType'] | Sent when the entity collided with another object. |
