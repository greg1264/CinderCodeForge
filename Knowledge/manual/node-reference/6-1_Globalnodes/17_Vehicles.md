# 6.1 Global nodes: Vehicles
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Vehicles, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Vehicles
**C++:** Nodes::Vehicles, in Components/GlobalNodes.h. Defined at the end of Components/VehicleNodes.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Vehicle** ['m', 'In: Entity'] ['m', 'Out: Is Vehicle'] | True if the entity, or one it is part of, has Vehicle Driver or Plane Driver. Feed it a raycast's Entity Id. |
|  |  |
| **Get Vehicle Entity** ['m', 'In: Entity'] ['m', 'Out: Vehicle'] | The car or plane itself, when the entity is a part parented under it; empty if it is no vehicle. |
|  |  |
| **Enter Vehicle** ['m', 'In: Vehicle, Passenger'] ['m', 'Out: Got In'] | Puts Passenger into the car or plane and starts driving or flying. An empty Passenger uses the vehicle's Passenger Name. Got In is false if it is no vehicle or already occupied. |
|  |  |
| **Exit Vehicle** ['m', 'In: Vehicle'] ['m', 'Out: Got Out'] | Gets the passenger out of this car or plane, beside it. |
|  |  |
| **Exit Current Vehicle** ['m', 'In: Passenger'] ['m', 'Out: Got Out'] | Gets Passenger out of whatever car or plane they are in, with no need to aim at it. |
|  |  |
| **Get Current Vehicle** ['m', 'In: Passenger'] ['m', 'Out: Vehicle'] | The car or plane Passenger is riding in; empty when on foot. |
|  |  |
| **Is Vehicle Occupied** ['m', 'In: Vehicle'] ['m', 'Out: Occupied'] | True while somebody is in this car or plane. |
|  |  |
| **Get Vehicle Passenger** ['m', 'In: Vehicle'] ['m', 'Out: Passenger'] | Who is in this car or plane, if anyone. |
|  |  |
