# 1.25 Mud Zone: Signals
tags: mud, zone, character, svfire, manual, cryengine
about: From C++: CMudZoneComponent in Components/MudZone.h (Set / Get for every group, put back when game mode ends).
status: reference (svfire manual v48)
---
### Signals

| Signal and pins | When |
| --- | --- |
| **Mud Entered** ['m', 'Entity, Kind'] | Something stepped or drove in (Kind: Character, Vehicle, Object). |
| **Mud Left** ['m', 'Entity, Kind'] | It went out or was removed. |
| **Mud Wear Changed** ['m', 'Tile, Level, Position'] | A tile switched its look: 0 smooth, 1 rutted, 2 churned. |

From C++: **CMudZoneComponent** in Components/MudZone.h (Set / Get for every group, put back when game mode ends). **IMudZoneListener** with MudZoneSignals::AddListener hears the three signals. MudZones::IsInMud, GetSinkDepth, GetSlow, GetSpeedScale, GetWheelMud and GetZoneOf answer for any entity; the Basic AI Navigator already asks GetSpeedScale.
