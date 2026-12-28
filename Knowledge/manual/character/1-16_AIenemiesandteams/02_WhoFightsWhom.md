# 1.16 AI enemies and teams: Who fights whom
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Gameplay Team decides it.
status: reference (svfire manual v48)
---
### Who fights whom
Gameplay Team decides it. Put one on everything that fights or can be shot, the player too.

| When | They are |
| --- | --- |
| Team 1 meets Team 2 | Hostile: they look for, chase and shoot each other. |
| Both on the same team | Friendly: never a target, and hits between them are refused. |
| Either is Neutral, or has no Gameplay Team | Neither: never a target, and takes no team hits. A Neutral AI never looks for anyone. |

An AI with a Basic AI Brain but no Gameplay Team gets one added by the brain, on its **Automatic Team**. A team changed during play goes back when game mode ends.
