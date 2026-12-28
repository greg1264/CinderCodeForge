# 1.1 The player entity
tags: the, player, entity, character, svfire, manual, cryengine
about: Know what is on the player, and how any graph finds it.
status: reference (svfire manual v48)
---
# 1.1 The player entity
Know what is on the player, and how any graph finds it.

> **Quick start**
> 1. Open **mplayer** in the Schematyc editor. Its components are listed on the left.
> 2. The stock ones do the basics: **Animated Mesh**, **Camera**, **Character Controller**, **Input**.
> 3. The Game.dll ones do the game: abilities, raycast, HUD, animation. The table on the next pages says what each is for.
> 4. Add **Local Player** to mplayer, once.
> 5. To find the player from any graph: **Players::Get Local Player**, or type **@player** where a name is asked for.


> **Tip**
> Give extra components their own names, like **stamgate**. Their nodes then read **stamgate::Signal** **Gate Input**, so a graph with several gates stays readable.


> **Common Mistake**
> A typo such as **@pkayer** quietly finds nothing. And if no entity has Local Player, the console says once: **'@player' was used, but no entity has a Local Player component**.


### It works if…

**It works if…**
- Get Local Player gives **Found** true in game mode.
- After the player types a name on the New Game menu, everything still finds him.

*Every setting and node is on the next pages: "1.1 The player entity: in detail".*
