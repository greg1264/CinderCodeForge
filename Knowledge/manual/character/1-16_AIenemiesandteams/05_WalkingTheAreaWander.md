# 1.16 AI enemies and teams: Walking the area: wander
tags: enemies, and, teams, character, svfire, manual, cryengine
about: With no target, the brain walks to random spots within Wander Radius of where it stood when the game started, at Wander Speed, and stands Wander Pause seconds a
status: reference (svfire manual v48)
---
### Walking the area: wander
With no target, the brain walks to random spots within **Wander Radius** of where it stood when the game started, at **Wander Speed**, and stands **Wander Pause** seconds at each. It does this through the Action Controller: **Patrol** to walk there, **Idle** on arrival. So the AI's animation graph needs a walk on Patrol.
Wander only starts from Idle, so a Search or any other action a graph sets is left alone. It needs **Automatically Command Actions** on, and waits for the AI's gun. A spot it never starts moving to is given up after 3 seconds, any walk after 30. Wander Radius 0 stands still.
