# 6.5 AI and teams: Basic AI Action Controller
tags: and, teams, node-reference, svfire, manual, cryengine
about: C++: CBasicAIActionControllerComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Basic AI Action Controller
**C++:** CBasicAIActionControllerComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAIActionControllerComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Basic AI Action** ['m', 'In: Action'] ['m', 'Out: Changed'] | Switches to Action and sends Basic AI Action Changed. Changed is false when it was already that action. |
|  |  |
| **Set Basic AI Action By Name** ['m', 'In: Action Name'] ['m', 'Out: Accepted'] | Accepts Idle, Patrol/Walk, Chase/Run/Follow, Search, Attack/Fire/Shoot, Hurt/Hit, or Dead/Death. |
|  |  |
| **Set Basic AI Action With Data** ['m', 'In: Action, Target Entity, Target Position,'] ['m', 'Movement Speed'] ['m', 'Out: Sent'] | Sets action, target Entity, destination, and speed, then always broadcasts the shared action signal. |
|  |  |
| **Send Current Basic AI Action** ['m', 'No pins'] | Sends Basic AI Action Changed again with the current action. |
|  |  |
| **Get Basic AI Action** ['m', 'Out: Action'] | The current action. |
|  |  |
| **Get Basic AI Action Name** ['m', 'Out: Action Name'] | The current action as text, e.g. Chase. |
|  |  |
| **Is Basic AI Action** ['m', 'In: Action'] ['m', 'Out: Matches'] | True when the current action is Action. |
|  |  |
| **Set Basic AI Action Target** ['m', 'In: Target Entity'] | The target entity sent with each action. |
|  |  |
| **Get Basic AI Action Target** ['m', 'Out: Target Entity'] | The target entity sent with each action. |
|  |  |
| **Set Basic AI Action Target Position** ['m', 'In: Target Position'] | The target position sent with each action. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Basic AI Action Target Position** ['m', 'Out: Target Position'] | The target position sent with each action. |
|  |  |
| **Set Basic AI Action Movement** **Speed** ['m', 'In: Movement Speed'] | The movement speed sent with each action; below 0 becomes 0. |
|  |  |
| **Get Basic AI Action Movement** **Speed** ['m', 'Out: Movement Speed'] | The movement speed sent with each action. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Basic AI Action Changed** ['m', 'Pins: Action, Action Name, Target Entity,'] ['m', 'Target Position, Movement Speed'] | One action command shared by Schematyc navigation, animation, weapons, and effects. |
