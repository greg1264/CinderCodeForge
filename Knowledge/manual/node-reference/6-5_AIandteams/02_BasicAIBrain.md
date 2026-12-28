# 6.5 AI and teams: Basic AI Brain
tags: and, teams, node-reference, svfire, manual, cryengine
about: C++: CBasicAIBrainComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Basic AI Brain
**C++:** CBasicAIBrainComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicAIBrainComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Basic AI Enabled** ['m', 'In: Enabled'] | Turns the brain on or off; off also drops the target. |
|  |  |
| **Is Basic AI Enabled** ['m', 'Out: Enabled'] | True while the brain is on. |
|  |  |
| **Basic AI Search Now** ['m', 'Out: Target Entity'] | Looks for the nearest hostile now instead of waiting for the next search, and gives the target (empty when none). |
|  |  |
| **Set Basic AI Target** ['m', 'In: Entity'] ['m', 'Out: Accepted'] | Makes Entity the target. Accepted is false when Entity isn't hostile; an empty Entity clears the target. |
|  |  |
| **Clear Basic AI Target** ['m', 'No pins'] | Drops the current target. |
|  |  |
| **Get Basic AI Target** ['m', 'Out: Target Entity'] | The current target; empty when there is none. |
|  |  |
| **Has Basic AI Target** ['m', 'Out: Has Target'] | True while there is a target and it still exists. |
|  |  |
| **Get Basic AI Target Position** ['m', 'Out: Target Position'] | Where the target is; 0,0,0 with no target. |
|  |  |
| **Get Basic AI Target Distance** ['m', 'Out: Distance'] | Metres to the target; -1 with no target. |
|  |  |
| **Alert Basic AI Allies** ['m', 'Out: Count'] | Tells allies on its team within Alert Radius that have no target about its current one. Happens by itself when it spots a target; use this for anything else, e.g. on being shot. Count is how many joined in. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set AI Brain Search Radius** ['m', 'In: Search Radius'] | How far it looks for hostile targets, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Brain Search Radius** ['m', 'Out: Search Radius'] | Current Search Radius. |
|  |  |
| **Set AI Brain Search Interval** ['m', 'In: Search Interval'] | Seconds between target searches. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Brain Search Interval** ['m', 'Out: Search Interval'] | Current Search Interval. |
|  |  |
| **Set AI Brain Chase Speed** ['m', 'In: Chase Speed'] | Speed it chases a target at, for chases started after this. Back to the Properties value when game mode ends. |
|  |  |
| **Get AI Brain Chase Speed** ['m', 'Out: Chase Speed'] | Current Chase Speed. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Basic AI Target Found** ['m', 'Pins: Target Entity, Target Team, Target'] ['m', 'Position, Distance'] | Sent when Basic AI Brain acquires the nearest hostile entity. |
| **Basic AI Target Lost** ['m', 'Pins: Target Entity'] | Sent when the current hostile target is cleared or replaced. |
| **Basic AI Alerted** ['m', 'Pins: Target Entity, Alerted By'] | An ally within its Alert Radius spotted a target and passed it on. Basic AI Target Found follows as usual. |
