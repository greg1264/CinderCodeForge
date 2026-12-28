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

## 1.22 Animals: in detail
Animal Brain is its own component, apart from Basic AI Brain. It looks around a few times a second (Think Interval), picks a **state**, and drives the Navigator and Action Controller the same way the AI brain does. Animations play through the Animation Queue.

### States

| State | What it is doing |
| --- | --- |
| Idle, Graze, Rest | Calm pauses between walks. Graze Chance and Rest Chance pick which. |
| Wander | Walking to a random spot within Wander Radius of home, or of its herd. |
| Alert | A threat is in sight but not close: it stands and watches it. |
| Flee | Running from a threat, zigzagging, until Safe Distance. |
| Chase, Attack | Charging a threat (Defend) or prey (Predator), and biting. |
| Eat | A predator eating its kill (Eat Time), then Rest. |
| Dead | Plays Death once and stays down. Revive Animal brings it back. |


### Role and Threat Reaction

| Setting | Effect |
| --- | --- |
| Role Prey | Fears predators (animals with Role Predator) as well as the threats below. |
| Role Predator | Hunts Prey animals, Prey Types, and the player with Hunt Player. |
| Threat Reaction Flee | Runs once a threat is within Flee Distance (a deer). |
| Threat Reaction Defend | Charges a threat within Defend Distance; Fight Back charges whoever hurt it (a boar, a bear). |
| Threat Reaction Ignore | Doesn't react (a cow), except when hurt. |


### Settings

| Group | Settings (defaults) |
| --- | --- |
| Main | **Enabled**, **Role** (Prey), **Threat Reaction** (Flee), **Health** 100 (0 = the graph keeps health; use Kill Animal), **Debug Draw**, **Debug Logging**. |
| Senses | **Sight Radius** 25 m, **View Angle** 270, **Line Of Sight** on, **Eye Height** 1 m, **Notice Radius** 6 m (any direction, through cover), **Hear Gunshots** 60 m, **Forget After** 5 s, **Think Interval** 0.25 s. |
| Threats | **Fear Player**, **Fear AI** (Basic AI Brain), **Fear Hostile Teams**, **Fear Predators** (all on), **Threat Types** (Entity Types). |
| Calm | **Wander Radius** 15 m, **Walk Speed** 1.2 m/s, **Idle Time Min / Max** 4 / 10 s, **Graze Chance** 0.5, **Rest** **Chance** 0.15. |
| Herd | **Herd Name**, **Herd Radius** 15 m, **Herd Alert Radius** 20 m (0 alerts nobody). |
| Flee | **Run Speed** 5 m/s, **Flee Distance** 12 m, **Safe Distance** 35 m, **Flee Step** 15 m, **Min Flee Time** 3 s. |
| Fight | **Defend Distance** 6 m, **Attack Range** 2 m, **Attack Damage** 15, **Attack Interval** 1.2 s, **Give Up** **Distance** 35 m, **Max Chase Time** 20 s, **Fight Back** on. |
| Hunt | Predators: **Hunt Animals** on, **Hunt Player** off, **Prey Types**, **Hunt Cooldown** 60 s, **Eat Time** 20 s. |
| Animations | **Play Animations** on, **Blend Time** 0.25 s, clips **Idle, Graze, Rest, Alert, Walk, Run, Attack, Hurt,** **Eat, Death**, **Walk / Run Anim Speed** 1. |


### How it fights and gets hurt
- Bites go to the target's **Team Raycast Hit Listener**, so the player's damage graph works unchanged. An animal target takes them through its own Animal Brain.
- Shots hurt it through its own Team Raycast Hit Listener. Hits to and from an Animal Brain always count, even for Neutral animals.
- Weapon shots call the brain directly, so every animal within Hear Gunshots reacts. **Make Animal Noise** (global node) does the same from a graph.
- A predator bites on the run when it is in reach, and stands to bite only when its target is nearly still.


### Animations
With **Play Animations** on it plays the clips by itself: Walk or Run while moving, else the state's clip (Idle when that slot is empty). Attack and Hurt are one-shots; Death plays once and holds. Match the feet to the speed with Walk / Run Anim Speed. Off: play them from a graph on **Animal State Changed**.

### From C++
**CAnimalBrainComponent** in Components/AnimalBrain.h has every node as a function and Set / Get for every group (SetSenses, SetFlee ...). **IAnimalBrainListener** with AnimalBrainSignals::AddListener hears the five signals with no graph. Global: Nodes::Animals::MakeAnimalNoise in GlobalNodes.h.

### Signals

| Signal and pins | When |
| --- | --- |
| **Animal State Changed** ['m', 'State, Previous State, State Name, Other'] | Its state changed. State Name is text, ready for a Switch. |
| **Animal Noticed** ['m', 'Entity, Is Threat, Distance'] | It saw, heard or smelled something it cares about. |
| **Animal Struck** ['m', 'Target, Damage, Delivered'] | It bit something. Delivered is false when nothing took the damage: apply it in the graph. |
| **Animal Hurt** ['m', 'Attacker, Damage, Health'] | It took damage. |
| **Animal Died** ['m', 'Killer'] | It died. |


### Nodes

| Node and pins | What it does |
| --- | --- |
| **Get Animal State / State Name / Other** ['m', 'Out: State, State Name, Other'] | What it is doing, and who it is reacting to (none when calm). |
| **Is Animal Dead** ['m', 'Out: Dead'] |  |
| **Damage Animal** ['m', 'In: Damage, Attacker'] | Takes Health and reacts: flees, or fights back. |
| **Kill Animal / Revive Animal** ['m', 'In: Killer'] | Dies now (Death, Animal Died) / full Health and calm again, where it lies. |
| **Set / Get Animal Health, Get Animal Health** **Fraction** ['m', 'Health, Fraction'] | Health now; fraction 0..1. |
| **Animal Flee From / Animal Attack Entity** ['m', 'In: Entity. Out: Success'] | Runs from or charges this entity now, whatever its Threat Reaction. |
| **Animal Calm Down** | Forgets what it was reacting to and goes back to idling. |
| **Set / Is Animal Brain Enabled** ['m', 'Enabled'] | Off: it stops and leaves the Action Controller and animations to the graph. |
| **Set / Get Animal ...** ['m', 'Role, Threat Reaction, Herd Name, Sight Radius, Hear'] ['m', 'Gunshots, Wander Radius, Walk Speed, Run Speed,'] ['m', 'Flee Distance, Safe Distance, Defend Distance, Attack'] ['m', 'Damage, Attack Range, Hunt Player, Debug Draw'] | One pair per setting. A Set goes back to the Properties value when game mode ends. |


