# 3.24 AI enemies and teams from code: When the player dies, No Set yet
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: False back means there is no action map with that name; the console warns once per name.
status: reference (svfire manual v48)
---
### When the player dies

```cpp
Nodes::Input::SetPlayerInputEnabled("inputbindings", false);   // death cam
// ... respawn menu or timer ...
Nodes::Input::SetPlayerInputEnabled("inputbindings", true);    // respawn
```

```cpp
const bool on = Nodes::Input::IsPlayerInputEnabled("inputbindings");
```
False back means there is no action map with that name; the console warns once per name. A menu opened meanwhile still works, and leaving game mode puts input back.

### No Set yet
• **Properties only.** Brain: Automatic Team, Auto Command Actions, Debug Logging. The Navigator and
Action Controller settings. Team Raycast Hit Listener's Enabled and Debug Logging. • **Public, not put back.** Basic AI Weapon's Enabled, Auto Attack, Muzzle Height and Reload When Empty can be written from C++, but a change stays after game mode ends.
