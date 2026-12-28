# 1.23 Flying a helicopter: Nodes
tags: flying, helicopter, character, svfire, manual, cryengine
about: Nodes: Node and pins, Enter Helicopter, Exit Helicopter, **Is Occupied** ['m', 'Out: Occupied'], Get Airspeed / Height / Vertical Speed, Set / Get Collective, Get Rotor Speed
status: reference (svfire manual v48)
---
### Nodes

| Node and pins | What it does |
| --- | --- |
| **Enter Helicopter** ['m', 'In: Passenger. Out: Got In'] | Puts the passenger in and takes the controls. Empty uses Passenger Name, or the client entity. |
| **Exit Helicopter** ['m', 'Out: Got Out'] | Lets go and puts the passenger down beside it; the rotor spools down. |
| **Is Occupied** ['m', 'Out: Occupied'] | True while somebody is in it. |
| **Get Airspeed / Height / Vertical Speed** ['m', 'Out: value'] | km/h; metres above ground (200 when none found); climb + or sink -in m/s. |
| **Set / Get Collective** ['m', 'Collective'] | The lever 0 to 1 (Height Hold blends over it); Get is what the rotor really gets. |
| **Get Rotor Speed** ['m', 'Out: Rotor Speed'] | 0 stopped to 1 full: good for engine sound pitch. |
| **Is Landed** ['m', 'Out: Landed'] | Sitting on the ground, barely moving up or down. |
| **Set / Is Engine On** ['m', 'Engine On'] | Starts or cuts the engine; the rotor spools over Spool Time. |
