# 1.21 AI that commits: Utility and Retreat: Nodes
tags: that, commits, utility, and, retreat, character, svfire, manual, cryengine
about: Every Set goes back to the Properties value when game mode ends.
status: reference (svfire manual v48)
---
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
