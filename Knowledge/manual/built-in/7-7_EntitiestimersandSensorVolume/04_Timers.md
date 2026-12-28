# 7.7 Entities, timers and Sensor Volume: Timers
tags: entities, timers, and, sensor, volume, built-in, svfire, manual, cryengine
about: A Timer is added to the class in the Script Browser, like a variable.
status: reference (svfire manual v48)
---
### Timers
A Timer is added to the class in the Script Browser, like a variable. Its Units are Frames, Seconds, or Random (a range of seconds), with a Duration, and the flags AutoStart and Repeat; a new timer is 1 second with AutoStart. An AutoStart timer starts in game mode when the object starts; a timer that belongs to a state starts when that state is entered. Its signal, under its own name, fires when it runs out.
The entity timer action does the same from a node: an Action node with Duration, AutoStart (on by default) and Repeat, and a Tick signal. Without Repeat it stops itself after the first Tick. The debug text action draws Text at Pos in Color on screen every frame while it runs.
