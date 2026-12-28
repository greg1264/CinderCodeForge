# 1.21 AI that commits: Utility and Retreat
tags: that, commits, utility, and, retreat, character, svfire, manual, cryengine
about: Stops AI flipping between actions, and lets an AI pick Attack, Chase, Retreat or Hold by score: distance, health, ammo and allies.
status: reference (svfire manual v48)
---

# 1.21 AI that commits: Utility and Retreat
Stops AI flipping between actions, and lets an AI pick Attack, Chase, Retreat or Hold by score: distance, health, ammo and allies.

> **Quick start**
> 1. On the **Action Controller**, **Min Action Time** (0.75 s) keeps an action that long before it can switch.
> 2. On the **Navigator**, **Resume Margin** (0.75 m) stops the walk / idle flicker at Stopping Distance.
> 3. Add **Basic AI Utility** (AI Utilities) to the AI. It now picks the fight action by score.
> 4. In the AI's hit graph, call **Set Basic AI Health** (Health, Max Health) after damage.
> 5. Give the action graph a **Retreat** case, like Chase: it walks to the Target Position.


> **Tip**
> Tick **Debug Logging** on Basic AI Utility. Each time the choice changes the log shows all four scores, the distance, health, ammo and allies.


> **Common Mistake**
> Expecting a hurt AI to fall back with no Set Basic AI Health in the graph. Utility only knows the health the graph gives it, so it fights on at full health forever.


### It works if…

**It works if…**
- An AI at the edge of range no longer flickers between walk and idle.
- A hurt AI on its own backs off to Retreat Distance and shoots from there.
- With allies near, the same AI stays in the fight longer.

*Every setting and node is on the next pages: "1.21 AI that commits: Utility and Retreat: in detail".*

## 1.21 AI that commits: Utility and Retreat: in detail
Two parts. The first part works on every AI with no new component: an action is kept for a short time and movement waits for a margin, so nothing flips back and forth. The second part is Basic AI Utility, which takes over the Brain's automatic Chase and the Weapon's Auto Attack while there is a target.

### Part 1: no more flicker

| Property | What it does |
| --- | --- |
| Min Action Time (Action Controller) | Seconds an action is kept before the Brain, Weapon or Utility may switch it. Default 0.75; 0 is off. A request in the meantime is applied once the time is up. |
| Resume Margin (Navigator) | After stopping at Stopping Distance it moves again only once the destination is this many metres further. Default 0.75. |
| Resume Chase Margin (Basic AI Weapon) | Auto Attack: metres past Attack Range before it chases again. Default 2. |

Never delayed by Min Action Time: leaving Idle or Patrol, Chase to Attack, going to Hurt or Dead, and any graph Set Basic AI Action. Dead is only left when a graph says so.

### Part 2: Basic AI Utility
Every Think Interval, while the Brain has a target, it scores each choice from 0 to 1 and the highest wins. With no target the Brain wanders and idles as before. It never overrides Search, Hurt or Dead: those belong to the graph.

| Choice | Scores high when |
| --- | --- |
| Attack | The target is inside Attack Range. More with ammo and courage, less when hurt. |
| Chase | The target is out of range. Scaled by courage, less when hurt. |
| Retreat | Health is below Retreat Below Health; less with allies near. Once it is at Retreat Distance it mostly shoots from there. |
| Hold | A small floor (0.15): it stands still when nothing else wants to win. Shows as Idle. |

Courage = Aggression + Ally Courage x allies near (full at 3). Allies are team mates with a Basic AI Brain inside Ally Radius; a Neutral AI has none. The action it is already doing gets Current Action Bonus, so near-equal scores don't jitter, and Min Action Time still applies.
Cornered: a Retreat that has not moved for 2 seconds (no path, back to a wall) turns and fights for 4 seconds before it tries again.

### Settings

| Property | What it does |
| --- | --- |
| Enabled | Decide by score. Off: the Brain and Weapon decide as before. Default on. |


| Property | What it does |
| --- | --- |
| Think Interval | Seconds between decisions. Default 0.2. |
| Aggression | 0 to 1. High pushes in and keeps attacking; low hangs back. Default 0.6. |
| Ally Courage | 0 to 1 extra courage with allies near. Default 0.3. |
| Ally Radius | Metres. Default 12. |
| Retreat Below Health | 0 to 1 of max health. Below this it wants to fall back. 0 never retreats. Default 0.3. |
| Retreat Distance | Metres from the target it falls back to. Default 12. |
| Ammo Weight | 0 to 1. How much an empty or reloading gun lowers Attack. Default 0.6. |
| Current Action Bonus | Lead given to the action it is doing. Default 0.1. |
| Debug Logging | Print the scores whenever the choice changes. |


### Nodes

| Node and pins | What it does |
| --- | --- |
| **Set Basic AI Health** ['m', 'In: Health, Max Health'] | Call after damage or healing. Max 0 keeps the last Max (100 if never given). |
| **Get Basic AI Health Fraction** ['m', 'Out: Health Fraction'] | Health / Max Health as last set, 0 to 1. |
| **Get Basic AI Utility Scores** ['m', 'Out: Scores'] | The last scores as text, for a log or debug display. |
| **Get Basic AI Utility Choice** ['m', 'Out: Action'] | The action that scored best last time. |
| **Set / Is Basic AI Utility Enabled** ['m', 'Enabled'] | Off hands the choice back to the Brain and Weapon. |
| **Set / Get AI Utility ...** ['m', 'Aggression, Ally Courage, Ally Radius,'] ['m', 'Retreat Below Health, Retreat Distance,'] ['m', 'Ammo Weight, Current Action Bonus, Think'] ['m', 'Interval'] | One pair per setting. |
| **Get Basic AI Action Time** | Seconds the current action has been running. |
| **Set / Get Basic AI Min Action Time** | Action Controller. |
| **Set / Get AI Navigator Resume** **Margin** | Navigator. |
| **Set / Get AI Weapon Resume Chase** **Margin** | Basic AI Weapon. |
| **Get AI Weapon Ammo Fraction** ['m', 'Out: Ammo'] | Clip / clip size, 0 to 1; a quarter of that while reloading; 1 with no gun. |

Every Set goes back to the Properties value when game mode ends. Basic AI Action has a new value, Retreat, added last, so saved Idle to Dead values keep their meaning.
From C++: CBasicAIUtilityComponent in GameTokenSchematyc.h has SetHealth, GetChoice, GetScore and Set / Get for every setting. The Action Controller, Navigator and Weapon have Set / Get for the new margins.

