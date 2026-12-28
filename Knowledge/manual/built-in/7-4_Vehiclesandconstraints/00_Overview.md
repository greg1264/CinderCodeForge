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
