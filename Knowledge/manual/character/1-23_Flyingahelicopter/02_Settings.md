# 1.23 Flying a helicopter: Settings
tags: flying, helicopter, character, svfire, manual, cryengine
about: Settings: Group, Rotor, Max Lift, Spool Time, Collective Rate, Start Collective, Torque Effect
status: reference (svfire manual v48)
---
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
