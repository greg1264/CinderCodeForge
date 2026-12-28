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

## 6.8 Doors, range and types: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node.

### Door
**C++:** CDoorComponent, in Components/Door.h. Get it with GetComponent<CDoorComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Open Door** ['m', 'Out: Done'] | Opens the door. Done is false when it is Locked. |
|  |  |
| **Close Door** ['m', 'Out: Done'] | Closes the door. Done is false when it is Locked. |
|  |  |
| **Toggle Door** ['m', 'Out: Done'] | Opens it if closed, closes it if open, as the raycast does. Done is false when it is Locked. |
|  |  |
| **Set Door Locked** ['m', 'In: Locked'] | Locked: the raycast and Open, Close and Toggle do nothing but send Locked Door Tried. Back to the Locked property when game mode ends. |
|  |  |
| **Is Door Open** ['m', 'Out: Open'] | True when it is open or opening. |
|  |  |
| **Is Door Locked** ['m', 'Out: Locked'] | True when it is Locked. |
|  |  |
| **Set Door Listen To Raycast** ['m', 'In: Listen'] | Off: the raycast is ignored and Door Raycast stops. Back to the Properties value when game mode ends. |
|  |  |
| **Set Door Auto Toggle** ['m', 'In: Auto Toggle'] | Off: the raycast only sends Door Raycast and the graph decides. Back to the Properties value when game mode ends. |
|  |  |
| **Set Door Keys** ['m', 'In: Keys'] | Keys on Text 2 that use the door, e.g. use or use,e; empty is any key. Back to the Properties value when game mode ends. |
|  |  |
| **Set Door Use Range** ['m', 'In: Use Range'] | Metres Range Target must be within; 0 is any distance. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Door Use Range** ['m', 'Out: Use Range'] | Current Use Range. |
|  |  |
| **Set Door Range Target** ['m', 'In: Range Target'] | Who must be within Use Range, by name; @player means the Local Player. Back to the Properties value when game mode ends. |
|  |  |
| **Is In Door Use Range** ['m', 'Out: In Range, Distance'] | True if Range Target is within Use Range right now. Distance is to the nearest point of the door; -1 when there is no Range Target. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Door Raycast** ['m', 'Pins: Key, Key Matches, In Range,'] ['m', 'Distance'] | The player's raycast named this door, whatever the key or distance. With Auto Toggle off, decide here whether to Toggle Door. |
| **Door Opening** ['m', 'No pins'] | The door started to open. |
| **Door Opened** ['m', 'No pins'] | The door is fully open. |
| **Door Closing** ['m', 'No pins'] | The door started to close. |
| **Door Closed** ['m', 'No pins'] | The door is fully closed. |
| **Locked Door Tried** ['m', 'No pins'] | The raycast or a graph tried to open or close it while it is Locked. Show \"Locked\" or play a rattle here. |


### In Range
**C++:** CInRangeComponent, in Components/InRange.h. Get it with GetComponent<CInRangeComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is In Range** ['m', 'Out: In Range'] | True if the target is within Range right now (and in sight, when Line Of Sight is ticked). |
|  |  |
| **Get Distance To Target** ['m', 'Out: Distance'] | Metres to the target right now; -1 when there is no such entity. |
|  |  |
| **Get Range Target** ['m', 'Out: Target'] | The entity Target Name finds right now. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Range** ['m', 'In: Range'] | Metres within which the target counts as in range. Back to the Properties value when game mode ends. |
|  |  |
| **Get Range** ['m', 'Out: Range'] | Current Range. |
|  |  |
| **Set Range Target** ['m', 'In: Target Name'] | Watch another entity, by name; @player means the Local Player. Back to the Properties value when game mode ends. |
|  |  |
| **Set Max Look Angle** ['m', 'In: Max Look Angle'] | Degrees the target must be looking within; 0 is off. Back to the Properties value when game mode ends. |
|  |  |
| **Get Max Look Angle** ['m', 'Out: Max Look Angle'] | Current Max Look Angle. |
|  |  |
| **Set In Range Enabled** ['m', 'In: Enabled'] | Off stops checks and signals. On starts fresh, so a target already in range fires Entered Range. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Entered Range** ['m', 'Pins: Target, Distance'] | The target came within Range (and into sight, when Line Of Sight is ticked). |
| **Left Range** ['m', 'Pins: Target, Distance'] | The target went out of Range, out of sight, or was removed. |


### Entity Type
**C++:** CEntityTypeComponent, in Components/EntityType.h. Get it with GetComponent<CEntityTypeComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Has Type** ['m', 'In: Type'] ['m', 'Out: Has Type'] | True if this entity's Types has the name, or any of several separated by commas. |
|  |  |
| **Get Entity Types** ['m', 'Out: Types'] | This entity's Types, as typed. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Entity Types** ['m', 'In: Types'] | Changes this entity's Types, e.g. a wreck stops being a vehicle. Back to the Properties value when game mode ends. |
|  |  |


### Persistent State
**C++:** CPersistentStateComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CPersistentStateComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Persistent State** ['m', 'In: State'] | Sets the state label that Save Dynamic World stores for this entity. |
|  |  |
| **Get Persistent State** ['m', 'Out: State'] | Returns this entity's current persistent state label. |
|  |  |
| **Save Entity State** ['m', 'In: Save Name, State'] ['m', 'Out: Success'] | Writes this entity's explicit state label to a named entity-state save file. |
|  |  |
| **Load Entity State** ['m', 'In: Save Name'] ['m', 'Out: State'] | Loads this entity's state label from a named entity-state save file. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Persistent State Restored** ['m', 'Pins: State'] | Sent after a dynamic-world load restores this entity's persistent state label. |


### Game Token Listener
**C++:** CGameTokenListenerComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CGameTokenListenerComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Watched Token** ['m', 'In: Token Name'] | Changes which GameToken this component watches; empty watches all tokens. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Game Token Changed** ['m', 'Pins: Token Name, Exists, As Float, As Int,'] ['m', 'As Bool, As String'] | Sent when the watched CRYENGINE GameToken changes. |


### Game Events
**C++:** CGameEventsComponent, in Components/GameEvents.h. It has no nodes; its signals tell the graph what happened.

| Signal and pins | When it is sent |
| --- | --- |
| **Game Started** ['m', 'No pins'] | Once per run of the game: the first time gameplay starts after launch (each game-mode run in Sandbox). |
| **Level Loaded** ['m', 'Pins: Level Name'] | The level has finished loading. |
| **Level Started** ['m', 'Pins: Level Name, First Level'] | Gameplay has started on this level; sent on every level. |


