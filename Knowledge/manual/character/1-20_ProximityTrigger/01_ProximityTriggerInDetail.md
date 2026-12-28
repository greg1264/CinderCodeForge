# 1.20 Proximity Trigger: Proximity Trigger: in detail
tags: proximity, trigger, character, svfire, manual, cryengine
about: Proximity Trigger checks a few times a second (Check Interval) for entities inside its shape.
status: reference (svfire manual v48)
---
## 1.20 Proximity Trigger: in detail
Proximity Trigger checks a few times a second (Check Interval) for entities inside its shape. It finds characters, AI, vehicles and physics props through physics, plus the Local Player always, even riding in a vehicle with physics off. Something is inside when the middle of its bounds is inside the shape. The shape follows the entity's position and rotation; scale is ignored. An entity can have several Proximity Triggers.
