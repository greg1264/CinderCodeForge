# 3.15 Sound and abilities from code: How Player Abilities keeps out of trouble
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: How Player Abilities keeps out of trouble: What it does
status: reference (svfire manual v48)
---
### How Player Abilities keeps out of trouble

| What it does | Why (chapter 3.12) |
| --- | --- |
| A key press is only noted in OnInputEvent. The ability is used in the next Update. | Nothing is done inside an input callback: note it there and act in Update (chapter 3.8). |
| Ability Used, Ability Ended and Not Enough Mana go into a list, and are sent at the start of the next Update. | A graph that answers Ability Used by calling Use Ability again queues for the next frame instead of changing the list while it is being sent. |
| Cast and hit effects each get a small effect entity, removed when the effect ends or after Effect Max Time. | A looping effect still stops, and a hit effect stays where it landed. |
| Effects are looked up when the component starts, not on the first cast. | Avoids the engine's Particle asset runtime access warning and the hitch that goes with it. |
| Entering or leaving game mode refills mana, clears cooldowns and removes effects. | Every test run starts the same. |
