# 1.6 Animation: Nodes
tags: animation, character, svfire, manual, cryengine
about: Nodes: Node, Play Base Animation, Queue Action Animation, Clear Action Queue, Is Action Playing, Signal, Action Started
status: reference (svfire manual v48)
---
### Nodes

| Node | What it does |
| --- | --- |
| Play Base Animation | Movement on layer 0: Animation File, Looped, Blend Time, Speed. Does nothing if that animation is already playing, so it is safe to call every frame. Blend Time 0 uses Default Blend Time; Speed 0 means 1. |
| Queue Action Animation | A one-shot on Action Layer: Animation File, Blend Time, Speed. Plays straight away if nothing else is, otherwise waits for the current one to finish. |
| Clear Action Queue | Drops every one-shot still waiting. The one playing now finishes normally. |
| Is Action Playing | True while a one-shot is playing. |


| Signal | Sent when |
| --- | --- |
| Action Started | A queued one-shot starts. Carries **Animation File** and **Still Waiting**, how many are behind it. |
| Action Finished | A one-shot ends. **Reached End** says whether it played out or was cut off; **Queue** **Empty** is true when nothing else is waiting. |
