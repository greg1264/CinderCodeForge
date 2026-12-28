# 3.26 Every setting from code: When a change shows, Elsewhere
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Climber and Climb Point have their Set and Get in chapter 3.25.
status: reference (svfire manual v48)
---
### When a change shows

| When | Settings |
| --- | --- |
| Next frame or next check | Most of them: Aim Zoom, Door movement, Debug Log, In Range, Interactive Models (next raycast hit). |
| Next time it is used | Simple UI Menu look and input block (next open), Timed Particle (next Play Particle), AI Spawn Zone spawn settings (next spawn), Simple Audio Sounds File (next play). |
| Only when the game starts | Door Start Open and Locked, In Range Enabled, Character Select Start Character and Load Saved, Skill Points Skills, Start Points and Load Saved, Simple UI Menu Open On Start, Simple Audio Start Sound. |


### Elsewhere
Climber and Climb Point have their Set and Get in chapter 3.25. The components declared in GameTokenSchematyc.h (Simple HUD, Player Abilities, the weapons, the AI and the vehicles) do not all have a Set and Get for every setting yet; chapter 6 lists the ones they have.
