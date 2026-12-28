# 6.8 Doors, range and types: Game Token Listener, Game Events
tags: doors, range, and, types, node-reference, svfire, manual, cryengine
about: C++: CGameTokenListenerComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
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
