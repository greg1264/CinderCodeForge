# 7.7 Entities, timers and Sensor Volume: Sensor Volume (CrySensorSystem)
tags: entities, timers, and, sensor, volume, built-in, svfire, manual, cryengine
about: A box or sphere that reports entities entering and leaving it, by tag.
status: reference (svfire manual v48)
---
### Sensor Volume (CrySensorSystem)
A box or sphere that reports entities entering and leaving it, by tag. Its class is inside the CrySensorSystem plugin's Module folder, not in its Interface headers, so game code does not include it; use it from graphs. svfire's SV Gate (chapter 6.9) filters its signals.

| Property | What it sets |
| --- | --- |
| Dimensions | Determines the dimension of the volume. Inside: Shape (Box or Sphere), Size for a box, Radius for a sphere. |
| Tags | Tags the volume will listen to. Inside: Attribute (tags describing this volume), Listener (react to volumes with one or more of these tags). |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetVolumeSize** ['m', 'In: Size'] | Set size of box volume. |
| **GetVolumeSize** ['m', 'Out: Size'] | Get size of box volume. |
| **SetVolumeRadius** ['m', 'In: Radius'] | Set radius of sphere volume. |
| **GetVolumeRadius** ['m', 'Out: Radius'] | Get radius of sphere volume. |


| Signal and pins | When it is sent |
| --- | --- |
| **Entering** ['m', 'Pins: EntityId'] | Sent when an entity enters the sensor volume. |
| **Leaving** ['m', 'Pins: EntityId'] | Sent when an entity leaves the sensor volume. |
