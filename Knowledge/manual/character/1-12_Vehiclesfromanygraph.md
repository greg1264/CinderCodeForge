# 1.12 Vehicles from any graph
tags: vehicles, from, any, graph, character, svfire, manual, cryengine
about: Get in, get out and ask about a car or a plane from any graph.
status: reference (svfire manual v48)
---

# 1.12 Vehicles from any graph
Get in, get out and ask about a car or a plane from any graph.

> **Quick start**
> 1. The car has **Vehicle Driver**, or the plane **Plane Driver**.
> 2. Give it **Entity Type** with Types **vehicle** (chapter 4.13).
> 3. In mplayer's playerinteractions graph, the vehicle case: **Enter Vehicle**.
> 4. Vehicle = Raycast Signal's **Entity**; Passenger = the player (**GetEntityId**).
> 5. To get out from anywhere: **Exit Current Vehicle**, Passenger = the player.


> **Tip**
> A raycast that hits a wheel or a door of the car still counts: these nodes look at the parents too.


> **Common Mistake**
> Nothing wired into Enter Vehicle's **Vehicle**. It then tries to enter nothing, and Got In is false.


### It works if…

**It works if…**
- Use on the car gets you in, and **Got In** is true.
- Exit Current Vehicle puts you down beside it.

*Every setting and node is on the next pages: "1.12 Vehicles from any graph: in detail".*

## 1.12 Vehicles from any graph: in detail
The Vehicles nodes are global: no component on the graph's entity is needed. Each one works on whichever the entity has, **Vehicle Driver** or **Plane Driver**.

| Node (Vehicles) | What it does |
| --- | --- |
| Is Vehicle | True if the entity, or one it is part of, has Vehicle Driver or Plane Driver. |
| Get Vehicle Entity | The car or plane itself, when the entity is a part parented under it. |
| Enter Vehicle | Puts Passenger in and starts driving or flying. An empty Passenger uses the vehicle's Passenger Name. Got In is false if it is no vehicle or already occupied. |
| Exit Vehicle | Gets the passenger out of this car or plane, beside it. |
| Exit Current Vehicle | Gets Passenger out of whatever they are in, with no need to aim at it. |
| Get Current Vehicle | The car or plane Passenger is riding in; empty when on foot. |
| Is Vehicle Occupied | True while somebody is in it. |
| Get Vehicle Passenger | Who is in it, if anyone. |


### Tuning a car while it drives
Vehicle Driver has a Set and a Get node for each of these. A change takes effect the next frame, so a graph can make ice slippery or a boost faster on the fly.

| Group | Set / Get nodes |
| --- | --- |
| Steering | Max Steer, Steer Speed, Air Leveling |
| Grip | Front Grip, Rear Grip, Front Side Grip, Rear Side Grip, Slide Grip, Front Slide Grip, Rear Slide Grip, Handbrake Grip |
| Brakes and springs | Brake Strength, Front Stiffness, Rear Stiffness, Front Damping, Rear Damping, Anti-Roll |
| Engine | Engine Power, Top Speed, Reverse Top Speed |
| 4x4 Low Range | Set Low Range / Is Low Range, Low Range Ratio, Low Range Grip |
| Camera | Camera Distance, Camera Height, Camera Look Height, Camera Follow Speed |
| Plane Driver adds **Get Airspeed** (km/h), **Get Angle Of Attack**, **Is Stalling**, and **Get Throttle** / **Set Throttle** (0 to 1). |  |


