# 1.26 Time of Day
tags: time, day, character, svfire, manual, cryengine
about: Time of Day: the level's clock in Schematyc. Hour, speed and pause, day and night signals, and presets that blend into each other.
status: reference (svfire manual v48)
---

# 1.26 Time of Day
Time of Day: the level's clock in Schematyc. Hour, speed and pause, day and night signals, and presets that blend into each other.

> **Quick start**
> 1. Empty entity, add **Time of Day** (Game > Environment). One per level.
> 2. **Start Hour** 8, **Day Length** 24 (real minutes for a whole day).
> 3. Ctrl+G: the sun moves.
> 4. In its graph: **Day Started** / **Night Started** switch lights on and off.
> 5. **Set Preset** with a level preset name and **Blend Seconds** 5 changes the look smoothly.


> **Tip**
> Start Hour -1 and Day Length -1 keep the level's own values from the Environment Editor. Day Length 0 = the clock stands still.


> **Common Mistake**
> Set Preset gives Found false: the preset has to be listed in the level (Environment Editor), or give the path of an .env file. The warning lists the level's presets.


### It works if…

**It works if…**
- The log says [Time of Day] <entity>: clock running, hour, day length, preset.
- Hour Changed fires once for every whole hour.
- After game mode the Environment Editor shows the level's hour and preset again.

*Every setting and node is on the next page: "1.26 Time of Day: in detail".*

## 1.26 Time of Day: in detail
In game mode the component runs the clock itself (the engine's own speed is set to 0) and wraps at midnight like the engine does. The engine has no preset blending, so the component blends every value itself; sun, moon and sky constants switch at once. Game mode end puts the level's hour, speed and preset back.

| Setting | Default | What it does |
| --- | --- | --- |
| **Start Hour** | -1 | Hour at game start, 0 to 24. -1 = the level's. |
| **Day Length** | -1 | Real minutes for 24 hours. 0 = still, -1 = the level's speed. |
| **Start Paused** | off | The clock waits for Set Paused off. |
| **Sunrise / Sunset Hour** | 6 / 18 | Where Is Day and the day / night signals switch. |
| **Start Preset** | empty | Short name or path. Empty = the level's preset. |
| **Preset Blend Time** | 5 s | Used when Set Preset gets Blend Seconds -1. |


### Nodes and signals

| Node / signal and pins | What it does |
| --- | --- |
| **Set / Get Time** ['m', 'Hour 0 to 24 (12.5 = half past twelve)'] | Jumps the clock; Hour Changed fires for the jump. |
| **Set / Is Paused, Set / Get Day Length, Is Day** ['m', 'Paused; Minutes; Day'] | Stop and start the clock, change its speed, ask if it is day. |
| **Set Preset** ['m', 'In: Name, Blend Seconds. Out: Found'] | 0 = at once, -1 = Preset Blend Time. |
| **Get Preset, Get Preset Count, Get Preset** **Name** ['m', 'Index -> Name'] | The level's preset list. |
| **Hour Changed (signal)** ['m', 'Hour'] | Once per whole hour passed, both ways. |
| **Day Started / Night Started (signals)** | On the switch, and once at game start. |
| **Preset Changed / Preset Blend Finished** ['m', 'Preset'] | Start and end of a preset change. |

From C++: **CTimeOfDayComponent** in Components/TimeOfDayComponent.h (Set / Get for every setting, IsBlending, IsRunningClock). **ITimeOfDayComponentListener** with TimeOfDaySignals::AddListener hears the five signals.

