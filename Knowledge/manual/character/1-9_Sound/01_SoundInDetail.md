# 1.9 Sound: Sound: in detail
tags: sound, character, svfire, manual, cryengine
about: Simple Audio plays sounds through miniaudio instead of the engine's own audio system.
status: reference (svfire manual v48)
---
## 1.9 Sound: in detail
**Simple Audio** plays sounds through miniaudio instead of the engine's own audio system. Every sound is set up once, in one sounds file made in Tools > Simple Audio (chapter 5.13), and the graph only says its name. There is nothing to set up in the Audio Controls Editor.

| Step | Do this |
| --- | --- |
| 1 | In Tools > Simple Audio, add the sound files, give each sound a short name such as shot, and save as Assets/Sounds/sounds.audio.xml. |
| 2 | Add Simple Audio to the entity that makes the sound: the pistol for a shot, the player for footsteps. |
| 3 | In that entity's graph, call Play Sound with the name. |


| Property | What it does |
| --- | --- |
| Sounds File | The sounds file to read. Default Sounds/sounds.audio.xml. One file for the whole game is usual; several also work. |
| Start Sound | A sound played as soon as gameplay starts, with no graph at all: ambience or music. Empty for none. |
