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

## 4.4 Signals by name: in detail
A class signal cannot cross entities, and wiring entity IDs about to reach another graph gets fragile quickly. Signals by name are the way round it: one global signal per name. The sender types the name; every graph that added the receiver for that name hears it. Each receiver is its own node, labelled with its name, so a graph says what it answers.
There are 51 names. They ignore case, spaces and underscores: **player action**, **PlayerAction** and **player_action** are the same.

| Name typed | Name typed | Name typed |
| --- | --- | --- |
| interact | use | attack |
| vehicle | raycast | damage |
| heal | death | spawn |
| respawn | pickup | drop |
| equip | unequip | reload |
| fire | ammo | weapon |
| door | open | close |
| lock | unlock | switch |
| trigger | activate | deactivate |
| enter | exit | alert |
| aggro | target | ui |
| hud | menu | score |
| objective | checkpoint | save |
| load | sound | music |
| effect | animation | ability |
| mana | health | inventory |
| dialogue | quest | player action |
| Each receiver is the name with Signal after it: vehicle is **Vehicle Signal**, ui is **UI Signal**, player action is **Player Action Signal**. **Any Signal By Name** fires for every one, with the Name on a pin, for a graph that works the name out at run time. |  |  |


### Who hears it

| Send node (Named Signals) | Who hears it | Type pin on the receiver |
| --- | --- | --- |
| Send Signal By Name | Every entity | The Type given |
| Send Signal By Name To Type | Entities whose Entity Type (chapter 4.13) matches Type | The Type given |
| Send Signal By Name To Entity | Target only, e.g. the Entity Id a raycast hit | Target's own Types |
| Every send node and every receiver carries the same values: Type, Integer, Number, Text, Text 2, Text 3, Text 4, Entity, Bool and Vector. Whatever the sender did not fill in arrives empty or 0. |  |  |


### Timing
• Delivery is immediate, except to an entity whose graph is running right now: there it waits until that run
ends. • A graph that answers a signal by sending the same one again would loop forever. One chain of sends is capped at 1000 and the rest are dropped with a console warning, so this shows up as a warning rather than a hang. • A receiver's pins only hold values in the run that signal started. Read from another signal's graph, they are empty; send the value along instead, in Text 2 for example (chapter 4.14).

### Adding a name
The list is SIGNAL_BY_NAME_LIST in Components/NamedSignals.cpp. Add a line at the end with a new GUID; the label is what the node shows, the name is what is typed into Name. Or let Signal Map do it: **New signal...** adds the line and keeps a backup (chapter 5.12). Then rebuild Game.dll.

```cpp
X(PlayerAction, "Player Action", "player action",
  "{NEW-GUID}"_cry_guid)
```
Avoid changing a GUID in that list once a graph uses its receiver, and never reuse one. The graph finds the receiver by its GUID, not by its name. If one has to change, right-click the project's .cryproject file and run Generate/repair metadata.

### Channels on a component: Named Signal Receiver
The other way to do it. Add **Named Signal Receiver** (Logic Utilities) and type a **Channel**, or several: interact,damage. Its **Named Signal Received** fires for anything sent on one of those channels with **Send** **Named Signal**, **... To Type** or **... To Entity**, and its Channel pin says which. Any name works, but every entity that listens needs the component; Set Channel and Get Channel change and read it.

### Why the pins cannot be picked per node
A Schematyc signal made in the Script Browser lets you choose its inputs and their types. Nodes from Game.dll cannot do that: their pins come from the C++ function and are always all shown. Only the engine's own nodes, such as Switch and Send Signal, have editable pins, and those are registered inside the engine's Schematyc module where a plugin cannot add to them. That is why every signal by name carries the same full set.

## 4.4 Signals by name: the nodes
Fill only the pins the listener reads. Unfilled pins arrive empty or 0.

