# 6.5 AI and teams: Basic AI Navigator
tags: and, teams, node-reference, svfire, manual, cryengine
about: C++: CBasicAINavigatorComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Basic AI Navigator
**C++:** CBasicAINavigatorComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAINavigatorComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Basic AI Navigation Enabled** ['m', 'In: Enabled'] | Off stops moving; on asks for a fresh path. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Basic AI Navigation Action** ['m', 'In: Action, Target Entity, Target Position,'] ['m', 'Movement Speed'] | Consumes Basic AI Action Changed and drives the stock AI Navigation Agent. |
|  |  |
| **Stop Basic AI Navigation** ['m', 'No pins'] | Stops moving now. |
|  |  |
| **Is Basic AI Moving** ['m', 'Out: Moving'] | True while navigation is driving the character. |
|  |  |
| **Force Basic AI Repath** ['m', 'No pins'] | Asks for a fresh path now instead of waiting for the next repath. |
|  |  |
| **Set AI Navigator Speed Scale** ['m', 'In: Speed Scale'] | Multiplier on movement speed: below 1 is slower. A difficulty setting. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Navigator Speed Scale** ['m', 'Out: Speed Scale'] | Current Speed Scale. |
|  |  |
| **Set AI Navigator Turn Speed** ['m', 'In: Turn Speed'] | Degrees per second it turns to face its way; 0 leaves rotation alone. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Navigator Turn Speed** ['m', 'Out: Turn Speed'] | Current Turn Speed. |
|  |  |
| **Set AI Navigator Stopping Distance** ['m', 'In: Stopping Distance'] | How far from its destination it stops, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Navigator Stopping Distance** ['m', 'Out: Stopping Distance'] | Current Stopping Distance. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Started Moving** ['m', 'No pins'] | The agent has begun moving under navigation. |
| **Stopped Moving** ['m', 'No pins'] | The agent has stopped moving under navigation. |
