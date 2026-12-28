# 1.6 Animation: Why not Animated Mesh: Play Animation, Properties
tags: animation, character, svfire, manual, cryengine
about: Animated Mesh's Play Animation starts a fresh copy every time it runs, even when that animation is already playing.
status: reference (svfire manual v48)
---
### Why not Animated Mesh: Play Animation
Animated Mesh's **Play Animation** starts a fresh copy every time it runs, even when that animation is already playing. The update graph runs it over and over, and each call adds another entry to the engine's animation queue for that layer. That is where the animation queue errors came from. **Play Base Animation** checks first, and does nothing when the same animation is still playing.
Leave Animated Mesh on the entity, but don't use its Play Animation node for movement any more. Every animation should go through Animation Queue (or Watched Animation Player, below).

### Properties

| Property | What it does |
| --- | --- |
| Character Slot | Where to look for the character first. If that slot is empty, the first slot holding a character is used, so 0 works with any Animated Mesh. |
| Default Blend Time | Seconds to blend into a new animation when a node's Blend Time is left at 0. Default 0.2. |
| Action Layer | The layer one-shots play on, 1 to 15. Movement always uses layer 0, so an action plays over the walk. Default 1. |
| Max Waiting | How many one-shots can wait behind the one playing. More than this are dropped with a warning. Default 4. |
