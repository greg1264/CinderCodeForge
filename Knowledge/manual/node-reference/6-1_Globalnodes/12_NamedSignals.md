# 6.1 Global nodes: Named Signals
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::NamedSignals, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Named Signals
**C++:** Nodes::NamedSignals, in Components/GlobalNodes.h. Defined at the end of Components/NamedSignals.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Send Named Signal** ['m', 'In: Channel, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires Named Signal Received in every Named Signal Receiver listening on Channel. Sent is false when nobody was listening. |
|  |  |
| **Send Named Signal To Type** ['m', 'In: Channel, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Like Send Named Signal, but only receivers on entities whose Entity Type matches Type (vehicle, or vehicle,plane for either). |
|  |  |
| **Send Named Signal To Entity** ['m', 'In: Target, Channel, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires Named Signal Received only in Target's receivers listening on Channel, e.g. the Entity Id a raycast hit. Type arrives as Target's own Types. |
|  |  |
| **Send Signal By Name** ['m', 'In: Name, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires the signal with this Name (vehicle fires Vehicle Signal) in every entity's graph. Several names, vehicle,raycast, fire each. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Send Signal By Name To Type** ['m', 'In: Name, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Like Send Signal By Name, but only entities whose Entity Type matches Type hear it. |
|  |  |
| **Send Signal By Name To Entity** ['m', 'In: Target, Name, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires the signal with this Name only in Target's graph, e.g. the Entity Id a raycast hit. Type arrives as Target's own Types. |
|  |  |
| The receiving end is one signal per name, 57 of them, each a node of its own with no component needed. Picking the node picks the name; each carries Type, Integer, Number, Text to Text 4, Entity, Bool and Vector. In C++ they are heard with a listener (chapter 3.18). |  |
| **Signal node** **Name** | **Signal node** **Name** **Signal node** **Name** |
| Interact Signal interact | Open Signal open Save Signal save |
| Use Signal use | Close Signal close Load Signal load |
| Attack Signal attack | Lock Signal lock Sound Signal sound |
| Vehicle Signal vehicle | Unlock Signal unlock Music Signal music |
| Raycast Signal raycast | Switch Signal switch Effect Signal effect |
| Damage Signal damage | Trigger Signal trigger Animation Signal animation |
| Heal Signal heal | Activate Signal activate Ability Signal ability |
| Death Signal death | Deactivate Signal deactivate Mana Signal mana |
| Spawn Signal spawn | Enter Signal enter Health Signal health |
| Respawn Signal respawn | Exit Signal exit Inventory Signal inventory |
| Pickup Signal pickup | Alert Signal alert Dialogue Signal dialogue |
| Drop Signal drop | Aggro Signal aggro Quest Signal quest |
| Equip Signal equip | Target Signal target Player Action Signal player action |
| Unequip Signal unequip | UI Signal ui Player Stats Signal player stats |
| Reload Signal reload | HUD Signal hud Game Signal game |
| Fire Signal fire | Menu Signal menu Stamina Signal stamina |
| Ammo Signal ammo | Score Signal score Skillpoints Signal skillpoints |


| Signal node | Name | Signal node | Name | Signal node | Name |
| --- | --- | --- | --- | --- | --- |


| Signal node | Name | Signal node | Name | Signal node | Name |
| --- | --- | --- | --- | --- | --- |
| Weapon Signal | weapon | Objective Signal | objective | Vehicle Exit Signal | vehicle exit |
| Door Signal | door | Checkpoint Signal | checkpoint | Vehicle Enter Signal | vehicle enter |


| Signal and pins | When it is sent |
| --- | --- |
| **Any Signal By Name** ['m', 'Pins: Name'] | Sent for every Send Signal By Name, whatever its Name. |
