# 1.21 AI that commits: Utility and Retreat: Settings
tags: that, commits, utility, and, retreat, character, svfire, manual, cryengine
about: Settings: Property, Enabled, Property, Think Interval, Aggression, Ally Courage, Ally Radius
status: reference (svfire manual v48)
---
### Settings

| Property | What it does |
| --- | --- |
| Enabled | Decide by score. Off: the Brain and Weapon decide as before. Default on. |


| Property | What it does |
| --- | --- |
| Think Interval | Seconds between decisions. Default 0.2. |
| Aggression | 0 to 1. High pushes in and keeps attacking; low hangs back. Default 0.6. |
| Ally Courage | 0 to 1 extra courage with allies near. Default 0.3. |
| Ally Radius | Metres. Default 12. |
| Retreat Below Health | 0 to 1 of max health. Below this it wants to fall back. 0 never retreats. Default 0.3. |
| Retreat Distance | Metres from the target it falls back to. Default 12. |
| Ammo Weight | 0 to 1. How much an empty or reloading gun lowers Attack. Default 0.6. |
| Current Action Bonus | Lead given to the action it is doing. Default 0.1. |
| Debug Logging | Print the scores whenever the choice changes. |
