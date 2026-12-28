# 1.16 AI enemies and teams: Seeing, keeping and calling for help
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Every Search Interval the brain looks for the nearest enemy it can see.
status: reference (svfire manual v48)
---
### Seeing, keeping and calling for help
Every **Search Interval** the brain looks for the nearest enemy it can see. Seeing needs all three of these:

| Check | Set by |
| --- | --- |
| Close enough | Search Radius, in metres. Default 30. |
| In front | View Angle, the width of its view in degrees. Default 120; 0 or 360 sees all round. |
| Nothing in the way | Line Of Sight. Terrain and solid static objects (buildings, rocks, tree trunks) block the view; people and loose objects never do. It looks from Eye Height above its feet to a point 1 m up the target, so a low wall does not hide anyone. |
| Once it has a target it tracks it in any direction. Out of sight, it keeps after it for **Forget After** seconds, so ducking behind a tree for a moment does not end the fight. A target out of sight gives way to one in sight; one in sight gives way only to one under 70% of its distance. A target that stops being hostile is dropped at once. |  |
| When it spots a target itself, it tells the allies on its team within **Alert Radius** that have no target yet. They take the same target and get **Basic AI Alerted**, good for a shout or a turn. Alerted AIs never pass it on, so an alert cannot spread across the map. For other moments, being shot say, use **Alert Basic AI Allies**. |  |
