# 1.16 AI enemies and teams: Shots that land: Team Raycast Hits
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Tick Team Raycast Hits on the gun's Advanced Weapon.
status: reference (svfire manual v48)
---
### Shots that land: Team Raycast Hits
Tick **Team Raycast Hits** on the gun's Advanced Weapon. Each shot then casts one ray, skipping the shooter and its own gun, and hands what it hits to that entity's Team Raycast Hit Listener. The hit counts as coming from the character holding the gun, because the gun itself has no team. Terrain and brushes just stop the shot.
This is for AI guns. The player's gun aims through Screen Raycast instead, and hands its hit over with **Send** **Last Team Raycast Hit** (chapter 6.4). The listener's **Debug Logging** prints every hit it accepts or refuses.

| Team Raycast Hit pin | What it carries |
| --- | --- |
| Attacker Entity | Who shot: the character holding the gun. |
| Attacker Team, Target Team | Both sides. Always Team 1 against Team 2, since other pairs never arrive. |
| Damage | The gun's Damage. |
| Hit Position, Hit Normal | Where the ray hit, and the surface direction there. |
| Hit Distance | How far the shot travelled, in metres. |
| Attacker Team Name, Target Team Name | The same teams as text, Neutral, Team1 or Team2, for a Switch [String]. |
