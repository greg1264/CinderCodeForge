# 1.6 Animation
tags: animation, character, svfire, manual, cryengine
about: Play walking, running and one-off moves like a sword swing.
status: reference (svfire manual v48)
---

# 1.6 Animation
Play walking, running and one-off moves like a sword swing.

> **Quick start**
> 1. Keep **Animated Mesh**: it loads the character. Add **Animation Queue** next to it.
> 2. Movement: **Play Base Animation** with **Looped** ticked. Safe to call every frame.
> 3. One-offs: **Queue Action Animation**. They play over the walk, on the Action Layer.
> 4. One **Animation Set** per weapon. Call **Use Animation Set** when the weapon changes.
> 5. Wire the direction name into **Play From Set**.


> **Tip**
> Play movement when the direction changes (**Direction Changed**), not every frame in Update.


> **Common Mistake**
> **Looped** not ticked on a walk: the character flashes to its bind pose every loop. And never wire **Speed** to something that changes every frame, or it restarts every frame.


### It works if…

**It works if…**
- The walk runs smoothly.
- A swing plays while the legs keep walking.
- No **[Animation Queue] could not start** warnings in the console.

*Every setting and node is on the next pages: "1.6 Animation: in detail".*

## 1.6 Animation: in detail
Movement animation is driven from the update graph, **IPlayerMovement**. A **Switch [String]** on the current move state picks idle, walk forward, walk backward or a strafe, a second switch swaps walk for run, and **Animation Queue: Play Base Animation** plays it looped. The matching move function runs from the same output, so the pose and the velocity always agree.

### Animated Mesh and Animation Queue
Two components share the job, and the entity needs both. **Animated Mesh** still loads the character: the model, its material and the physics settings the Character Controller uses. **Animation Queue** has no model of its own. It finds the character the Animated Mesh loaded and plays the animations on it.

### Why not Animated Mesh: Play Animation
Animated Mesh's **Play Animation** starts a fresh copy every time it runs, even when that animation is already playing. The update graph runs it over and over, and each call adds another entry to the engine's animation queue for that layer. That is where the animation queue errors came from. **Play Base Animation** checks first, and does nothing when the same animation is still playing.
Leave Animated Mesh on the entity, but don't use its Play Animation node for movement any more. Every animation should go through Animation Queue (or Watched Animation Player, below).

### Properties

| Property | What it does |
| --- | --- |
| Character Slot | Where to look for the character first. If that slot is empty, the first slot holding a character is used, so 0 works with any Animated Mesh. |
| Default Blend Time | Seconds to blend into a new animation when a node's Blend Time is left at 0. Default 0.2. |
| Action Layer | The layer one-shots play on, 1 to 15. Movement always uses layer 0, so an action plays over the walk. Default 1. |
| Max Waiting | How many one-shots can wait behind the one playing. More than this are dropped with a warning. Default 4. |


### Nodes

| Node | What it does |
| --- | --- |
| Play Base Animation | Movement on layer 0: Animation File, Looped, Blend Time, Speed. Does nothing if that animation is already playing, so it is safe to call every frame. Blend Time 0 uses Default Blend Time; Speed 0 means 1. |
| Queue Action Animation | A one-shot on Action Layer: Animation File, Blend Time, Speed. Plays straight away if nothing else is, otherwise waits for the current one to finish. |
| Clear Action Queue | Drops every one-shot still waiting. The one playing now finishes normally. |
| Is Action Playing | True while a one-shot is playing. |


| Signal | Sent when |
| --- | --- |
| Action Started | A queued one-shot starts. Carries **Animation File** and **Still Waiting**, how many are behind it. |
| Action Finished | A one-shot ends. **Reached End** says whether it played out or was cut off; **Queue** **Empty** is true when nothing else is waiting. |


### Looped, even when it runs every frame
Calling Play Base Animation every frame does not keep an animation going. Each call only checks whether that animation is still playing, and starts it if it isn't. What happens next depends on **Looped**.

| Looped | What you see |
| --- | --- |
| Ticked | The animation never ends. Every call finds it still playing and does nothing, so the walk runs smoothly for as long as the state lasts. |
| Not ticked | The animation plays once and leaves the layer. For a frame, before the next call starts it again from the beginning, nothing is playing and the character drops to its bind pose. That shows as a shadow-like flash every time the animation reaches its end. |

Tick **Looped** on every movement animation: idle, walk, run and the strafes. Leave it off only for one-shots, and play those with Queue Action Animation or Watched Animation Player instead.
Speed and Looped are part of the check too. If either changes, the animation counts as a new one and restarts. Feed Speed from something that only changes with the move state, like the walk / run variable (1 or 2). Never wire it to a value that changes every frame, such as the velocity, or the animation restarts every frame and flickers the same way.

### Animations that have to finish
A looped walk can be swapped at any time, but a sword swing cannot: the graph needs to know when it is over. **Queue Action Animation** handles that with Action Finished, and lines up several one-shots in turn. The swing now plays like any other one-shot: Player Action Signal's Text into Play From Set (figure 1.11). The mouse interrupt gate and its Input Delay time it (chapter 4.5).

| Input | What it does |
| --- | --- |
| Animation File | The animation to play. |
| Character Slot / Layer | Which character and which animation layer. An action on its own layer plays over the walk. |
| Playback Speed / Blend Time | How fast it runs and how long it blends in. |
| Almost Done Time / Finish Time | Where in the animation, from 0 to 1, the two signals are sent. |


| Signal | Sent when |
| --- | --- |
| Animation Almost Finished | Playback passes Almost Done Time. Start the blend back to idle here. |
| Animation Finished | Playback passes Finish Time, or the animation stops. Reached End says which of the two it was. |

**Cancel Watch** throws away the current watch quietly. Use it when the player interrupts an action, so an old Animation Finished cannot arrive later and restart something.

### When an animation will not start
Animation Queue warns when the Animated Mesh refuses to start an animation:

```cpp
[Animation Queue] 'mplayer' could not start '<file>' on layer 0
(N animations already in layer 0); warned once until it starts
```
It warns once per file, not every frame, and N says how full that layer's queue is. Once the animation does start, the warning is armed again.

| Cause | Fix |
| --- | --- |
| N is large: the layer is full | A graph is playing a different movement animation every frame, for example two directions alternating in Update. Play movement when the direction changes (Direction Changed, chapter 1.4), not in Update. |
| N is small | The file is not one this character can play. Check the name and path in the warning. |

Lag together with this warning usually means the graph is fighting itself. Fixing the graph fixes both.

### Animation Sets: one per weapon
Play Base Animation needs a node for every clip, and with four weapons that is a node for every weapon in every direction. An **Animation Set** holds one weapon's clips as properties instead, and Animation Queue's **Play From Set** plays them by name. One Play From Set node then covers every direction of every weapon.
Figure 1.11a. Two Animation Sets on mplayer, renamed Animation Set pistol and Animation Set sword, with the pistol set's

### Clips found by name
A set does not need its slots filled in. When Play From Set gets a name with nothing picked for it, it looks for **<Animation Folder>/<Group>_<name>.caf**. With Group **pistol** and Animation Folder **objects/Characters/geeos/pistol**, the name walkforward plays objects/Characters/geeos/pistol/pistol_walkforward.caf.

| Name sent to Play From Set | Clip it plays (Group pistol) |
| --- | --- |
| idle | pistol_idle.caf, looped. |
| walkforward, walkbackward, strafeleft, straferight | pistol_walkforward.caf and so on, looped. These are the Move Direction Queue's names (chapter 1.4). |
| The same names while Set Running is on | pistol_runforward, pistol_runbackward, pistol_runleft, pistol_runright. If there is no run clip, the walk clip plays at Auto Run Speed. |
| attack1, reload, shoot and the rest of One Shot Names | pistol_attack1.caf and so on, once, on the Action Layer over the walk. |

Put the weapon first in every clip name: pistol_idle, sword_idle. The engine tells clips apart by file name only, not by folder, so two **Walk_mixamo_com.caf** files in different folders collide and only one loads. The log says **Duplicate animation reference not supported**.

### Properties

| Property | What it does |
| --- | --- |
| Set Names | The name Use Animation Set picks this set by, usually the weapon: pistol. Several names separated by commas also work, for example pistolraycast1,pistolraycast2. Not case sensitive. |
| Animation Folder | The folder of the clips, as the animation picker shows it: objects/Characters/geeos/pistol. Several folders separated by commas are searched in order, and the first one that has the clip wins. A leading Assets/ is dropped. Empty: the folder of the first slot that has an animation picked. |
| Group | The clip name prefix: pistol finds pistol_walkforward.caf. One prefix per set. Empty: the first name in Set Names. |
| One Shot Names | Names that play once on the Action Layer instead of looping. Default jump, attack1, attack2, attack3, block, reload, shoot, cast, hit, death, equip. |
| Auto Run Speed | Speed of a walk clip found by name while Set Running is on and there is no run clip. Default 1.5. |
| Slot 1 to Slot 20 | For a clip that does not follow the naming, or needs its own speed. A filled-in slot always wins over the name. Name, Animation, Run Animation, Looped, One Shot, Speed, Run Speed, Blend Time. Leave them empty to go by name only. |


### Wiring it up

| Step | Do this |
| --- | --- |
| 1 | Add one Animation Set per weapon. Rename each one in the Components list, for example Animation Set pistol and Animation Set sword, so they are easy to tell apart. |
| 2 | Type the weapon name into Set Names and Group, and the clips' folder into Animation Folder. |
| 3 | When the weapon changes, call **Use Animation Set** with its name. Until it is called, the first set on the entity is used. |
| 4 | Wire the direction name into **Play From Set**'s Name: Direction Changed's Direction, or a variable that holds it, such as moveDIR. |

The Switch on the direction is still needed for movement, to call the right Set Velocity. It is not needed for animation: take the Play From Set nodes off its outputs and feed one Play From Set from the direction itself.

### Nodes

| Node (Animation Queue) | What it does |
| --- | --- |
| Use Animation Set | Set Name: picks the set whose Set Names lists it, and replays the current movement from the new set straight away. Found is false when no set has that name; the current set stays. |
| Play From Set | Name: plays that name from the current set. Safe to call every frame, like Play Base Animation. Found is false when nothing was found. |
| Set Running | Running: switches to the run clips and run speeds, and replays the current movement. |
| Which clip plays, first match wins: • The slot's picked animation, or its Run Animation while running. • While running: <Group>_runforward.caf and the others, found by name, at normal speed. • While running: the slot's walk animation at its Run Speed. • <Group>_<name>.caf, found by name. |  |


### Attacks on a key
Name the action after the clip. With the mouse 1 action named **attack1**, send On Action Pressed's Action Name into Play From Set, and the active set plays sword_attack1.caf or pistol_attack1.caf. attack1 is in One Shot Names, so it plays once on the Action Layer while the legs keep walking. Any key named after a clip works through that same node: attack2, reload, block, jump.

| When | What happens |
| --- | --- |
| A key with no clip, such as a menu key | Found is false and the log gets one warning for that name. Nothing breaks. Feed Play From Set from a Switch case instead to keep the log quiet. |
| Mouse 1 again during a swing | The swing is queued behind the current one, up to Max Waiting (4). Put Is Action Playing in front as a gate to ignore clicks mid-swing. |


### When Play From Set finds nothing
A clip also has to be in the character's animation list, the .chrparams next to its .chr. When nothing is found, the warning lists every path it tried:

```cpp
[Animation Queue] 'mplayer': Animation Set 'pistol' has no
animation picked for 'idle', and none of these are in the
character's animation list:
'objects/Characters/geeos/pistol/pistol_idle.caf'
```

| Mistake | Fix |
| --- | --- |
| Set Names holds directions (walkforward, walkbackward) | Set Names is the weapon: pistol. |
| Group lists several weapons (sword,pistol,orb) | One prefix per set, and one set per weapon. |
| Play From Set is given the weapon name | The weapon goes to Use Animation Set. Play From Set gets idle, walkforward, attack1. |
| Warning says Animation Folder / Group aren't set | Fill in Animation Folder, or pick an animation in one slot so its folder is used. |
| Error: Animation file ... not found in Animation List | Animated Mesh's own Animation property still names an old clip. Clear it or pick the new one. |


