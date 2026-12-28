# 6.11 Climbing: Climb Point
tags: climbing, node-reference, svfire, manual, cryengine
about: C++: CClimbPointComponent, in Components/Climb.h.
status: reference (svfire manual v48)
---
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
