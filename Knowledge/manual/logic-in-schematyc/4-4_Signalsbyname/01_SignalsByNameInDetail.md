# 4.4 Signals by name: Signals by name: in detail
tags: signals, name, logic-in-schematyc, svfire, manual, cryengine
about: A class signal cannot cross entities, and wiring entity IDs about to reach another graph gets fragile quickly.
status: reference (svfire manual v48)
---
## 4.4 Signals by name: in detail
A class signal cannot cross entities, and wiring entity IDs about to reach another graph gets fragile quickly. Signals by name are the way round it: one global signal per name. The sender types the name; every graph that added the receiver for that name hears it. Each receiver is its own node, labelled with its name, so a graph says what it answers.
There are 51 names. They ignore case, spaces and underscores: **player action**, **PlayerAction** and **player_action** are the same.

| Name typed | Name typed | Name typed |
| --- | --- | --- |
| interact | use | attack |
| vehicle | raycast | damage |
| heal | death | spawn |
| respawn | pickup | drop |
| equip | unequip | reload |
| fire | ammo | weapon |
| door | open | close |
| lock | unlock | switch |
| trigger | activate | deactivate |
| enter | exit | alert |
| aggro | target | ui |
| hud | menu | score |
| objective | checkpoint | save |
| load | sound | music |
| effect | animation | ability |
| mana | health | inventory |
| dialogue | quest | player action |
| Each receiver is the name with Signal after it: vehicle is **Vehicle Signal**, ui is **UI Signal**, player action is **Player Action Signal**. **Any Signal By Name** fires for every one, with the Name on a pin, for a graph that works the name out at run time. |  |  |
