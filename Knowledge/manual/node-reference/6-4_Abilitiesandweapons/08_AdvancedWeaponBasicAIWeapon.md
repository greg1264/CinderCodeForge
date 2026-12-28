# 6.4 Abilities and weapons: Advanced Weapon, Basic AI Weapon
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: From C++: CBasicWeaponComponent::SetAimOverride, CAdvancedWeaponComponent and CBasicAIWeaponComponent in GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Advanced Weapon

| Node and pins | What it does |
| --- | --- |
| **Set / Get Advanced Weapon Team Raycast** **Hits** ['m', 'Team Raycast Hits'] | On: each shot casts a ray and hands what it hits to that entity's Team Raycast Hit Listener. For AI weapons. |


### Basic AI Weapon

| Node and pins | What it does |
| --- | --- |
| **Set AI Weapon Resume Chase Margin** ['m', 'In: Resume Chase Margin'] | Metres past Attack Range before Auto Attack chases again (chapter 1.21). |

From C++: CBasicWeaponComponent::SetAimOverride, CAdvancedWeaponComponent and CBasicAIWeaponComponent in GameTokenSchematyc.h.
