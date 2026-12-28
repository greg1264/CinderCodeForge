# 4.16 Taking hits: the player's side
tags: taking, hits, the, player, side, logic-in-schematyc, svfire, manual, cryengine
about: The player's damage graph: an enemy's shot takes health off, and with no health left the keys stop.
status: reference (svfire manual v48)
---

# 4.16 Taking hits: the player's side
The player's damage graph: an enemy's shot takes health off, and with no health left the keys stop.

> **Quick start**
> 1. On mplayer, a **Team Raycast Hit Listener** with Enabled ticked (chapter 1.16).
> 2. In a graph: **Team Raycast Hit**, then a **Switch [String]** on Attacker Team Name with a **Team2** case.
> 3. **Get Int** the health token and **Subtract** the damage.
> 4. A **Signal Gate** (health gate) decides whether to write it: **Set Int** only runs from its open side.
> 5. Then check it: **Set Player Input Enabled** switches the keys off when health has run out.


> **Tip**
> Wire Damage into Subtract's B and every gun hurts by its own Damage, instead of one typed number.


> **Common Mistake**
> A Switch case named after what the team means, such as enemy. Attacker Team Name only ever says Neutral, Team1 or Team2, so an enemy case never runs.


### It works if…

**It works if…**
- A Log on the Team2 case prints once per enemy hit.
- The health token goes down by the damage on every hit.
- With no health left, the move keys stop.

*Every setting and node is on the next pages: "4.16 Taking hits: the player's side: in detail".*

## 4.16 Taking hits: the player's side: in detail
One comment box on mplayer, player hit damage. It is the gate pattern of chapter 4.5 joined to the token nodes of chapter 4.2. The AI's side of the same hit is figure 1.37.

| Nodes | What they do |
| --- | --- |
| Team Raycast Hit | Arrives only when the shooter's Gameplay Team is hostile to the player's. Carries Damage, Attacker Entity, both teams as values and as text, and where it hit. |
| Switch [String] on Attacker Team Name | Team2 goes on. The text is always Neutral, Team1 or Team2. |
| Get Int, Subtract | Reads health and takes the damage off. |
| GreaterThanOrEqual, health gate::Signal Gate Input | Open is true while the new health is still at or above B, so health never goes below it. |
| health gate::Signal Gate Out, Branch, Set Int | True writes the new health. |
| Check Int, Get Int, GreaterThanOrEqual, Set Player Input Enabled | Enabled is whether health is still at or above B: the action map goes off when it runs out. Two Play Base Animation nodes follow, with their clips in Animation File. |
| Token names, the limits and the clips are typed into the nodes, so they do not show in the figure. Set Player Input Enabled's Action Map is the player's map, usually inputbindings. |  |


