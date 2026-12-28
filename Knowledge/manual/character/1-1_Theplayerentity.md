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

## 1.1 The player entity: in detail
Everything the player does hangs off one entity, **mplayer**. It carries a handful of stock CRYENGINE components, the custom ones from Game.dll, and a few components added and renamed in Schematyc. Its graphs then wire those together.

### Stock components

| Component | What it is for |
| --- | --- |
| Animated Mesh | The character model and physics. **Animation Queue** animates it (chapter 1.6). |
| Camera | The view. Local Camera Pitch rotates this, not the body. |
| Character Controller | Walking physics. **Set Velocity** is how the movement functions move the player. |
| Input | Registers the keys and sends **On Action Pressed** / **On Action Released**. |
| SensorVolume | Volume the entity can be detected with. |


### From Game.dll

| Component | What it is for |
| --- | --- |
| Player Mouse Yaw | Turns the body from mouse X on its own, and hands mouse Y to Local Camera Pitch (chapter 1.5). |
| Local Camera Pitch | Pitches the Camera component from mouse Y within a limited range. |
| Player Abilities | Four ability slots with mana, cooldowns and effects (chapter 1.8). |


| Component | What it is for |
| --- | --- |
| Screen Raycast | Casts a ray through a screen pixel and reports the first hit, skipping entities you name. With **Text 2** filled in, Raycast From Screen also sends the raycast signal itself (chapter 4.14). |
| Team Raycast Hit Listener | Takes hits only from the opposing Gameplay Team. |
| Gameplay Team | Marks the entity Neutral, Team 1 or Team 2 without Factions.xml. |
| Animation Queue | Plays the Animated Mesh's animations: movement that restarts only when it changes, and one-shots that wait their turn (chapter 1.6). |
| Watched Animation Player | Plays an animation and reports back when it is nearly done and done (chapter 1.6). |
| Simple HUD | The HUD itself. Section 2 covers it. |
| Debug Log | Scrolling on-screen log of debug lines. |
| Input Delay | Starts a countdown from a graph and sends **Delay Finished** when it expires. |
| FGLogic | Flow Graph-style relay: sample a Bool, Float and String, then deliver them together. |
| The lowercase entries, **block cast**, **gateupdateanim**, **health gate**, **mouse interupt** and **stamgate**, are extra components on this entity that were given their own names. Their nodes then read as **stamgate::Signal Gate** **Input** and so on, which is what makes a graph with several gates readable. |  |


### Local Player and @player
Once the player types a name on the New Game menu, Rename Entity gives mplayer that name. Anything that found the player by the name mplayer then finds nothing. The **Local Player** component fixes that from both ends.

| Component | What it is for |
| --- | --- |
| Local Player | Marks this entity as the player. Add it to mplayer once. If a second entity has it, the newest one wins and the console names both. |

**Finding the player from any graph**
**Players::Get Local Player** is a global node: it works in any graph on any entity, with no component needed on that entity. It returns **Found** and the player's **Entity** ID, ready to send a signal to or read a position from. Found is false when no entity has Local Player, for example on the main menu level.
**@player instead of a name**
Wherever a node or property asks for an entity name, type **@player** and it means the entity with Local Player, whatever it is called right now. Letter case does not matter.

| Where | Field |
| --- | --- |
| Vehicle Driver, Plane Driver | Passenger Name |
| Screen Raycast | Ignore names, Add Ignore Entity By Name |
| Weapon Attachment | Auto Attach Owner, Attach Weapon By Name. Only when the weapon attaches itself to the player; a graph on the player uses GetEntityId as the owner instead. |
| Saves | Save Entity State, Load Entity State |
| Rename Entity | The entity to rename. @player is refused as the new name. |
| In Range (chapter 1.11) | Target Name, Set Range Target; and Is Entity In Range, Get Distance Between |
| Door (chapter 1.13) | Range Target, Set Door Range Target |

Spell it exactly. A typo such as @pkayer is treated as an ordinary entity name and quietly finds nothing. When @player itself finds nothing, the console says once: **'@player' was used, but no entity has a Local** **Player component**.
These are svfire's own fields. The engine's own name lookups, such as Schematyc's **FindByName**, Flow Graph and Lua, take @player only with the engine change in chapter 3.19.

