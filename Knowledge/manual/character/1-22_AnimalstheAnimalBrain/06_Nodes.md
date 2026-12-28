# 1.22 Animals: the Animal Brain: Nodes
tags: animals, the, animal, brain, character, svfire, manual, cryengine
about: Nodes: Node and pins, Get Animal State / State Name / Other, **Is Animal Dead** ['m', 'Out: Dead'], Damage Animal, Kill Animal / Revive Animal, Fraction, Animal Flee From / Animal Attack Entity
status: reference (svfire manual v48)
---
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
