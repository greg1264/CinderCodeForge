# 1.16 AI enemies and teams: Its own gun: Basic AI Weapon
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Every AI of a class shares one graph, so a gun found by name could only ever be held by one of them.
status: reference (svfire manual v48)
---
### Its own gun: Basic AI Weapon
Every AI of a class shares one graph, so a gun found by name could only ever be held by one of them. With **Weapon Class** set, each AI spawns its own copy when the game starts and holds it in **Weapon Joint**, using the gun's own Weapon Attachment offsets. The copy is named after the AI with _weapon on the end. The AI waits for it before it looks for targets or wanders. **Get Basic AI Weapon** gives the gun's entity.

| Property | What it does |
| --- | --- |
| Enabled | Fires the held weapon while attacking. |
| Attack Range | Furthest it opens fire from, in metres. Default 25. |
| Auto Attack | Switches Chase to Attack inside Attack Range, and back to Chase 2 m beyond it. Off: drive Attack from a graph. Default on. |
| Accuracy | Fraction of shots aimed true: 1 is perfect, 0.5 is half. Default 0.6. |
| Miss Spread | Degrees a missed shot is thrown off by, so the player sees near misses. Default 7. |
| Aim Height Offset | Aims this far above the target's origin, at the chest. Default 1.1. |
| Muzzle Height | Height above the AI's origin its shots start from. Default 1.4. |
| Trigger Pulse | Seconds between trigger pulls; semi automatic guns need it. 0 holds the trigger down. Default 0.35. |
| Reload When Empty | Reloads by itself when the clip runs dry. Default on. |
| Debug Logging | Prints aim and fire decisions, and draws every Team Raycast Hits shot. Default off. |
| Weapon Class | The gun's entity class. Each AI spawns its own. Empty: attach a gun from a graph instead. |
| Weapon Joint | Skeleton joint the gun is held in. Default mixamorig:RightHand. |
