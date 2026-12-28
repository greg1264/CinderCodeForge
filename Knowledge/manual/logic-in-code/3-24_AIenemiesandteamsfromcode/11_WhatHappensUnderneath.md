# 3.24 AI enemies and teams from code: What happens underneath
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: What happens underneath: Part, Sides, Zone teams, Spawning, First search, Sight, Its gun
status: reference (svfire manual v48)
---
### What happens underneath

| Part | What it does |
| --- | --- |
| Sides | Compare: Neutral on either side gives Neutral, the same team Friendly, Team 1 against Team 2 Hostile. SetTeam in game mode remembers the Properties value, and Reset puts it back. |
| Zone teams | Each zone adds itself to one list when it initializes. On its first update in game mode the brain calls FindTeamFor: the zone that spawned it first, else the nearest enabled zone whose Claim Radius reaches it. |
| Spawning | One SpawnEntity per AI, flagged ENTITY_FLAG_NO_SAVE and named zone_ai_N, spread round a circle with a little jitter and dropped onto terrain or a static object by a ray from 5 m up. The zone sets the team once the AI's Gameplay Team exists (up to 5 updates), then sends AI Spawned. |
| First search | 0.5 s into game mode, then every Search Interval (0.05 s at least). An AI with a Weapon Class waits for its gun, checking every 0.1 s. |
| Sight | From Eye Height to 1 m above the target's feet. One ray against terrain and static objects only (ent_terrain \| ent_static), skipping both bodies. |
| Its gun | After 0.75 s the Weapon Class is spawned as <AI name>_weapon and attached to Weapon Joint by its own Weapon Attachment, tried every 0.25 s and given up after 20 tries. A class with no Weapon Attachment gets a plain one after 4. |
| Shots | With Team Raycast Hits, each shot casts one ray up to Range, skipping the gun and its holder (up to 4 passes past the holder's own bodies), and calls ReceiveRaycastHit with the holder's id. |
| C++ signals | Each component sends its signal to the graph, then to AISignals: every listener added with no entity, or with this one. The same listener added twice with the same entity is kept once. |
| Files | GameTokenSchematyc.h/.cpp: Gameplay Team, the listener, the Basic AI components and AISignals. Components/AISpawnZone.h/.cpp: the zone, built on its own (NoUberFile). Components/InputNodes.cpp: Input. Components/GlobalNodes.h: the global C++ calls. |
