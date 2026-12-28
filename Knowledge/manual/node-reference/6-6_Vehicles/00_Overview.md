# 6.6 Vehicles
tags: vehicles, node-reference, svfire, manual, cryengine
about: Vehicle Driver and Plane Driver, with every tuning value a graph can change.
status: reference (svfire manual v48)
---
# 6.6 Vehicles
Vehicle Driver and Plane Driver, with every tuning value a graph can change.

> **Quick start**
> 1. Vehicle Driver or Plane Driver goes on the car or plane.
> 2. From the player's graphs, the Vehicles group in 6.1 works on either: Enter Vehicle, Exit Current Vehicle.
> 3. In C++: #include "Components/VehicleDriver.h" or "Components/PlaneDriver.h".
> 4. Tuning Set nodes take effect the next frame.


> **Tip**
> Get Vehicle Entity turns a hit on a wheel or any other part into the vehicle itself, so a raycast can aim anywhere on it.


> **Common Mistake**
> Entering a vehicle that is already occupied. Got In is false.


### It works if…

**It works if…**
- Vehicle Entered and Vehicle Exited reach the vehicle's graph when code gets in and out.
- A tuning change shows in the drive the next frame.

*Every setting and node is on the next pages: "6.6 Vehicles: in detail".*
