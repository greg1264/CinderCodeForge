# 1.1 The player entity: From Game.dll
tags: the, player, entity, character, svfire, manual, cryengine
about: From Game.dll: Component, Player Mouse Yaw, Local Camera Pitch, Player Abilities, Component, Screen Raycast, Text 2
status: reference (svfire manual v48)
---
### From Game.dll

| Component | What it is for |
| --- | --- |
| Player Mouse Yaw | Turns the body from mouse X on its own, and hands mouse Y to Local Camera Pitch (chapter 1.5). |
| Local Camera Pitch | Pitches the Camera component from mouse Y within a limited range. |
| Player Abilities | Four ability slots with mana, cooldowns and effects (chapter 1.8). |


| Component | What it is for |
| --- | --- |
| Screen Raycast | Casts a ray through a screen pixel and reports the first hit, skipping entities you name. With **Text 2** filled in, Raycast From Screen also sends the raycast signal itself (chapter 4.14). |
| Team Raycast Hit Listener | Takes hits only from the opposing Gameplay Team. |
| Gameplay Team | Marks the entity Neutral, Team 1 or Team 2 without Factions.xml. |
| Animation Queue | Plays the Animated Mesh's animations: movement that restarts only when it changes, and one-shots that wait their turn (chapter 1.6). |
| Watched Animation Player | Plays an animation and reports back when it is nearly done and done (chapter 1.6). |
| Simple HUD | The HUD itself. Section 2 covers it. |
| Debug Log | Scrolling on-screen log of debug lines. |
| Input Delay | Starts a countdown from a graph and sends **Delay Finished** when it expires. |
| FGLogic | Flow Graph-style relay: sample a Bool, Float and String, then deliver them together. |
| The lowercase entries, **block cast**, **gateupdateanim**, **health gate**, **mouse interupt** and **stamgate**, are extra components on this entity that were given their own names. Their nodes then read as **stamgate::Signal Gate** **Input** and so on, which is what makes a graph with several gates readable. |  |
