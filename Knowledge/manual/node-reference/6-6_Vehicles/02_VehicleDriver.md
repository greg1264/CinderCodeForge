# 6.6 Vehicles: Vehicle Driver
tags: vehicles, node-reference, svfire, manual, cryengine
about: C++: CVehicleDriverComponent, in Components/VehicleDriver.h.
status: reference (svfire manual v48)
---
### Vehicle Driver
**C++:** CVehicleDriverComponent, in Components/VehicleDriver.h. Get it with GetComponent<CVehicleDriverComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enter Vehicle** ['m', 'In: Passenger'] ['m', 'Out: Got In'] | Puts the passenger in and starts driving: their physics goes off, they are hidden and carried by the car. An empty Passenger uses Passenger Name, or the client entity. |
|  |  |
| **Exit Vehicle** ['m', 'Out: Got Out'] | Stops driving and puts the passenger back down beside the car, facing the way it faces. |
|  |  |
| **Is Occupied** ['m', 'Out: Occupied'] | True while somebody is in the car. |
|  |  |
| **Get Passenger** ['m', 'Out: Passenger'] | Entity currently in the car, if any. |
|  |  |
| **Set Low Range** ['m', 'In: Enabled'] | Switches 4x4 Low Range on or off: more pulling force for climbing, lower top speed. Uses the Low Range Ratio in the Engine group. |
|  |  |
| **Is Low Range** ['m', 'Out: Low Range'] | True while 4x4 Low Range is on. |
|  |  |
| **Set Max Steer** ['m', 'In: Max Steer'] | Largest front wheel angle in degrees. Takes effect next frame. |
|  |  |
| **Get Max Steer** ['m', 'Out: Max Steer'] | Current Max Steer. |
|  |  |
| **Set Steer Speed** ['m', 'In: Steer Speed'] | Degrees per second the wheels turn. Takes effect next frame. |
|  |  |
| **Get Steer Speed** ['m', 'Out: Steer Speed'] | Current Steer Speed. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Air Leveling** ['m', 'In: Air Leveling'] | How firmly the car levels itself in the air; 0 is off. Takes effect next frame. |
|  |  |
| **Get Air Leveling** ['m', 'Out: Air Leveling'] | Current Air Leveling. |
|  |  |
| **Set Front Grip** ['m', 'In: Front Grip'] | Front tire friction; 0 uses the ground's surface type. Takes effect next frame. |
|  |  |
| **Get Front Grip** ['m', 'Out: Front Grip'] | Current Front Grip. |
|  |  |
| **Set Rear Grip** ['m', 'In: Rear Grip'] | Rear tire friction; 0 uses the ground's surface type. Takes effect next frame. |
|  |  |
| **Get Rear Grip** ['m', 'Out: Rear Grip'] | Current Rear Grip. |
|  |  |
| **Set Front Side Grip** ['m', 'In: Front Side Grip'] | Multiplier on sideways grip at the front. Takes effect next frame. |
|  |  |
| **Get Front Side Grip** ['m', 'Out: Front Side Grip'] | Current Front Side Grip. |
|  |  |
| **Set Rear Side Grip** ['m', 'In: Rear Side Grip'] | Multiplier on sideways grip at the rear. Takes effect next frame. |
|  |  |
| **Get Rear Side Grip** ['m', 'Out: Rear Side Grip'] | Current Rear Side Grip. |
|  |  |
| **Set Slide Grip** ['m', 'In: Slide Grip'] | Multiplier once a tire is sliding. Takes effect next frame. |
|  |  |
| **Get Slide Grip** ['m', 'Out: Slide Grip'] | Current Slide Grip. |
|  |  |
| **Set Brake Strength** ['m', 'In: Brake Strength'] | Braking torque on each wheel. Takes effect next frame. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Brake Strength** ['m', 'Out: Brake Strength'] | Current Brake Strength. |
|  |  |
| **Set Handbrake Grip** ['m', 'In: Handbrake Grip'] | Grip of wheels locked by the handbrake. Takes effect next frame. |
|  |  |
| **Get Handbrake Grip** ['m', 'Out: Handbrake Grip'] | Current Handbrake Grip. |
|  |  |
| **Set Front Stiffness** ['m', 'In: Front Stiffness'] | Multiplier on front spring stiffness. Takes effect next frame. |
|  |  |
| **Get Front Stiffness** ['m', 'Out: Front Stiffness'] | Current Front Stiffness. |
|  |  |
| **Set Rear Stiffness** ['m', 'In: Rear Stiffness'] | Multiplier on rear spring stiffness. Takes effect next frame. |
|  |  |
| **Get Rear Stiffness** ['m', 'Out: Rear Stiffness'] | Current Rear Stiffness. |
|  |  |
| **Set Front Damping** ['m', 'In: Front Damping'] | Share of critical damping at the front, 0 to 1. Takes effect next frame. |
|  |  |
| **Get Front Damping** ['m', 'Out: Front Damping'] | Current Front Damping. |
|  |  |
| **Set Rear Damping** ['m', 'In: Rear Damping'] | Share of critical damping at the rear, 0 to 1. Takes effect next frame. |
|  |  |
| **Get Rear Damping** ['m', 'Out: Rear Damping'] | Current Rear Damping. |
|  |  |
| **Set Anti-Roll** ['m', 'In: Anti-Roll'] | Resists body lean in corners; 0 is off. Takes effect next frame. |
|  |  |
| **Get Anti-Roll** ['m', 'Out: Anti-Roll'] | Current Anti-Roll. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Engine Power** ['m', 'In: Engine Power'] | How hard it accelerates; 0 keeps Vehicle Physics' Power. Takes effect next frame. |
|  |  |
| **Get Engine Power** ['m', 'Out: Engine Power'] | Current Engine Power. |
|  |  |
| **Set Top Speed** ['m', 'In: Top Speed'] | km/h where the engine runs out of power going forward. Takes effect next frame. |
|  |  |
| **Get Top Speed** ['m', 'Out: Top Speed'] | Current Top Speed. |
|  |  |
| **Set Reverse Top Speed** ['m', 'In: Reverse Top Speed'] | km/h where the engine runs out of power in reverse. Takes effect next frame. |
|  |  |
| **Get Reverse Top Speed** ['m', 'Out: Reverse Top Speed'] | Current Reverse Top Speed. |
|  |  |
| **Set Low Range Ratio** ['m', 'In: Low Range Ratio'] | Pulling force multiplier and top speed divider in Low Range. Takes effect next frame. |
|  |  |
| **Get Low Range Ratio** ['m', 'Out: Low Range Ratio'] | Current Low Range Ratio. |
|  |  |
| **Set Low Range Grip** ['m', 'In: Low Range Grip'] | Forward grip multiplier in Low Range. Takes effect next frame. |
|  |  |
| **Get Low Range Grip** ['m', 'Out: Low Range Grip'] | Current Low Range Grip. |
|  |  |
| **Set Camera Distance** ['m', 'In: Camera Distance'] | Metres behind the vehicle. Takes effect next frame. |
|  |  |
| **Get Camera Distance** ['m', 'Out: Camera Distance'] | Current Camera Distance. |
|  |  |
| **Set Camera Height** ['m', 'In: Camera Height'] | Metres above the vehicle's origin. Takes effect next frame. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Camera Height** ['m', 'Out: Camera Height'] | Current Camera Height. |
|  |  |
| **Set Camera Look Height** ['m', 'In: Camera Look Height'] | Height above the vehicle's origin the camera aims at. Takes effect next frame. |
|  |  |
| **Get Camera Look Height** ['m', 'Out: Camera Look Height'] | Current Camera Look Height. |
|  |  |
| **Set Camera Follow Speed** ['m', 'In: Camera Follow Speed'] | Higher follows tighter. Takes effect next frame. |
|  |  |
| **Get Camera Follow Speed** ['m', 'Out: Camera Follow Speed'] | Current Camera Follow Speed. |
|  |  |
| **Set Front Slide Grip** ['m', 'In: Front Slide Grip'] | Grip multiplier on the front tires while they slide. Takes effect next frame. |
|  |  |
| **Get Front Slide Grip** ['m', 'Out: Front Slide Grip'] | Current Front Slide Grip. |
|  |  |
| **Set Rear Slide Grip** ['m', 'In: Rear Slide Grip'] | Grip multiplier on the rear tires while they slide. Takes effect next frame. |
|  |  |
| **Get Rear Slide Grip** ['m', 'Out: Rear Slide Grip'] | Current Rear Slide Grip. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Vehicle Entered** ['m', 'Pins: Passenger'] | Sent once the player is in and driving has started. |
| **Vehicle Exited** ['m', 'Pins: Passenger'] | Sent once the player is back out and standing beside the car. |
