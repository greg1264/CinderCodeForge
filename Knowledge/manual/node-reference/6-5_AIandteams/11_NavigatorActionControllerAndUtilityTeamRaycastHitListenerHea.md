# 6.5 AI and teams: Navigator, Action Controller and Utility, Team Raycast Hit Listener: headshots
tags: and, teams, node-reference, svfire, manual, cryengine
about: Navigator, Action Controller and Utility, Team Raycast Hit Listener: headshots: Node and pins, Set / Get AI Navigator Look At, Set AI Navigator Resume Margin, Set Basic AI Min Action Time, Set Basic AI Utility Enabled, Node and pins, Is Headshot
status: reference (svfire manual v48)
---
### Navigator, Action Controller and Utility

| Node and pins | What it does |
| --- | --- |
| **Set / Get AI Navigator Look At** ['m', 'Entity'] | Standing still, it keeps turning toward this entity. None stops it. |
| **Set AI Navigator Resume Margin** ['m', 'In: Resume Margin'] | How much further the destination must move before it walks again. |
| **Set Basic AI Min Action Time** ['m', 'In: Min Action Time'] | Seconds an action is kept before anything may switch it. 0 is off. |
| **Set Basic AI Utility Enabled** ['m', 'In: Enabled'] | Off hands the choice back to the Brain and Weapon. |


### Team Raycast Hit Listener: headshots

| Node and pins | What it does |
| --- | --- |
| **Is Headshot** ['m', 'In: Position, Direction. Out: Headshot'] | A shot at Position along Direction passes within Head Radius of the head. Zero Direction: point only. |
| **Get Head Center** ['m', 'Out: Found, Position'] | World position of the head (Head Joint + Head Center Offset). |
