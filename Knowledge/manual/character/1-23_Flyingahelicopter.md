# 1.23 Flying a helicopter
tags: flying, helicopter, character, svfire, manual, cryengine
about: Heli Driver: a helicopter from 0 (bare sim) to 1 (arcade), with its own keys, chase camera and spinning rotors.
status: reference (svfire manual v48)
---

# 1.23 Flying a helicopter
Heli Driver: a helicopter from 0 (bare sim) to 1 (arcade), with its own keys, chase camera and spinning rotors.

> **Quick start**
> 1. Entity: **Mesh** (mass about 1500), **Rigidbody**, **Camera** with Active off, **Heli Driver**.
> 2. Set the rotor models and offsets, or keep the sample_heli ones.
> 3. Walk up to it and press the **Enter Action** key (enterplane). Or call **Enter Helicopter** from a graph.
> 4. Collective up/down climbs and sinks; pitch and roll tilt it; yaw keys are the pedals.
> 5. Land, then press the **Exit Action** key (exitplane).


> **Tip**
> Start with **Assist Strength** 0.7. It holds height, levels out and stops drifting when you let go. Lower it bit by bit for more sim.


> **Common Mistake**
> It won't lift off: hovering needs Max Lift above mass x 9.81. The default 25000 N fits about 1500 kg.


### It works if…

**It works if…**
- The rotors spin up after you get in.
- Letting go of every key holds it in a steady hover.
- Is Landed is true when it sits on its skids.

*Every setting and node is on the next pages: "1.23 Flying a helicopter: in detail".*

## 1.23 Flying a helicopter: in detail
Lift = up x collective x Max Lift x rotor speed squared, plus ground effect near the ground. The rotor spools up over Spool Time after getting in. On top of that sim, the **Assist** group flies part of it for you, scaled by Assist Strength.

### Settings

| Group | Settings (defaults) |
| --- | --- |
| Rotor | **Max Lift** 25000 N, **Spool Time** 4 s, **Collective Rate** 0.5, **Start Collective** 0, **Torque Effect** 0.3, **Ground Effect** 0.15 up to **Ground Effect Height** 6 m. |
| Controls | **Pitch / Roll / Yaw Power** 2 / 2.5 / 1.5, **Control Rate** 5, **Angular Damping** 3, **Drag** 3 (sets top speed). |
| Assist | **Assist Strength** 0.7 (0 sim, 1 arcade). **Height Hold** 1 with **Max Climb Rate** 6 m/s; **Attitude Hold** 1 with **Max Tilt** 25 and **Auto Level** 3; **Yaw Hold** 1 with **Max Yaw Rate** 60; **Hover Brake** 0.5; **Turn** **Coordination** 0.5; **Max Rotation Rate** 90. |
| Rotors | **Main / Tail Rotor Model**, **Offset** and **Spin** (1440 and 2880 degrees per second). Spawned as child entities in game only. |
| Engine | **Engine On Enter** on (off: press the Engine Action key), **Fly On Start**, **Landed Height** 0.3 m (origin at the bottom of the skids). |
| Keys | **Heli Action Map** planebindings (turned on while flying), **Player Action Map** inputbindings (off while flying), pitchup, pitchdown, rollleft, rollright, yawleft, yawright, throttleup / throttledown (collective), enterplane, exitplane, **Engine Action** heliengine. |
| Getting in and out | **Passenger Name**, **Enter Distance** 5 m, **Exit Offset** -2.5, 0, 0, **Allow Exit In Air** on (jump out and fall). |
| Camera | **Camera Distance** 14, **Height** 5, **Look Height** 1.5, **Follow Speed** 4. **Show Debug** draws speed, height, lift and controls. |


> **Common Mistake**
> The engine key does nothing: heliengine isn't in your planebindings action map yet. Add it, or leave Engine On Enter on.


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


### Signals

| Signal and pins | When |
| --- | --- |
| **Heli Entered** ['m', 'Passenger'] | Someone got in. |
| **Heli Exited** ['m', 'Passenger'] | They got out. |
| **Heli Landed Changed** ['m', 'Landed'] | It touched down or lifted off. |

From C++: **CHeliDriverComponent** in Components/HeliDriver.h (EnterHeli, ExitHeli, GetAirspeed ... and Set / Get for every setting, put back when game mode ends). **IHeliListener** with HeliSignals::AddListener hears the three signals. The Vehicles global nodes (chapter 1.12) find a Heli Driver too.

