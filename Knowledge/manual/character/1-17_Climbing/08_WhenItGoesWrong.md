# 1.17 Climbing: When it goes wrong
tags: climbing, character, svfire, manual, cryengine
about: When it goes wrong: Symptom, Never grabs, Grabs as soon as I walk up, Shimmying stops early, Falls through the roof after pulling up, Stuck on top after pulling up, Drifts while hanging
status: reference (svfire manual v48)
---
### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Never grabs | The red arrow points out of the wall, the lip is beyond Grab Distance, the body faces away (Grab Angle), or Enabled is off. The Climber's Debug Draw says (in reach) when Try Grab would work. |
| Grabs as soon as I walk up | Auto Grab On Ground. Untick it to grab only by jumping or with Try Grab. |
| Shimmying stops early | Width is shorter than the ledge. |
| Falls through the roof after pulling up | Climb Over Offset Z is far off. Read the console line and fix Z. |
| Stuck on top after pulling up | The feet land on the lip. Move Climb Over Offset Y further in. |
| Drifts while hanging | The graph still sends movement. Stop it on the grab signals, or untick Keep Collider. |
| Climbs down into the ground | The ladder's origin is at its foot but Height is not 0. |
| Move keys still work while climbing | Block Action Map is empty, or a menu already holds that map. |
