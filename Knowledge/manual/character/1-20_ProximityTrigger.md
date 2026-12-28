# 1.20 Proximity Trigger
tags: proximity, trigger, character, svfire, manual, cryengine
about: A box or sphere that sends a signal when something walks in or out. The Flow Graph proximity trigger as one component. A door can listen wit
status: reference (svfire manual v48)
---

# 1.20 Proximity Trigger
A box or sphere that sends a signal when something walks in or out. The Flow Graph proximity trigger as one component. A door can listen with no graph at all.

> **Quick start**
> 1. Add **Proximity Trigger** (Logic Utilities) to any entity; an empty one is fine.
> 2. Pick **Shape**: Box uses **Size**, Sphere uses **Radius**.
> 3. Say who counts: **Player Only**, **Entity Types** or **Team Filter**.
> 4. In the graph use **Entered** and **Left**, or **Occupied** (first in) and **Emptied** (last out).
> 5. No graph: type a channel in **Enter Channel**. A Named Signal Receiver on that channel hears it.


> **Tip**
> The shape is always drawn yellow in the editor. Tick **Debug Draw** to see it in game too: green while someone is inside, grey while it is off.


> **Common Mistake**
> A box half under the ground. **Offset** is the middle of the shape from the entity's origin; the default 0,0,1 stands a 2 m high box on the ground. Change Offset when you change Size Z.


### It works if…

**It works if…**
- The shape sits where you expect in the editor.
- Walking in fires Entered once; walking out fires Left once.
- Things the filters leave out do nothing.

*Every setting and node is on the next pages: "1.20 Proximity Trigger: in detail".*

## 1.20 Proximity Trigger: in detail
Proximity Trigger checks a few times a second (Check Interval) for entities inside its shape. It finds characters, AI, vehicles and physics props through physics, plus the Local Player always, even riding in a vehicle with physics off. Something is inside when the middle of its bounds is inside the shape. The shape follows the entity's position and rotation; scale is ignored. An entity can have several Proximity Triggers.

### Settings

| Property | What it does |
| --- | --- |
| Shape | Box or Sphere. Default Box. |
| Size | Box: metres, full width (X), depth (Y) and height (Z). Default 4, 4, 2. |
| Radius | Sphere: metres. Default 3. |
| Offset | Middle of the shape from the entity's origin, in its own axes. Default 0, 0, 1. |
| Player Only | Only the Local Player counts. Default off. |
| Entity Types | Only entities (or their parents) with one of these Entity Types, comma separated. Empty: any. |
| Team Filter | Any, Neutral, Team 1 (player and allies) or Team 2 (enemies). Any: no filter. |
| Once | Stops after the first Entered (no Left). Reset Trigger arms it again. |
| Check Interval | Seconds between checks; 0 checks every frame. Default 0.1. |
| Enter Channel, Leave Channel | Also send a Named Signal on this channel. Empty: none. |
| Enabled | Off: no checks and no signals. Default on. |
| Debug Draw | Draw the shape in game: yellow empty, green occupied, grey off. |

All filters that are set must pass. Player Only with a Team Filter of Team 2 lets nothing in.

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


### Nodes

| Node and pins | What it does |
| --- | --- |
| **Is Entity Inside** ['m', 'In: Entity. Out: Inside'] | True if it was inside at the last check. |
| **Get Inside Count** ['m', 'Out: Count'] | How many are inside. |
| **Get Inside Entity** ['m', 'In: Index. Out: Entity'] | 0 = the one inside longest; none when out of range. |
| **Set / Is Trigger Enabled** ['m', 'Enabled'] | Off stops checks. On starts fresh: anyone already inside fires Entered. |
| **Reset Trigger** | Forgets who is inside and turns checks on, also after Once fired. |
| **Set / Get Trigger ...** ['m', 'Shape, Size, Radius, Offset, Player Only,'] ['m', 'Entity Types, Team Filter, Once, Check'] ['m', 'Interval, Enter Channel, Leave Channel,'] ['m', 'Debug Draw'] | One pair per setting. A Set goes back to the Properties value when game mode ends. |

From C++: CProximityTriggerComponent in Components/ProximityTrigger.h has every node as a function and Set / Get for every setting. IProximityTriggerListener with ProximityTriggerSignals::AddListener hears the four signals with no graph (pass a trigger id to hear only that one).

