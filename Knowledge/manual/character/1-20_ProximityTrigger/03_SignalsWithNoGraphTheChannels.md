# 1.20 Proximity Trigger: Signals, With no graph: the channels
tags: proximity, trigger, character, svfire, manual, cryengine
about: Enter Channel and Leave Channel send a Named Signal, so anything with a Named Signal Receiver on that channel reacts: a door, a light, an AI spawn.
status: reference (svfire manual v48)
---
### Signals

| Signal and pins | When |
| --- | --- |
| **Entered** ['m', 'Entity, Count'] | Something came in. Count = how many are inside now. |
| **Left** ['m', 'Entity, Count'] | Something went out, or was removed. The entity may no longer exist. |
| **Occupied** ['m', 'Entity'] | The first one came in: it was empty and now is not. |
| **Emptied** ['m', 'Entity'] | The last one went out: it is empty again. |


### With no graph: the channels
Enter Channel and Leave Channel send a Named Signal, so anything with a Named Signal Receiver on that channel reacts: a door, a light, an AI spawn. The signal carries:

| Pin | Holds |
| --- | --- |
| Entity | Who came in or went out. |
| Integer | How many are inside now. |
| Bool | True on enter, false on leave. |
| Text | The trigger entity's name, so one receiver can tell triggers apart. |
| Text 2 | entered or left. |
| Vector | Where the entity is. |
