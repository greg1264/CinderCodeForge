# 1.22 Animals: the Animal Brain: From C++, Signals
tags: animals, the, animal, brain, character, svfire, manual, cryengine
about: CAnimalBrainComponent in Components/AnimalBrain.h has every node as a function and Set / Get for every group (SetSenses, SetFlee ...).
status: reference (svfire manual v48)
---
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
