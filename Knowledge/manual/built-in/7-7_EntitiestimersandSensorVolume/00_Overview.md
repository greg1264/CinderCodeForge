# 7.7 Entities, timers and Sensor Volume
tags: entities, timers, and, sensor, volume, built-in, svfire, manual, cryengine
about: The Entity nodes every class has, the timer action, the debug text action, and Sensor Volume.
status: reference (svfire manual v48)
---
# 7.7 Entities, timers and Sensor Volume
The Entity nodes every class has, the timer action, the debug text action, and Sensor Volume.

> **Quick start**
> 1. Entity nodes work on any entity id: GetName, FindByName, Hide, SetPosition, Spawn, Remove and the rest.
> 2. Feed them GetEntity for this entity, or an id from a raycast or a signal.
> 3. A delay or a repeat: add a Timer to the class in the Script Browser, or start the entity timer action.
> 4. A trigger volume: SensorVolume with a shape and tags; Entering and Leaving give the entity id.
> 5. In C++ these are IEntity calls; the table shows each one.


> **Tip**
> There is no GetPosition node, only SetPosition. Read the position from GetTransform.


> **Common Mistake**
> IsHidden's output is labelled Visible, but it is true when the entity is hidden. Wire it as Hidden.


### It works if…

**It works if…**
- FindByName finds the entity named in the level.
- Entering fires when something tagged to match walks in.

*Every setting and node is on the next pages: "7.7 Entities, timers and Sensor Volume: in detail".*
