# 6.11 Climbing
tags: climbing, node-reference, svfire, manual, cryengine
about: Climb Point and Climber: every node and signal, with the C++ that runs it.
status: reference (svfire manual v48)
---

# 6.11 Climbing
Climb Point and Climber: every node and signal, with the C++ that runs it.

> **Quick start**
> 1. **Climb Point** goes on its own entity, one per ledge or ladder. Its nodes are Set and Get pairs.
> 2. **Climber** goes on the player. Its nodes grab, move and let go, and its signals report each step.
> 3. In C++: CClimbPointComponent and CClimberComponent in **Components/Climb.h**. Signals: IClimbListener.


> **Tip**
> Can Grab costs one search, so it is fine to call every frame for a "Press E to climb" prompt.


> **Common Mistake**
> Calling Climb Move only on key press. It holds the value until the next call, so send 0 on release or the player keeps climbing.


### It works if…

**It works if…**
- Try Grab gives Grabbed true when the Climber's Debug Draw says (in reach).
- Get Climb State reads Hanging while hanging, and None once on top.

*Every setting and node is on the next pages: "6.11 Climbing: in detail".*

## 6.11 Climbing: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node. Every Set node goes back to the Properties value when game mode ends.

### Climber
**C++:** CClimberComponent, in Components/Climb.h. Get it with GetComponent<CClimberComponent>() on the player.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Try Grab** ['m', 'Out: Grabbed'] | Grabs the nearest ledge or ladder in reach. Standing on top near an edge, climbs down onto it. Grabbed is false when nothing is in reach. |
|  |  |
| **Pull Up** ['m', 'Out: Started'] | Pulls up from a ledge, or climbs off the top of a ladder from anywhere on it. Started is false when not hanging or on a ladder, or Allow Climb Over is off. |
|  |  |
| **Drop** ['m', 'Out: Dropped'] | Lets go and falls. Dropped is false when not climbing. |
|  |  |
| **Climb Move** ['m', 'In: Right, Up'] | -1 to 1 each, held until the next call: send the value on key press and 0 on release. Right shimmies, Up and Down climb a ladder. |
|  |  |
| **Can Grab** ['m', 'Out: Can Grab, Climb Point'] | Something is in reach right now. Climb Point is what Try Grab would take. |
|  |  |
| **Is Climbing** ['m', 'Out: Climbing'] | True while hanging, on a ladder, or climbing over or down. |
|  |  |
| **Get Climb State** ['m', 'Out: State'] | None, Hanging, Ladder, Climbing Over or Climbing Down. |
|  |  |
| **Get Climb Point** ['m', 'Out: Climb Point'] | The Climb Point entity being climbed; none when not climbing. |
|  |  |
| **Set / Get Climber Enabled** ['m', 'In / Out: Enabled'] | Off: cannot grab, and drops if climbing. |
|  |  |
| **Set / Get Auto Grab Ledges** ['m', 'In / Out: Auto Grab'] | Grab ledges by itself while in the air. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set / Get Auto Grab On Ground** ['m', 'In / Out: On Ground'] | Auto grab also while standing, facing the ledge. |
|  |  |
| **Set / Get Keyboard Input** ['m', 'In / Out: Keyboard'] | W, A, S, D and Space work while climbing with no graph wiring. |
|  |  |
| **Set / Get Block Action Map** ['m', 'In / Out: Action Map'] | Action map switched off while climbing; empty leaves it alone. Takes effect at the next grab. |
|  |  |
| **Set / Get Grab Distance** ['m', 'In / Out: Metres'] | Reach from the feet to the hang spot. |
|  |  |
| **Set / Get Grab Angle** ['m', 'In / Out: Degrees'] | How far the body may face away from the wall, 0 to 180. |
|  |  |
| **Set / Get Attach Time** ['m', 'In / Out: Seconds'] | Slide onto the hang spot after grabbing. |
|  |  |
| **Set / Get Shimmy Speed** ['m', 'In / Out: Speed'] | Metres per second sideways. |
|  |  |
| **Set / Get Ladder Speed** ['m', 'In / Out: Speed'] | Metres per second up and down a ladder. |
|  |  |
| **Set / Get Climb Over Time** ['m', 'In / Out: Seconds'] | Seconds to pull up. |
|  |  |
| **Set / Get Climb Down Time** ['m', 'In / Out: Seconds'] | Seconds to climb down over the edge. |
|  |  |
| **Set / Get Up Climbs Over** ['m', 'In / Out: Up Climbs Over'] | Climb Move Up pulls up, or climbs off the top. |
|  |  |
| **Set / Get Down Exits Ladder** ['m', 'In / Out: Down Exits Ladder'] | Climb Move Down at the foot of a ladder steps off. |
|  |  |
| **Set / Get Regrab Delay** ['m', 'In / Out: Seconds'] | Seconds after letting go before grabbing again. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set / Get Freeze Mouse Yaw** ['m', 'In / Out: Freeze'] | Mouse cannot turn the body while climbing; takes effect at once. |
|  |  |
| **Set / Get Keep Collider** ['m', 'In / Out: Keep Collider'] | Keep the capsule while climbing; takes effect at the next grab. |
|  |  |
| **Set / Get Climber Debug Draw** ['m', 'In / Out: Debug Draw'] | Climb state on screen. |
|  |  |


### Climber signals
Sent to the player's graph, then to C++ listeners: derive from IClimbListener and call ClimbSignals::AddListener(this), or AddListener(this, playerId) for one climber.

| Signal and pins | When it is sent, and the IClimbListener call |
| --- | --- |
| **Ledge Grabbed** ['m', 'Climb Point'] | Now hanging from a ledge. Play the hang animation. |
|  |  |
| **Ladder Entered** ['m', 'Climb Point'] | Now on a ladder. Play the ladder idle. |
|  |  |
| **Pull Up Started** ['m', 'Climb Point, From Ladder'] | Climbing over has started; it takes Climb Over Time. From Ladder is true off the top of a ladder. |
|  |  |
| **Pull Up Done** ['m', 'Climb Point'] | Standing on top; physics and normal movement are back. |
|  |  |
| **Climb Down Started** ['m', 'Climb Point, To Ladder'] | Climbing down over the edge from on top; takes Climb Down Time, then Ledge Grabbed or Ladder Entered. |
|  |  |
| **Ladder Exited** ['m', 'Climb Point'] | Stepped off the foot of a ladder; physics and normal movement are back. |
|  |  |
| **Climb Dropped** ['m', 'Climb Point'] | Let go: Drop, Space or S, or the Climb Point was turned off or removed. Falling with physics back on. |
|  |  |


| Signal and pins | When it is sent, and the IClimbListener call |
| --- | --- |
| **Climb Move Changed** ['m', 'Moving, Right, Up'] | Started, stopped or changed direction. Stops at an end even with the key held. Right and Up are -1, 0 or 1. |
|  |  |


### Climb Point
**C++:** CClimbPointComponent, in Components/Climb.h. Get it with GetComponent<CClimbPointComponent>() on the ledge or ladder entity, or with CClimbPointComponent::Find(id).

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set / Get Climb Point Enabled** ['m', 'In / Out: Enabled'] | Off: cannot be grabbed, and anyone on it drops. |
|  |  |
| **Set / Get Climb Mode** ['m', 'In / Out: Climb Mode'] | Ledge or Ladder. |
|  |  |
| **Set / Get Climb Width** ['m', 'In / Out: Width'] | Metres along the edge. |
|  |  |
| **Set / Get Climb Height** ['m', 'In / Out: Height'] | Ladder: how far below the origin the feet can go. |
|  |  |
| **Set / Get Hang Offset** ['m', 'In / Out: Hang Offset'] | Feet position while hanging at the top, local. |
|  |  |
| **Set / Get Climb Over Offset** ['m', 'In / Out: Climb Over Offset'] | Feet position after climbing over, local. |
|  |  |
| **Set / Get Allow Climb Over** ['m', 'In / Out: Allow'] | Can pull up or climb off the top. |
|  |  |
| **Set / Get Allow Climb Down** ['m', 'In / Out: Allow'] | Try Grab from on top climbs down onto it. |
|  |  |
| **Set / Get Climb Point Debug Draw** ['m', 'In / Out: Debug Draw'] | Draw the edge, facing, hang line, ladder and climb over line. |
|  |  |


