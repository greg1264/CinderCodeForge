# 4.4 Signals by name
tags: signals, name, logic-in-schematyc, svfire, manual, cryengine
about: Talk between entities with named signals: Vehicle Signal, Raycast Signal, Player Action Signal.
status: reference (svfire manual v48)
---
# 4.4 Signals by name
Talk between entities with named signals: Vehicle Signal, Raycast Signal, Player Action Signal.

> **Quick start**
> 1. In the receiving graph, add the receiver by name, e.g. **Vehicle Signal** (Named Signals).
> 2. Where it happens, add **Send Signal By Name** and type **vehicle** into Name.
> 3. Fill in the values to pass along: Type, Integer, Number, Text to Text 4, Entity, Bool, Vector.
> 4. To reach only some entities: **... To Type**, or one: **... To Entity**.


> **Tip**
> Name may list several: **vehicle,raycast** fires both receivers.


> **Common Mistake**
> A name that is not one of the 51 fires nothing but Any Signal By Name, with one console warning. Check the spelling against the list on the next page.


### It works if…

**It works if…**
- The graph that starts from Vehicle Signal runs when something sends vehicle.
- Its pins hold the values the sender filled in.

*Every setting and node is on the next pages: "4.4 Signals by name: in detail".*
