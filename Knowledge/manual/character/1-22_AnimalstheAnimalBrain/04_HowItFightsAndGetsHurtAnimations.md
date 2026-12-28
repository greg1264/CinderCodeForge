# 1.22 Animals: the Animal Brain: How it fights and gets hurt, Animations
tags: animals, the, animal, brain, character, svfire, manual, cryengine
about: - Bites go to the target's Team Raycast Hit Listener, so the player's damage graph works unchanged.
status: reference (svfire manual v48)
---
### How it fights and gets hurt
- Bites go to the target's **Team Raycast Hit Listener**, so the player's damage graph works unchanged. An animal target takes them through its own Animal Brain.
- Shots hurt it through its own Team Raycast Hit Listener. Hits to and from an Animal Brain always count, even for Neutral animals.
- Weapon shots call the brain directly, so every animal within Hear Gunshots reacts. **Make Animal Noise** (global node) does the same from a graph.
- A predator bites on the run when it is in reach, and stands to bite only when its target is nearly still.


### Animations
With **Play Animations** on it plays the clips by itself: Walk or Run while moving, else the state's clip (Idle when that slot is empty). Attack and Hurt are one-shots; Death plays once and holds. Match the feet to the speed with Walk / Run Anim Speed. Off: play them from a graph on **Animal State Changed**.
