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
