# 6.5 AI and teams
tags: and, teams, node-reference, svfire, manual, cryengine
about: The Basic AI brain, navigator, action controller and weapon, Gameplay Team and AI Spawn Zone.
status: reference (svfire manual v48)
---

# 6.5 AI and teams
The Basic AI brain, navigator, action controller and weapon, Gameplay Team and AI Spawn Zone.

> **Quick start**
> 1. An AI entity has Basic AI Brain, Basic AI Navigator, Basic AI Action Controller and Basic AI Weapon, plus Gameplay Team.
> 2. Gameplay Team decides who fights whom: Team 1 and Team 2 are hostile to each other, Neutral is neither.
> 3. AI Spawn Zone goes on an entity of its own. The AIs near it, or spawned by it, take its Team.
> 4. In C++: #include "GameTokenSchematyc/GameTokenSchematyc.h", and "Components/AISpawnZone.h" for the zone.
> 5. Get each component from the entity that has it and call the function shown.


> **Tip**
> Accuracy (1 perfect, 0.5 half) and Attack Range are made for difficulty settings.


> **Common Mistake**
> Set Basic AI Target with an entity that is not hostile is refused: Accepted is false. Put the two on different teams first.


### It works if…

**It works if…**
- Is Basic AI Moving and IsMoving() in code agree.
- Basic AI Target Found reaches the graph when the brain finds a hostile.
- AI Spawned reaches the zone's graph once for each AI it spawns.

*Every setting and node is on the next pages: "6.5 AI and teams: in detail".*

## 6.5 AI and teams: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node.

### Basic AI Brain
**C++:** CBasicAIBrainComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAIBrainComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Basic AI Enabled** ['m', 'In: Enabled'] | Turns the brain on or off; off also drops the target. |
|  |  |
| **Is Basic AI Enabled** ['m', 'Out: Enabled'] | True while the brain is on. |
|  |  |
| **Basic AI Search Now** ['m', 'Out: Target Entity'] | Looks for the nearest hostile now instead of waiting for the next search, and gives the target (empty when none). |
|  |  |
| **Set Basic AI Target** ['m', 'In: Entity'] ['m', 'Out: Accepted'] | Makes Entity the target. Accepted is false when Entity isn't hostile; an empty Entity clears the target. |
|  |  |
| **Clear Basic AI Target** ['m', 'No pins'] | Drops the current target. |
|  |  |
| **Get Basic AI Target** ['m', 'Out: Target Entity'] | The current target; empty when there is none. |
|  |  |
| **Has Basic AI Target** ['m', 'Out: Has Target'] | True while there is a target and it still exists. |
|  |  |
| **Get Basic AI Target Position** ['m', 'Out: Target Position'] | Where the target is; 0,0,0 with no target. |
|  |  |
| **Get Basic AI Target Distance** ['m', 'Out: Distance'] | Metres to the target; -1 with no target. |
|  |  |
| **Alert Basic AI Allies** ['m', 'Out: Count'] | Tells allies on its team within Alert Radius that have no target about its current one. Happens by itself when it spots a target; use this for anything else, e.g. on being shot. Count is how many joined in. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set AI Brain Search Radius** ['m', 'In: Search Radius'] | How far it looks for hostile targets, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Brain Search Radius** ['m', 'Out: Search Radius'] | Current Search Radius. |
|  |  |
| **Set AI Brain Search Interval** ['m', 'In: Search Interval'] | Seconds between target searches. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Brain Search Interval** ['m', 'Out: Search Interval'] | Current Search Interval. |
|  |  |
| **Set AI Brain Chase Speed** ['m', 'In: Chase Speed'] | Speed it chases a target at, for chases started after this. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Brain Chase Speed** ['m', 'Out: Chase Speed'] | Current Chase Speed. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Basic AI Target Found** ['m', 'Pins: Target Entity, Target Team, Target'] ['m', 'Position, Distance'] | Sent when Basic AI Brain acquires the nearest hostile entity. |
| **Basic AI Target Lost** ['m', 'Pins: Target Entity'] | Sent when the current hostile target is cleared or replaced. |
| **Basic AI Alerted** ['m', 'Pins: Target Entity, Alerted By'] | An ally within its Alert Radius spotted a target and passed it on. Basic AI Target Found follows as usual. |


### Basic AI Navigator
**C++:** CBasicAINavigatorComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAINavigatorComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Basic AI Navigation Enabled** ['m', 'In: Enabled'] | Off stops moving; on asks for a fresh path. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Basic AI Navigation Action** ['m', 'In: Action, Target Entity, Target Position,'] ['m', 'Movement Speed'] | Consumes Basic AI Action Changed and drives the stock AI Navigation Agent. |
|  |  |
| **Stop Basic AI Navigation** ['m', 'No pins'] | Stops moving now. |
|  |  |
| **Is Basic AI Moving** ['m', 'Out: Moving'] | True while navigation is driving the character. |
|  |  |
| **Force Basic AI Repath** ['m', 'No pins'] | Asks for a fresh path now instead of waiting for the next repath. |
|  |  |
| **Set AI Navigator Speed Scale** ['m', 'In: Speed Scale'] | Multiplier on movement speed: below 1 is slower. A difficulty setting. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Navigator Speed Scale** ['m', 'Out: Speed Scale'] | Current Speed Scale. |
|  |  |
| **Set AI Navigator Turn Speed** ['m', 'In: Turn Speed'] | Degrees per second it turns to face its way; 0 leaves rotation alone. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Navigator Turn Speed** ['m', 'Out: Turn Speed'] | Current Turn Speed. |
|  |  |
| **Set AI Navigator Stopping Distance** ['m', 'In: Stopping Distance'] | How far from its destination it stops, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Navigator Stopping Distance** ['m', 'Out: Stopping Distance'] | Current Stopping Distance. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Started Moving** ['m', 'No pins'] | The agent has begun moving under navigation. |
| **Stopped Moving** ['m', 'No pins'] | The agent has stopped moving under navigation. |


### Basic AI Action Controller
**C++:** CBasicAIActionControllerComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAIActionControllerComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Basic AI Action** ['m', 'In: Action'] ['m', 'Out: Changed'] | Switches to Action and sends Basic AI Action Changed. Changed is false when it was already that action. |
|  |  |
| **Set Basic AI Action By Name** ['m', 'In: Action Name'] ['m', 'Out: Accepted'] | Accepts Idle, Patrol/Walk, Chase/Run/Follow, Search, Attack/Fire/Shoot, Hurt/Hit, or Dead/Death. |
|  |  |
| **Set Basic AI Action With Data** ['m', 'In: Action, Target Entity, Target Position,'] ['m', 'Movement Speed'] ['m', 'Out: Sent'] | Sets action, target Entity, destination, and speed, then always broadcasts the shared action signal. |
|  |  |
| **Send Current Basic AI Action** ['m', 'No pins'] | Sends Basic AI Action Changed again with the current action. |
|  |  |
| **Get Basic AI Action** ['m', 'Out: Action'] | The current action. |
|  |  |
| **Get Basic AI Action Name** ['m', 'Out: Action Name'] | The current action as text, e.g. Chase. |
|  |  |
| **Is Basic AI Action** ['m', 'In: Action'] ['m', 'Out: Matches'] | True when the current action is Action. |
|  |  |
| **Set Basic AI Action Target** ['m', 'In: Target Entity'] | The target entity sent with each action. |
|  |  |
| **Get Basic AI Action Target** ['m', 'Out: Target Entity'] | The target entity sent with each action. |
|  |  |
| **Set Basic AI Action Target Position** ['m', 'In: Target Position'] | The target position sent with each action. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Basic AI Action Target Position** ['m', 'Out: Target Position'] | The target position sent with each action. |
|  |  |
| **Set Basic AI Action Movement** **Speed** ['m', 'In: Movement Speed'] | The movement speed sent with each action; below 0 becomes 0. |
|  |  |
| **Get Basic AI Action Movement** **Speed** ['m', 'Out: Movement Speed'] | The movement speed sent with each action. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Basic AI Action Changed** ['m', 'Pins: Action, Action Name, Target Entity,'] ['m', 'Target Position, Movement Speed'] | One action command shared by Schematyc navigation, animation, weapons, and effects. |


### Basic AI Weapon
**C++:** CBasicAIWeaponComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAIWeaponComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Basic AI Firing** ['m', 'Out: Firing'] | True while the AI is holding the trigger. |
|  |  |
| **Get Basic AI Shots Fired** ['m', 'Out: Shots'] | Rounds this AI has fired since spawning. |
|  |  |
| **Get Basic AI Weapon** ['m', 'Out: Weapon'] | The weapon entity this AI holds, spawned from Weapon Class or attached from a graph; no entity while it has none. |
|  |  |
| **Set AI Weapon Accuracy** ['m', 'In: Accuracy'] | Fraction of shots aimed true: 1 is perfect, 0.5 is half. A difficulty setting. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Accuracy** ['m', 'Out: Accuracy'] | Current Accuracy. |
|  |  |
| **Set AI Weapon Miss Spread** ['m', 'In: Miss Spread'] | Degrees a deliberately missed shot is thrown off by. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get AI Weapon Miss Spread** ['m', 'Out: Miss Spread'] | Current Miss Spread. |
|  |  |
| **Set AI Weapon Attack Range** ['m', 'In: Attack Range'] | Furthest distance the AI opens fire from, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Attack Range** ['m', 'Out: Attack Range'] | Current Attack Range. |
|  |  |
| **Set AI Weapon Trigger Pulse** ['m', 'In: Trigger Pulse'] | Seconds between trigger pulls; 0 holds the trigger down. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Trigger Pulse** ['m', 'Out: Trigger Pulse'] | Current Trigger Pulse. |
|  |  |
| **Set AI Weapon Aim Height** ['m', 'In: Aim Height'] | How far above the target's origin it aims, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Aim Height** ['m', 'Out: Aim Height'] | Current Aim Height. |
|  |  |


### Gameplay Team
**C++:** CGameplayTeamComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CGameplayTeamComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Gameplay Team** ['m', 'In: Team'] | Puts this entity on Team (Neutral, Team 1 or Team 2). Sends Gameplay Team Changed when it changes. |
|  |  |
| **Get Gameplay Team** ['m', 'Out: Team'] | This entity's team. |
|  |  |
| **Get Entity Gameplay Team** ['m', 'In: Entity'] ['m', 'Out: Team'] | Entity's team; Neutral when it has no Gameplay Team. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Gameplay Relationship** ['m', 'In: Entity'] ['m', 'Out: Relationship'] | Friendly when both are on the same team, Hostile when Team 1 meets Team 2, Neutral when either is Neutral. |
|  |  |
| **Is Gameplay Friendly** ['m', 'In: Entity'] ['m', 'Out: Friendly'] | True when Entity is on the same team as this entity. |
|  |  |
| **Is Gameplay Hostile** ['m', 'In: Entity'] ['m', 'Out: Hostile'] | True when Entity is on the other team. |
|  |  |
| **Is Gameplay Neutral** ['m', 'In: Entity'] ['m', 'Out: Neutral'] | True when either side is Neutral. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Gameplay Team Changed** ['m', 'Pins: Previous Team, New Team'] | Sent when Set Gameplay Team changes this entity's team. |


### Team Raycast Hit Listener
**C++:** CTeamRaycastHitListenerComponent, in GameTokenSchematyc/GameTokenSchematyc.h. It has no nodes; its signals tell the graph what happened.

| Signal and pins | When it is sent |
| --- | --- |
| **Team Raycast Hit** ['m', 'Pins: Attacker Entity, Attacker Team,'] ['m', 'Target Team, Damage, Hit Position, Hit'] ['m', 'Normal, Hit Distance, Attacker Team'] ['m', 'Name, Target Team Name'] | Sent on a raycast target only when the attacker and target Gameplay Teams are hostile. The two Name pins carry the teams as text, Neutral, Team1 or Team2, for a Switch [String]. |


### AI Spawn Zone
**C++:** CAISpawnZoneComponent, in Components/AISpawnZone.h. Get it with GetComponent<CAISpawnZoneComponent>() on the zone entity.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Spawn AI Group** ['m', 'Out: Spawned'] | Spawns Count x AI Class around the zone on its Team, unless the group is already out. Spawned is how many. |
|  |  |
| **Despawn AI Group** ['m', 'No pins'] | Removes every AI this zone spawned, with their guns. |
|  |  |
| **Get AI Group Count** ['m', 'Out: Count'] | How many AIs this zone spawned still exist. |
|  |  |
| **Set Zone Team** ['m', 'In: Team'] | The team for AIs claimed or spawned from now on. Back to the Properties value when game mode ends. |
|  |  |
| **Get Zone Team** ['m', 'Out: Team'] | Current Team. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **AI Spawned** ['m', 'Pins: Entity'] | Sent once a spawned AI is in and on the zone's Team. |
| Code only: **CAISpawnZoneComponent::FindTeamFor(id, position, team)** is static and gives the team the zones hand that AI: the zone that spawned it, otherwise the nearest enabled zone whose Claim Radius reaches it. False when no zone applies. |  |


## 6.5 AI and teams: newer nodes
Set nodes go back to the Properties value when game mode ends. Every Animal Brain node and signal is in chapter 1.22.

### Basic AI Brain

| Node and pins | What it does |
| --- | --- |
| **Set AI Brain View Angle** ['m', 'In: View Angle'] | View width for spotting a target, degrees. 0 or 360: all round. |
| **Set / Get AI Brain Line Of Sight** ['m', 'Line Of Sight'] | On: terrain, buildings, rocks and trunks block its view. |
| **Set / Get AI Brain Eye Height** ['m', 'Eye Height'] | Height above its feet it looks from, metres. |
| **Set / Get AI Brain Forget After** ['m', 'Forget After'] | Seconds it keeps after a target it can no longer see. |
| **Set / Get AI Brain Alert Radius** ['m', 'Alert Radius'] | Team allies this close are told when it spots a target. 0: nobody. |
| **Set / Get AI Brain Wander Radius** ['m', 'Wander Radius'] | How far from its start it walks with no target. 0 stands still. |
| **Set / Get AI Brain Wander Speed, Wander** **Pause** ['m', 'Wander Speed, Wander Pause'] | Walking speed while searching; seconds it stands at each spot. |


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


