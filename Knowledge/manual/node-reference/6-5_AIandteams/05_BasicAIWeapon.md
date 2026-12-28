# 6.5 AI and teams: Basic AI Weapon
tags: and, teams, node-reference, svfire, manual, cryengine
about: C++: CBasicAIWeaponComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Basic AI Weapon
**C++:** CBasicAIWeaponComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAIWeaponComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Basic AI Firing** ['m', 'Out: Firing'] | True while the AI is holding the trigger. |
|  |  |
| **Get Basic AI Shots Fired** ['m', 'Out: Shots'] | Rounds this AI has fired since spawning. |
|  |  |
| **Get Basic AI Weapon** ['m', 'Out: Weapon'] | The weapon entity this AI holds, spawned from Weapon Class or attached from a graph; no entity while it has none. |
|  |  |
| **Set AI Weapon Accuracy** ['m', 'In: Accuracy'] | Fraction of shots aimed true: 1 is perfect, 0.5 is half. A difficulty setting. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Accuracy** ['m', 'Out: Accuracy'] | Current Accuracy. |
|  |  |
| **Set AI Weapon Miss Spread** ['m', 'In: Miss Spread'] | Degrees a deliberately missed shot is thrown off by. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get AI Weapon Miss Spread** ['m', 'Out: Miss Spread'] | Current Miss Spread. |
|  |  |
| **Set AI Weapon Attack Range** ['m', 'In: Attack Range'] | Furthest distance the AI opens fire from, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Attack Range** ['m', 'Out: Attack Range'] | Current Attack Range. |
|  |  |
| **Set AI Weapon Trigger Pulse** ['m', 'In: Trigger Pulse'] | Seconds between trigger pulls; 0 holds the trigger down. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Trigger Pulse** ['m', 'Out: Trigger Pulse'] | Current Trigger Pulse. |
|  |  |
| **Set AI Weapon Aim Height** ['m', 'In: Aim Height'] | How far above the target's origin it aims, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Weapon Aim Height** ['m', 'Out: Aim Height'] | Current Aim Height. |
|  |  |
