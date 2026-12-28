# 6.6 Vehicles: Vehicles: Heli Driver
tags: vehicles, node-reference, svfire, manual, cryengine
about: The helicopter's nodes and signals.
status: reference (svfire manual v48)
---
## 6.6 Vehicles: Heli Driver
The helicopter's nodes and signals. The chapter with its settings is 1.23.

| Node and pins | What it does |
| --- | --- |
| **Enter Helicopter** ['m', 'In: Passenger. Out: Got In'] | Puts the passenger in and takes the controls. Empty uses Passenger Name, or the client entity. |
| **Exit Helicopter** ['m', 'Out: Got Out'] | Lets go and puts the passenger down beside it. |
| **Is Occupied** ['m', 'Out: Occupied'] | True while somebody is in it. |
| **Get Airspeed / Height / Vertical Speed** ['m', 'Out: value'] | km/h; metres above ground; climb or sink in m/s. |
| **Set / Get Collective** ['m', 'Collective'] | Lever 0 to 1; Get is what the rotor really gets, Assist included. |
| **Get Rotor Speed** ['m', 'Out: Rotor Speed'] | 0 stopped to 1 full. |
| **Is Landed** ['m', 'Out: Landed'] | Sitting on the ground. |
| **Set / Is Engine On** ['m', 'Engine On'] | Starts or cuts the engine. |
