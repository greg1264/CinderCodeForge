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
