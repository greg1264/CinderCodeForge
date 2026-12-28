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
