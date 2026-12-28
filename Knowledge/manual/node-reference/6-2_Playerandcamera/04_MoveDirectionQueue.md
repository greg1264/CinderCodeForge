# 6.2 Player and camera: Move Direction Queue
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: C++: CMoveDirectionQueueComponent, in Components/MoveDirectionQueue.h.
status: reference (svfire manual v48)
---
### Move Direction Queue
**C++:** CMoveDirectionQueueComponent, in Components/MoveDirectionQueue.h. Get it with GetComponent<CMoveDirectionQueueComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Press Direction** ['m', 'In: Name'] | A movement key went down: puts its direction at the front, so it is now in charge. Names not in Directions are ignored. |
|  |  |
| **Release Direction** ['m', 'In: Name'] | A movement key came up: takes its direction out of the list; the newest key still held takes over, or Idle Name when none is. |
|  |  |
| **Clear Directions** ['m', 'No pins'] | Forgets every held key, so the direction becomes Idle Name; use when key releases may have been missed. |
|  |  |
| **Get Current Direction** ['m', 'Out: Direction'] | The newest held direction, or Idle Name when none is held. |
|  |  |
| **Get Held Count** ['m', 'Out: Held'] | How many movement keys are held right now. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Direction Changed** ['m', 'Pins: Direction, Previous'] | Sent when the newest held movement key changes, or Idle Name when none is held. |
