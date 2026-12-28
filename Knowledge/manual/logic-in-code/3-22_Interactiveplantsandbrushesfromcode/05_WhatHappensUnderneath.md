# 3.22 Interactive plants and brushes from code: What happens underneath
tags: interactive, plants, and, brushes, from, code, logic-in-code, svfire, manual, cryengine
about: What happens underneath: Part, Finding the object, The stand-in, Removing, Coming back, Files
status: reference (svfire manual v48)
---
### What happens underneath

| Part | What it does |
| --- | --- |
| Finding the object | The ray's collider carries the plant's or brush's render node as static foreign data. GetEntityStatObj() gives the model, GetStatObjGroupId() the vegetation group, and the ERF_PICKABLE render flag the Pickable tick. |
| The stand-in | A default-class entity flagged ENTITY_FLAG_CLIENT_ONLY and ENTITY_FLAG_NO_SAVE, with an Entity Type, no model and no physics. Kept in a list by model path and position, to 1 cm, never by render node pointer. |
| Removing | Every render node with that model at that spot is hidden with SetRndFlags(ERF_HIDDEN, true), dephysicalized and dropped from cached shadows. The spot goes on a removed list. |
| Coming back | The Screen Raycast's Update hides removed ones again every half second, and its cast passes through them. Its Reset, entering or leaving game mode, shows them again and deletes every stand-in. |
| Files | GameTokenSchematyc.h/.cpp: Screen Raycast and Remove Interactive Object. Components/EntityType.h/.cpp: Interactive Models. Components/GlobalNodes.h: the C++ call. |
