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
