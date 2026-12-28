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

## 7.7 Entities, timers and Sensor Volume: in detail
Every Schematyc entity class has the hidden Entity component, and with it these nodes. They are listed under the Entity type in Add Node and take the entity as their first input. The C++ line is the IEntity call each one makes, read from EntitySchematycUtilFunctions.h; that file is internal to the engine, so game code calls IEntity directly.

### Entity nodes

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetName** ['m', 'In: Entity'] ['m', 'Out: Name'] | Get name of entity. |
|  |  |
| **GetObjectId** ['m', 'In: Entity'] ['m', 'Out: ObjectId'] | Get object id from entity. |
|  |  |
| **FindByName** ['m', 'In: Name'] ['m', 'Out: Entity'] | Finds an entity by name. |
|  |  |
| **Hide** ['m', 'In: Entity, Hide'] | Show/hide entity. |
|  |  |
| **IsHidden** ['m', 'In: Entity'] ['m', 'Out: Visible'] | True when the entity is hidden. Careful: the output is labelled Visible, but it is true when the entity is hidden. |
|  |  |
| **SetTransform** ['m', 'In: Entity, transform'] | Set Entity Transformation. |
|  |  |
| **GetTransform** ['m', 'In: Entity'] ['m', 'Out: transform'] | Get Entity Transformation. |
|  |  |
| **SetRotation** ['m', 'In: Entity, rotation'] | Set Entity Rotation. |
|  |  |
| **GetRotation** ['m', 'In: Entity'] ['m', 'Out: rotation'] | Get Entity Rotation. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetPosition** ['m', 'In: Entity, Position'] | Set Entity Position. |
|  |  |
| **Spawn** ['m', 'In: Entity Class, Transform'] ['m', 'Out: Entity'] | Spawns an entity instance in the world. Entity Class is a class name, such as a Schematyc entity class. |
|  |  |
| **Remove** ['m', 'In: Entity'] | Removes an entity instance from the world. |
|  |  |


### Signals every graph has

| Signal and pins | When it is sent |
| --- | --- |
| **Start** ['m', 'No pins'] | When the object starts running: entering game mode, or when the entity is spawned during play. |
| **Stop** ['m', 'No pins'] | When the object stops running: leaving game mode, or when the entity is removed. |
| **Update** ['m', 'Pins: Time'] | Every frame, with Time the seconds since the last one. A class with no Update receiver is not updated at all, so it costs nothing per frame. |


### Timers
A Timer is added to the class in the Script Browser, like a variable. Its Units are Frames, Seconds, or Random (a range of seconds), with a Duration, and the flags AutoStart and Repeat; a new timer is 1 second with AutoStart. An AutoStart timer starts in game mode when the object starts; a timer that belongs to a state starts when that state is entered. Its signal, under its own name, fires when it runs out.
The entity timer action does the same from a node: an Action node with Duration, AutoStart (on by default) and Repeat, and a Tick signal. Without Repeat it stops itself after the first Tick. The debug text action draws Text at Pos in Color on screen every frame while it runs.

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


