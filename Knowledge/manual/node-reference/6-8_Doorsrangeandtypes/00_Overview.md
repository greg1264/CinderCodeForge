# 6.8 Doors, range and types
tags: doors, range, and, types, node-reference, svfire, manual, cryengine
about: Doors, In Range, Entity Type, saved entity state, token listening and level events.
status: reference (svfire manual v48)
---
# 6.8 Doors, range and types
Doors, In Range, Entity Type, saved entity state, token listening and level events.

> **Quick start**
> 1. Each of these goes on the entity it is about: the door, the thing to stand near, the entity to tag.
> 2. From any graph, the Doors, Range and Types groups in 6.1 work on any entity, by id or by name.
> 3. In C++: each has its own header in Components, except Persistent State and Game Token Listener, in GameTokenSchematyc/GameTokenSchematyc.h.
> 4. Game Events has no nodes. Its three signals tell the graph that the game, a level load or a level start happened.


> **Tip**
> Names accept @player wherever a node asks for an entity by name, such as Set Range Target and Set Door Range Target.


> **Common Mistake**
> Turning Listen To Raycast off to stop a door opening itself. That stops Door Raycast too. Turn Auto Toggle off instead, and the graph decides.


### It works if…

**It works if…**
- The door opens from code as it does from the node.
- Entered Range fires in the graph when the target comes into range.

*Every setting and node is on the next pages: "6.8 Doors, range and types: in detail".*
