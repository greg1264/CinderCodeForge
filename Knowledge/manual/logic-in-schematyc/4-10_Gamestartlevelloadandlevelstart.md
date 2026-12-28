# 4.10 Game start, level load and level start
tags: game, start, level, load, and, logic-in-schematyc, svfire, manual, cryengine
about: Run set-up at the right moment.
status: reference (svfire manual v48)
---

# 4.10 Game start, level load and level start
Run set-up at the right moment.

> **Quick start**
> 1. Add the **Game Events** component.
> 2. Once per run: **Game Started**.
> 3. Each level: **Level Loaded**, then **Level Started**.
> 4. New Game: **Persistent Save Exists**? Load, or set starting tokens and save.
> 5. Then **Store All Level Tokens** and **Load Level**.


> **Tip**
> In Sandbox the main menu never runs. In Level Started, set defaults if a token like playername is missing, so the level tests on its own.


> **Common Mistake**
> **Load Level** only works in the launcher. Sandbox just warns.


### It works if…

**It works if…**
- Level Started runs on every level.
- A new character starts with the default tokens.

*Every setting and node is on the next pages: "4.10 Game start, level load and level start: in detail".*

## 4.10 Game start, level load and level start: in detail
Set-up belongs to one of three moments: once when the game starts, when a level has loaded, or when play begins on a level. The **Game Events** component sends a signal for each, so each job can hang off the right one.

| Signal | Sent when |
| --- | --- |
| Game Started | Once per run: the first time gameplay starts after launch. In Sandbox, each time you enter game mode. |
| Level Loaded | The level has finished loading. Carries Level Name. |
| Level Started | Play has begun on this level, on every level. Carries Level Name, and First Level, true only for the first level of this run. |


| Global node | What it does |
| --- | --- |
| Level::Get Current Level Name | The level loaded now; empty while none is. |
| Console::Load Level | Loads a level by name, for example mainmenu. In the launcher only; Sandbox just warns. |


### The New Game flow
On the main menu, the New Game button's graph decides whether this is a new character:

| Step | Do this |
| --- | --- |
| 1 | Read the name field: the character name. |
| 2 | **Persistent Save Exists** with that name. False means a new character. |
| 3 | False: Set the starting tokens (maxhealth 100 and so on), then Save Persistent Tokens under the name. True: Load Persistent Tokens. |
| 4 | **Store All Level Tokens**, then **Load Level** with the first level. |
| 5 | On mplayer, **Level Started** runs Restore Level Tokens and copies the tokens into its variables. |

In Sandbox the main menu never runs; you start in the level. In Level Started, check **Exists** on a token such as playername, and if it is missing set the defaults there, so the level can be tested on its own. Use @player (chapter 1.1) wherever the player is found by name, since it is renamed.

