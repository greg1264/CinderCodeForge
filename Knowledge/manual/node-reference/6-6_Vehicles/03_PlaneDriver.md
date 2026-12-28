# 6.6 Vehicles: Plane Driver
tags: vehicles, node-reference, svfire, manual, cryengine
about: C++: CPlaneDriverComponent, in Components/PlaneDriver.h.
status: reference (svfire manual v48)
---
### Plane Driver
**C++:** CPlaneDriverComponent, in Components/PlaneDriver.h. Get it with GetComponent<CPlaneDriverComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enter Plane** ['m', 'In: Passenger'] ['m', 'Out: Got In'] | Puts the passenger in and takes the controls: their physics goes off, they are hidden and carried by the plane. An empty Passenger uses Passenger Name, or the client entity. |
|  |  |
| **Exit Plane** ['m', 'Out: Got Out'] | Lets go of the controls and puts the passenger back down beside the plane. |
|  |  |
| **Is Occupied** ['m', 'Out: Occupied'] | True while somebody is in the plane. |
|  |  |
| **Get Airspeed** ['m', 'Out: Airspeed'] | Speed through the air in km/h. |
|  |  |
| **Get Angle Of Attack** ['m', 'Out: Angle Of Attack'] | Angle in degrees between where the nose points and where the plane is actually going. |
|  |  |
| **Is Stalling** ['m', 'Out: Stalling'] | True while the wing is past its stall angle. |
|  |  |
| **Get Throttle** ['m', 'Out: Throttle'] | Throttle setting from 0 to 1. |
|  |  |
| **Set Throttle** ['m', 'In: Throttle'] | Sets the throttle straight away, from 0 to 1. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Plane Entered** ['m', 'Pins: Passenger'] | Sent once the player is in and flying has started. |
| **Plane Exited** ['m', 'Pins: Passenger'] | Sent once the player is back out and standing beside the plane. |
| **Plane Stall Changed** ['m', 'Pins: Stalling'] | Sent when the wing starts or stops stalling. |
