# 1.16 AI enemies and teams: Basic AI Brain settings
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Basic AI Brain settings: Property, Enabled, Automatic Team, Search Radius, Search Interval, Automatically Command Actions, Chase Speed
status: reference (svfire manual v48)
---
### Basic AI Brain settings

| Property | What it does |
| --- | --- |
| Enabled | Searches for enemies. Set Basic AI Enabled switches it off for one play session, at death say. |
| Automatic Team | The team it gets when the entity has no Gameplay Team. Default Team 2. |
| Search Radius | How far it can see, in metres. Default 30. |
| Search Interval | Seconds between searches. Default 0.25. |
| Automatically Command Actions | Sends Chase and Idle to the Action Controller by itself when a target is found or lost. Wander needs it. Default on. |
| Chase Speed | Speed sent with Chase. Default 3.5. |
| Debug Logging | Prints targets found and lost, and alerts. Default on. |


| Property | What it does |
| --- | --- |
| View Angle | Width of its view in degrees, for spotting a new target. Default 120. |
| Line Of Sight | Terrain and solid static objects block its view. Off sees through everything. Default on. |
| Eye Height | Height above its feet it looks from, in metres. Default 1.6. |
| Forget After | Seconds it keeps after a target it can no longer see. Default 5. |
| Alert Radius | Allies on its team this close are told about a target it spots. 0 alerts nobody. Default 20. |
| Wander Radius | Walks to random spots this far from its start while it has no target. 0 stands still. Default 20. |
| Wander Speed | Walking speed while wandering. Default 1.5. |
| Wander Pause | Seconds it stands at each spot. Default 3. |
