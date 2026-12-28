# 1.22 Animals: the Animal Brain
tags: animals, the, animal, brain, character, svfire, manual, cryengine
about: Deer that graze and bolt, boars that charge, wolves that hunt in packs. One component drives the Navigator, the Action Controller and the an
status: reference (svfire manual v48)
---
# 1.22 Animals: the Animal Brain
Deer that graze and bolt, boars that charge, wolves that hunt in packs. One component drives the Navigator, the Action Controller and the animations; no graph needed.

> **Quick start**
> 1. Entity: **Animated Mesh**, **Character Controller**, **AI Navigation Agent**, **Basic AI Navigator**, **Basic** **AI Action Controller**, **Animation Queue**.
> 2. Add **Animal Brain** (no Basic AI Brain on the same entity).
> 3. Pick **Role** (Prey or Predator) and **Threat Reaction** (Flee, Defend or Ignore).
> 4. Fill the **Animations** group with the animal's clips: Idle, Walk, Run at least.
> 5. Add **Team Raycast Hit Listener** so it can be shot. Tick **Debug Draw** and play.


> **Tip**
> Same **Herd Name** on several animals makes a herd: they wander around their middle and panic together.


> **Common Mistake**
> The state label changes but the animal never moves. Check the Basic AI Action Controller and Animation Queue are on it, and the Character Controller capsule sits on the ground: Translation Z = Radius + Height / 2.


### It works if…

**It works if…**
- Debug Draw shows its name, state and health over it.
- Walking up to a prey animal makes it watch (Alert), then run (Flee).
- A shot within Hear Gunshots scares the whole herd.

*Every setting, signal and node is on the next pages: "1.22 Animals: in detail".*
