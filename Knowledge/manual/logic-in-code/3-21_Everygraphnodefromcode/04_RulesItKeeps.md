# 3.21 Every graph node from code: Rules it keeps
tags: every, graph, node, from, code, logic-in-code, svfire, manual, cryengine
about: • Components in GameTokenSchematyc/GameTokenSchematyc.h, such as Screen Raycast, the weapons and the AI, are included from a .cpp built on its own, under NoUber
status: reference (svfire manual v48)
---
### Rules it keeps
• Components in GameTokenSchematyc/GameTokenSchematyc.h, such as Screen Raycast, the weapons
and the AI, are included from a .cpp built on its own, under NoUberFile in CMakeLists.txt, as PlayerAbilities.cpp and CharacterSelect.cpp are. • GetComponent hands back the first one. Where an entity has several, such as Animation Sets or renamed gates, see chapters 3.14 and 3.7. • Player Abilities is on its own entity, so GetComponent on mplayer gives nullptr. The Abilities group finds it for you: Nodes::Abilities::UseAbility("Armor"). • Is Basic AI Moving was the one node code could not reach. IsMoving() on the Basic AI Navigator is public now.
