# 4.13 Entity Type
tags: entity, type, logic-in-schematyc, svfire, manual, cryengine
about: Tag an entity as vehicle, door or pickup, so graphs and signals can tell them apart.
status: reference (svfire manual v48)
---

# 4.13 Entity Type
Tag an entity as vehicle, door or pickup, so graphs and signals can tell them apart.

> **Quick start**
> 1. Add **Entity Type** to the entity.
> 2. Type its **Types**: vehicle, or vehicle,car; door for a door.
> 3. Ask from any graph: **Is Entity Type** with the raycast's Entity and a type.
> 4. Send only to some: **Send Signal By Name To Type**.
> 5. Raycast From Screen puts the hit's Types on the raycast's Type pin (chapter 4.14).


> **Tip**
> A part parented under the car still counts: Is Entity Type and Get Types Of Entity look at the parents too.


> **Common Mistake**
> An empty Type matches nothing, and a typo in Types quietly matches nothing either.


### It works if…

**It works if…**
- Is Entity Type is true on the hit entity.
- The Switch on Type takes the right case.

*Every setting and node is on the next pages: "4.13 Entity Type: in detail".*

## 4.13 Entity Type: in detail
Names are not case sensitive, and spaces around them are ignored. A Type input may list several (vehicle,plane) and matches if any one of them is in the entity's Types. An empty Type matches nothing.

| Node | What it does |
| --- | --- |
| Has Type (component) | True if this entity's own Types has the name, or any of several. |
| Get Entity Types (component) | This entity's Types, as typed. |
| Set Entity Types (component) | Changes Types, e.g. a wreck stops being a vehicle. Back to the Properties value when game mode ends. |
| Is Entity Type (Types) | True if the entity, or one it is part of, has a matching Entity Type. |
| Get Types Of Entity (Types) | The entity's Types, or the nearest parent's; empty when it has none. |
| The component nodes only work on the entity the component is on. The Types module nodes take any entity, which is what a raycast or a signal hands you. |  |


### Where types are used
• Send Signal By Name To Type and Send Named Signal To Type deliver only to matching entities. • Send ... To Entity puts the target's own Types on the receiver's Type pin. • Raycast From Screen, with its Text 2 filled in, puts the hit's Types on the raycast's Type pin, so the receiver
can Switch on it (chapter 4.14). • Get Types Of Entity, for anything else that needs them, such as a send of your own. • A door: Types **door**, so the player's Type Switch sends it to the door case (chapter 1.13).

