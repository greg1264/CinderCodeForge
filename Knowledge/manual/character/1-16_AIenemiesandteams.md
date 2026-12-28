# 1.16 AI enemies and teams
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Put AIs on a side, spawn them from zones, and let them see, wander, call for help and shoot.
status: reference (svfire manual v48)
---

# 1.16 AI enemies and teams
Put AIs on a side, spawn them from zones, and let them see, wander, call for help and shoot.

> **Quick start**
> 1. On the AI entity: **Basic AI Brain**, **Basic AI Navigator**, **Basic AI Action Controller**, **Basic AI** **Weapon**, **Gameplay Team** and **Team Raycast Hit Listener**.
> 2. In Basic AI Weapon, put the gun's class in **Weapon Class**. Each AI spawns its own gun.
> 3. On the gun's **Advanced Weapon**, tick **Team Raycast Hits**.
> 4. Place an **AI Spawn Zone** and pick its **Team**. AIs near it join that side. With AI Class and Count it spawns its own.
> 5. On the player: Gameplay Team **Team 1** and a Team Raycast Hit Listener. Wire **Team Raycast Hit** into the health graph.


> **Tip**
> Tick **Debug Logging** on Basic AI Weapon. Every shot is drawn for a second: green when it reached a Team Raycast Hit Listener, red when it did not.


> **Common Mistake**
> Nobody gets hurt? The target needs a Team Raycast Hit Listener and a Gameplay Team on the other side. Neutral, friendly and no-team hits are refused. With Debug Logging on, the console says why.


### It works if…

**It works if…**
- The console shows **[AI Spawn Zone]** lines: spawned, or claims entity ... for team 2.
- An AI with no target walks about, then chases you when it sees you.
- A hit reaches the player's graph as **Team Raycast Hit**, carrying the gun's Damage.

*Every setting and node is on the next pages: "1.16 AI enemies and teams: in detail".*

## 1.16 AI enemies and teams: in detail
An svfire AI is one entity with a handful of components, each with one job. There is no behaviour tree and no Factions.xml. Most of the setup is ticks and numbers in Properties; the graph only does what is special to that AI, such as losing health.

| Component | What it is for |
| --- | --- |
| Basic AI Brain | Sees and picks the nearest enemy, keeps after it, tells its friends, and walks the area while it has nobody. |
| Basic AI Action Controller | Holds the current action (Idle, Patrol, Chase, Attack and so on) and sends **Basic AI** **Action Changed** when it changes. |
| Basic AI Navigator | Moves the AI where the action says, through the stock AI Navigation Agent and the Character Controller. |
| Basic AI Weapon | Spawns the AI's own gun, aims it, and pulls the trigger while attacking. |
| Gameplay Team | The side: Neutral, Team 1 (player and allies) or Team 2 (enemies). |
| Team Raycast Hit Listener | Takes hits only from the other side, and sends **Team Raycast Hit**. |
| AI Spawn Zone | On an entity of its own, not on the AI. Gives the AIs near it a side, and can spawn a group. |


### Who fights whom
Gameplay Team decides it. Put one on everything that fights or can be shot, the player too.

| When | They are |
| --- | --- |
| Team 1 meets Team 2 | Hostile: they look for, chase and shoot each other. |
| Both on the same team | Friendly: never a target, and hits between them are refused. |
| Either is Neutral, or has no Gameplay Team | Neither: never a target, and takes no team hits. A Neutral AI never looks for anyone. |

An AI with a Basic AI Brain but no Gameplay Team gets one added by the brain, on its **Automatic Team**. A team changed during play goes back when game mode ends.

### AI Spawn Zone
Every copy of an AI in the level is the same Schematyc class, and saving the class overwrites every copy's settings. So the side is not set on the AI. It comes from where the AI is.
Give the zone an entity of its own: **Create Object > Components > AI Utilities > AI Spawn Zone**, or an empty entity with the component added. Its settings are saved with the level, so every zone keeps its own.

| Property | What it does |
| --- | --- |
| Enabled | Claims the AIs near it and spawns its group. Default on. |
| Team | The side this zone's AIs are on. Default Team 2. |
| Claim Radius | AIs within this distance take the zone's Team when the game starts. When several zones reach, the nearest wins. 0 reaches any distance. Default 50. |
| AI Class | Optional: the entity class to spawn here. Empty spawns nothing. |
| Count | How many to spawn, up to 64. 0 spawns none. |
| Spawn Radius | How far from the zone they are spread, in metres. Default 4. |
| Spawn Distance | 0 spawns the group when the game starts. Otherwise when the player first comes this close. |
| Despawn Distance | With Spawn Distance: the group is removed when the player is farther than this, and spawned afresh on return, so dead ones come back. 0 keeps them. |
| Debug Logging | Prints what it spawns and the AIs it claims. Default on. |


| An AI | Takes its team from |
| --- | --- |
| Spawned by a zone | That zone, wherever it has wandered. |
| Placed in the level | The nearest enabled zone whose Claim Radius reaches it. |
| That no zone reaches | Its own Gameplay Team. |
| The brain takes the team on its first update in game mode, before it looks for targets, so the AI's graph and name do not matter. Spawned AIs are named after the zone with _ai_ and a number on the end. Nothing spawns in the first half second of game mode, and leaving game mode removes everything a zone spawned, with their guns. |  |

Figure 1.34. The console with Debug Logging on: a zone claims two placed AIs for team 2, and each AI spawns its own gun.

### Seeing, keeping and calling for help
Every **Search Interval** the brain looks for the nearest enemy it can see. Seeing needs all three of these:

| Check | Set by |
| --- | --- |
| Close enough | Search Radius, in metres. Default 30. |
| In front | View Angle, the width of its view in degrees. Default 120; 0 or 360 sees all round. |
| Nothing in the way | Line Of Sight. Terrain and solid static objects (buildings, rocks, tree trunks) block the view; people and loose objects never do. It looks from Eye Height above its feet to a point 1 m up the target, so a low wall does not hide anyone. |
| Once it has a target it tracks it in any direction. Out of sight, it keeps after it for **Forget After** seconds, so ducking behind a tree for a moment does not end the fight. A target out of sight gives way to one in sight; one in sight gives way only to one under 70% of its distance. A target that stops being hostile is dropped at once. |  |
| When it spots a target itself, it tells the allies on its team within **Alert Radius** that have no target yet. They take the same target and get **Basic AI Alerted**, good for a shout or a turn. Alerted AIs never pass it on, so an alert cannot spread across the map. For other moments, being shot say, use **Alert Basic AI Allies**. |  |


### Walking the area: wander
With no target, the brain walks to random spots within **Wander Radius** of where it stood when the game started, at **Wander Speed**, and stands **Wander Pause** seconds at each. It does this through the Action Controller: **Patrol** to walk there, **Idle** on arrival. So the AI's animation graph needs a walk on Patrol.
Wander only starts from Idle, so a Search or any other action a graph sets is left alone. It needs **Automatically Command Actions** on, and waits for the AI's gun. A spot it never starts moving to is given up after 3 seconds, any walk after 30. Wander Radius 0 stands still.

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


### Its own gun: Basic AI Weapon
Every AI of a class shares one graph, so a gun found by name could only ever be held by one of them. With **Weapon Class** set, each AI spawns its own copy when the game starts and holds it in **Weapon Joint**, using the gun's own Weapon Attachment offsets. The copy is named after the AI with _weapon on the end. The AI waits for it before it looks for targets or wanders. **Get Basic AI Weapon** gives the gun's entity.

| Property | What it does |
| --- | --- |
| Enabled | Fires the held weapon while attacking. |
| Attack Range | Furthest it opens fire from, in metres. Default 25. |
| Auto Attack | Switches Chase to Attack inside Attack Range, and back to Chase 2 m beyond it. Off: drive Attack from a graph. Default on. |
| Accuracy | Fraction of shots aimed true: 1 is perfect, 0.5 is half. Default 0.6. |
| Miss Spread | Degrees a missed shot is thrown off by, so the player sees near misses. Default 7. |
| Aim Height Offset | Aims this far above the target's origin, at the chest. Default 1.1. |
| Muzzle Height | Height above the AI's origin its shots start from. Default 1.4. |
| Trigger Pulse | Seconds between trigger pulls; semi automatic guns need it. 0 holds the trigger down. Default 0.35. |
| Reload When Empty | Reloads by itself when the clip runs dry. Default on. |
| Debug Logging | Prints aim and fire decisions, and draws every Team Raycast Hits shot. Default off. |
| Weapon Class | The gun's entity class. Each AI spawns its own. Empty: attach a gun from a graph instead. |
| Weapon Joint | Skeleton joint the gun is held in. Default mixamorig:RightHand. |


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


### When the player dies
**Input::Set Player Input Enabled** switches an action map off and back on, the way an open menu does. Give it **inputbindings** and false at death, true at respawn. Movement, other bound keys and Player Abilities keys stop, and mouse look pauses. A respawn menu opened on the death cam still works: the map stays off until the menu has closed and input is set back on, in either order. Leaving game mode puts it back.

### From code

| In the graph | In C++ |
| --- | --- |
| Spawn AI Group | pZone->SpawnAIGroup(), on CAISpawnZoneComponent in Components/AISpawnZone.h |
| Alert Basic AI Allies | pBrain->AlertAllies(), on CBasicAIBrainComponent |
| Get Basic AI Weapon | pAIWeapon->GetAiWeaponEntity(), on CBasicAIWeaponComponent |
| Gameplay Teams::Set Entity Team | Nodes::GameplayTeams::SetEntityTeam(id, EGameplayTeam::Team1) |
| Input::Set Player Input Enabled | Nodes::Input::SetPlayerInputEnabled("inputbindings", false) |
| Every node and signal here, with its full C++ call, is in chapter 6.5, and the global ones in 6.1. |  |


