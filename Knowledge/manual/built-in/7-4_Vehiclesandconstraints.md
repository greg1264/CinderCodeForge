# 7.4 Vehicles and constraints
tags: vehicles, and, constraints, built-in, svfire, manual, cryengine
about: The engine's own wheeled vehicle, and the joints that tie physical objects together.
status: reference (svfire manual v48)
---

# 7.4 Vehicles and constraints
The engine's own wheeled vehicle, and the joints that tie physical objects together.

> **Quick start**
> 1. Vehicle Physics on the car, plus one Wheel Collider per wheel, each with Axle Index and Driving set.
> 2. Drive it from a graph: SetThrottleRatio, SetBrakeRatio, SetSteeringAngle, UseHandbrake.
> 3. Gears: SetCurrentGear, GearUp, GearDown; -1 is reverse, 0 neutral.
> 4. Joints: a Line, Plane or Point Constraint on the physical entity, then ConstrainToEntity or ConstrainToPoint.
> 5. Remove takes a constraint off again.


> **Tip**
> svfire's own Vehicle Driver (chapter 1.12) is separate from these. Use one or the other on a car, not both.


> **Common Mistake**
> Adding Vehicle Physics to an entity with Rigidbody or Character Controller. It is a physics owner too.


### It works if…

**It works if…**
- GetEngineRPM rises with SetThrottleRatio in game mode.
- A constrained object stays on its line, plane or point.

*Every setting and node is on the next pages: "7.4 Vehicles and constraints: in detail".*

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


### Wheel Collider
Adds a wheel collider to the vehicle.
**C++:** Cry::DefaultComponents::CWheelComponent, in <DefaultComponents/Physics/Vehicles/WheelComponent.h>.

| Property | What it sets |
| --- | --- |
| File | Determines the CGF to load. |
| Material | Specifies the override material for the selected object. |
| Cast Shadows | Sets whether the wheel will cast shadows (only works if cgf is specified). |
| Radius | Radius of the cylinder. |
| Width | Width of the cylinder. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| Axle Index | — |
| Driving | Whether the wheel is driving. |
| Hand Brake | Whether the wheel is locked by hand brake. |
| Suspension Length | — |
| Initial (Compressed) Suspension Length | — |
| Suspension Pivot | Suspension attachment point on the wheel, offset from the wheel's center in the entity space. |
| Suspension Damping | Damping of the suspension spring, normalized to 0..1 range. |
| Ray Cast | Whether to cast a ray downwards to find collisions, or to check for mesh intersections. |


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


### Internal Breakable Joint
Holds parts of the entity together until broken. Works with Mesh on the same entity.
**C++:** Cry::DefaultComponents::CBreakableJointComponent, in <DefaultComponents/Constraints/BreakableJoint.h>.

| Property | What it sets |
| --- | --- |
| Max Push Force | Push force limit along the normal. |
| Max Pull Force | Pull force limit along the normal. |
| Max Shift Force | Force limit orthogonal to the normal. |
| Max Bend Torque | Normal bend torque limit. |
| Max Twist Torque | Twist torque limit around the normal. |
| DefaultDamageAccum | Use default damage accum and threshold (from CVar). |
| Damage Accumulation Fraction | Accumulated fraction of damage. |
| Damage Accumulation Threshold | Threshold of damage accumulation, normalized to 0..1. |
| Breakable | — |
| Direct Breaks Only | Break only if impulse was applied to one of the connected parts. |
| Sensor Size | Sensor sphere diameter for attachment and re-attachment. |
| Dynamic Constraint | Properties of the constraint created after joint breaking. Inside: Min Angle, Max Angle, Force Limit, Ignore Collisions, Damping. |


| Signal and pins | When it is sent |
| --- | --- |
| **On Break** ['m', 'Pins: Joint Id, Location, Normal'] | Sent when the joint breaks. |


