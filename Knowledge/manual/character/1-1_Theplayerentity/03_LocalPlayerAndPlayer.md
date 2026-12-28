# 1.1 The player entity: Local Player and @player
tags: the, player, entity, character, svfire, manual, cryengine
about: Once the player types a name on the New Game menu, Rename Entity gives mplayer that name.
status: reference (svfire manual v48)
---
### Local Player and @player
Once the player types a name on the New Game menu, Rename Entity gives mplayer that name. Anything that found the player by the name mplayer then finds nothing. The **Local Player** component fixes that from both ends.

| Component | What it is for |
| --- | --- |
| Local Player | Marks this entity as the player. Add it to mplayer once. If a second entity has it, the newest one wins and the console names both. |

**Finding the player from any graph**
**Players::Get Local Player** is a global node: it works in any graph on any entity, with no component needed on that entity. It returns **Found** and the player's **Entity** ID, ready to send a signal to or read a position from. Found is false when no entity has Local Player, for example on the main menu level.
**@player instead of a name**
Wherever a node or property asks for an entity name, type **@player** and it means the entity with Local Player, whatever it is called right now. Letter case does not matter.

| Where | Field |
| --- | --- |
| Vehicle Driver, Plane Driver | Passenger Name |
| Screen Raycast | Ignore names, Add Ignore Entity By Name |
| Weapon Attachment | Auto Attach Owner, Attach Weapon By Name. Only when the weapon attaches itself to the player; a graph on the player uses GetEntityId as the owner instead. |
| Saves | Save Entity State, Load Entity State |
| Rename Entity | The entity to rename. @player is refused as the new name. |
| In Range (chapter 1.11) | Target Name, Set Range Target; and Is Entity In Range, Get Distance Between |
| Door (chapter 1.13) | Range Target, Set Door Range Target |

Spell it exactly. A typo such as @pkayer is treated as an ordinary entity name and quietly finds nothing. When @player itself finds nothing, the console says once: **'@player' was used, but no entity has a Local** **Player component**.
These are svfire's own fields. The engine's own name lookups, such as Schematyc's **FindByName**, Flow Graph and Lua, take @player only with the engine change in chapter 3.19.
