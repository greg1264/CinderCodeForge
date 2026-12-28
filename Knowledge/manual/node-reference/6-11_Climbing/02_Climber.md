# 6.11 Climbing: Climber
tags: climbing, node-reference, svfire, manual, cryengine
about: C++: CClimberComponent, in Components/Climb.h.
status: reference (svfire manual v48)
---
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
