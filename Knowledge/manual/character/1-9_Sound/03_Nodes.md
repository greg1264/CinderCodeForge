# 1.9 Sound: Nodes
tags: sound, character, svfire, manual, cryengine
about: Nodes: Node (Simple Audio), Play Sound, Play Sound At Position, Stop Sound, Stop All Sounds, Is Sound Playing, Sound Finished (signal)
status: reference (svfire manual v48)
---
### Nodes

| Node (Simple Audio) | What it does |
| --- | --- |
| Play Sound | Sound Name: plays it from this entity. Played is false when the name is not in the file. |
| Play Sound At Position | Plays it at a point, such as a hit position. It stays there rather than following the entity. |
| Stop Sound | Stops this entity's copies of the sound, fading out if the sound has a Fade Out. |
| Stop All Sounds | Stops everything this entity is playing. |
| Is Sound Playing | True while this entity is playing the sound. |
| Sound Finished (signal) | One of this entity's sounds played to its end. Sound Name says which. Not sent for looping sounds or for Stop Sound. |
| Graphs on entities without the component use the global **Audio** nodes. They find a sound in Sounds/sounds.audio.xml, or in any other sounds file a Simple Audio has already loaded. |  |
| **Node (Audio)** | **What it does** |
| Play Sound 2D | Plays a sound flat, even one set up as 3D. For menus and music. |
| Play Sound At Position | Plays it at a point. A 2D sound still plays flat. |
| Stop Sound / Stop All Sounds | Stops every copy of the sound, or every sound, from any entity. Stop Sound's Stopped says how many. |
| Is Sound Playing | True while any copy of the sound is playing, from any entity. |
| Set Group Volume / Get Group Volume | The player's volume for a group, for example Music 0.5 from an options menu. 1 is as mixed in the sounds file, 0 is silent. |


| Node (Audio) | What it does |
| --- | --- |


| Node (Audio) | What it does |
| --- | --- |
| Set Master Volume / Get Master Volume | The volume of everything. 1 is normal, 0 is silent. |
| A group's Mix Volume in the sounds file and Set Group Volume multiply: Music mixed at 0.8 and set to 0.5 plays at 0.4. The mix is the designer's balance and Set Group Volume is the player's setting, so neither has to undo the other. |  |
