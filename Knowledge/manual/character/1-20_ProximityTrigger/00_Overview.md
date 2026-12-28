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
