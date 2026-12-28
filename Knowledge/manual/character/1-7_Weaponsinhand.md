# 1.7 Weapons in hand
tags: weapons, hand, character, svfire, manual, cryengine
about: Swap weapons in the hand, and aim at what the crosshair is on.
status: reference (svfire manual v48)
---

# 1.7 Weapons in hand
Swap weapons in the hand, and aim at what the crosshair is on.

> **Quick start**
> 1. Each weapon is its own entity in the level.
> 2. The weapon key sends **weaponaction** with the weapon's name.
> 3. The weapons graph: Switch on the name, find the entity, **Detach** the old one, **Attach Entity To** **Character Joint** the new one.
> 4. Set **switchweapon** to what is now held.
> 5. Aim: **Screen Raycast: Raycast From Screen**, with **Get Viewport Center X / Y**.


> **Tip**
> Turn on **Debug Draw** on Screen Raycast while setting up. It shows the last ray and where it hit.


> **Common Mistake**
> The Switch case must match the entity's name exactly. A case **pistolraycast** never matches an entity called **raycastpistol**.


### It works if…

**It works if…**
- Pressing the weapon keys swaps what is in the hand.
- The ray goes past the player and the held weapon (add them to the Ignore names).

*Every setting and node is on the next pages: "1.7 Weapons in hand: in detail".*

## 1.7 Weapons in hand: in detail
A weapon is its own entity in the level. Swapping weapons means detaching the one being held from the character's hand joint and attaching the other, which is what the **weaponaction** signal does.

| Node | What it does |
| --- | --- |
| Attach Entity To Character Joint | Attaches one entity to a joint on an owner character, with a joint-local rotation in degrees. **Attached** says whether it worked. |
| Detach Entity From Character Joint | Releases that attachment entity from whatever joint it is on. |
| Both are global commands, so they can be called from any graph, not just the character's. Keeping the held weapon's name in a variable, **switchweapon** here, is what lets the swing animation and the HUD both ask what is in hand. |  |


### Aiming at what is under the crosshair
Because the crosshair sits at the viewport centre, aiming is a ray through that pixel. **Screen Raycast: Raycast** **From Screen** takes X, Y and a maximum distance and reports the first thing it meets.

| Output | What it gives you |
| --- | --- |
| Hit / World Hit | Whether anything was struck, and whether it was level geometry rather than an entity. |
| Position / Normal | Where it struck and which way that surface faces. |
| Entity Id / Entity Name | What was struck, when it was an entity. |
| Distance | How far away the hit was. |
| On the component, **Ignore This Entity** and the six **Ignore Entity** name slots keep the ray from stopping on the player, the held weapon or anything else it should pass through, and **Ignore Children** extends that to whatever is parented under them. **Debug Draw** shows the last ray and its hit point while you are setting it up. |  |


