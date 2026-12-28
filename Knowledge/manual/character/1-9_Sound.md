# 1.9 Sound
tags: sound, character, svfire, manual, cryengine
about: Play a sound from a graph by typing its name.
status: reference (svfire manual v48)
---

# 1.9 Sound
Play a sound from a graph by typing its name.

> **Quick start**
> 1. Open **Tools > Simple Audio**. Drag your sound files in.
> 2. Give each one a short **Name**, like **shot**. Save.
> 3. Add **Simple Audio** to the entity that makes the noise.
> 4. In its graph: wire **Trigger Pressed** into **Play Sound**.
> 5. Type **shot** into **Sound Name**. Done.


> **Tip**
> Save the sounds file while the game is running. You hear the change within a second.


> **Common Mistake**
> Nothing plays? Check the **Sound Name** matches Simple Audio exactly. The console says **[Audio] no** **sound named ...** once.


### It works if…

**It works if…**
- You hear the sound when the node runs.
- A 3D sound gets quieter as you walk away.
- The console has no **[Audio]** warnings.

*Every setting and node is on the next pages: "1.9 Sound: in detail".*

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


### 2D and 3D
Each sound is 2D or 3D in the sounds file, not in the graph. The listener is always the camera being rendered.

| Sound | What Play Sound does with it |
| --- | --- |
| 2D | Plays flat, the same everywhere: menu clicks and music. |
| 3D | Plays at the entity and follows it as it moves, quieter with distance between Min Distance and Max Distance. If the entity is removed, its sound stops. |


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


### Good to know
• In Sandbox, a sounds file saved while the game runs is picked up within a second. There is no need to
leave game mode to hear a change. • Entering or leaving game mode, and unloading a level, stop every sound. • Up to 128 sounds play at once. Past that, the oldest sound that is not looping is cut. Max Copies in the sounds file sets a lower limit for one sound, such as 4 for a fast gun. • WAV, OGG, MP3 and FLAC all play. Paths are asset paths, so sounds inside .pak files work too. • A name that is not in any sounds file gives one warning, [Audio] no sound named ..., and is then quiet, so a graph calling it every frame does not flood the console. • Sounds that are not streamed are loaded when gameplay starts, so the first shot does not hitch. Tick Stream for long music.

