# 1.13 Doors: Properties
tags: doors, character, svfire, manual, cryengine
about: Properties: Property, Door Kind, Open Angle, Hinge Offset, Slide Offset, Open Time, Start Open
status: reference (svfire manual v48)
---
### Properties

| Property | What it does |
| --- | --- |
| Door Kind | Hinged swings around the hinge. Sliding moves by Slide Offset. |
| Open Angle | Hinged: degrees it swings open, about the up axis. Negative swings the other way. Default 90. |
| Hinge Offset | Hinged: metres from the entity's origin to the hinge, along the door's own axes. 0 when the mesh's pivot is already on the hinge. |
| Slide Offset | Sliding: where it moves to when open, in metres along the door's own axes. Default 1, 0, 0. |
| Open Time | Seconds to open or close fully, easing in and out; 0 is instant. Default 1. |
| Start Open | Open when the game starts. |
| Locked | Starts locked: nothing opens or closes it until Set Door Locked unlocks it. |
| Auto Close | Seconds after it is fully open that it closes by itself; 0 stays open. It does not count while Locked. |
| Listen To Raycast | Hears the player's raycast when it names this door, and sends Door Raycast. |
| Auto Toggle | The raycast opens and closes it by itself when the key matches and it is in range. Off: only Door Raycast fires. |
| Raycast Name | Name the player's raycast is sent with. Default raycast. |
| Keys | Keys on Text 2 that use the door, e.g. use. Empty: any key. |
| Range Target | Who must be within Use Range, by name. Default @player. |
| Use Range | Metres from Range Target to the nearest point of the door; 0 is any distance. Default 3. |
| New properties do not fill in on doors placed before a build that added them. Type them in once in the level's Properties panel. |  |
