# 6.7 HUD, menus and sound: Simple Audio
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: C++: CSimpleAudioComponent, in Components/SimpleAudio.h.
status: reference (svfire manual v48)
---
### Simple Audio
**C++:** CSimpleAudioComponent, in Components/SimpleAudio.h. Get it with GetComponent<CSimpleAudioComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Play Sound** ['m', 'In: Sound Name'] ['m', 'Out: Played'] | Plays a sound from the sounds file; a 3D sound plays at this entity and follows it. |
|  |  |
| **Play Sound At Position** ['m', 'In: Sound Name, Position'] ['m', 'Out: Played'] | Plays a sound at a point in the world (e.g. a hit point); it doesn't follow this entity. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Stop Sound** ['m', 'In: Sound Name'] ['m', 'Out: Stopped'] | Stops this entity's copies of a sound (fading out if the sound has Fade Out). |
|  |  |
| **Stop All Sounds** ['m', 'No pins'] | Stops every sound this entity is playing. |
|  |  |
| **Is Sound Playing** ['m', 'In: Sound Name'] ['m', 'Out: Playing'] | True while this entity is playing the sound. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Sound Finished** ['m', 'Pins: Sound Name'] | One of this entity's sounds played to its end; not sent for looping sounds or Stop Sound. |
