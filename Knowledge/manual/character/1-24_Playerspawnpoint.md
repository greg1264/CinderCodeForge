# 1.24 Player spawn point
tags: player, spawn, point, character, svfire, manual, cryengine
about: Player Spawn Point: puts the player on a marker when the game starts, or moves him there from any graph. It never spawns a new player.
status: reference (svfire manual v48)
---

# 1.24 Player spawn point
Player Spawn Point: puts the player on a marker when the game starts, or moves him there from any graph. It never spawns a new player.

> **Quick start**
> 1. Make an empty entity where he should start. Add **Player Spawn Point** (Game > Player).
> 2. Turn the entity so its arrow points the way he should face.
> 3. Leave **Move On Start** ticked. Press Ctrl+G: he stands on the ring.
> 4. More points: give each a **Spawn Name** (town, cave...) and call **Move Player To Spawn Point** (Players) with that name.


> **Tip**
> In the editor the point draws a cyan ring at the feet, a 1.8 m post and the facing arrow. Nothing is drawn in game.


> **Common Mistake**
> Two points with Move On Start: only the first one moves him, and the log names both. Tick it on one point per level.


### It works if…

**It works if…**
- The log says [Player Spawn Point] moved <player> to <point>.
- He arrives standing still, facing the arrow.
- Move Player To Spawn Point with a name nobody has gives Moved false.

*Every setting and node is on the next page: "1.24 Player spawn point: in detail".*

## 1.24 Player spawn point: in detail
The point moves the entity that has **Local Player** (chapter 1.1): position and turn in one go, then it stops his walking so he lands standing still. Only the turn around Z is used, so a tilted point can't tilt him. The start move runs at Gameplay Started, the same in Sandbox game mode and the launcher.

### Settings

| Setting | Default | What it does |
| --- | --- | --- |
| **Move On Start** | on | Moves him here when the game starts. One point per level. |
| **Spawn Name** | empty | The name the Players node asks for. Letter case doesn't matter; an empty name never matches. |
| **Use Rotation** | on | Turns him to face the arrow. Off: he keeps facing the way he was. |


### Nodes and signals

| Node / signal and pins | What it does |
| --- | --- |
| **Move Player Here** ['m', 'Out: Moved'] | On the point's graph: moves him to this point now. |
| **Players: Move Player To Spawn Point** ['m', 'In: Spawn Name. Out: Moved'] | Global node: finds the point with that name and moves him there. |
| **Player Moved Here (signal)** ['m', 'Player'] | On the point's graph, after a move. |
| **Moved To Spawn Point (signal)** ['m', 'Spawn Name, Spawn Point'] | On the PLAYER's graph, sent through his Local Player component. |


> **Common Mistake**
> Moved stays false while he sits in a car, plane, helicopter, boat or turret (he has a parent), or when no entity has Local Player. The log says which.

A player graph that loads a saved position at Game Started may fight the start move. Then untick Move On Start and call Move Player To Spawn Point from that graph.
From C++: **CPlayerSpawnPointComponent** in Components/LocalPlayer.h (MovePlayerHere, static FindSpawnPoint and MovePlayerToSpawnPoint, Set / Get for all three settings, put back when game mode ends). **IPlayerSpawnListener** with PlayerSpawnSignals::AddListener hears every move; Nodes::Players::MovePlayerToSpawnPoint is in GlobalNodes.h.

