# 3.24 AI enemies and teams from code: Hits with no gun
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: The listener does the team check, so code can land a hit from anything: a melee swing, a trap, an explosion.
status: reference (svfire manual v48)
---
### Hits with no gun
The listener does the team check, so code can land a hit from anything: a melee swing, a trap, an explosion. Pass the character as the attacker, not its weapon, which has no team. True means the hit was taken: the target's graph and any C++ listener got Team Raycast Hit with that Damage.

```cpp
auto* pListener = pVictim->GetComponent<CTeamRaycastHitListenerComponent>();
if (pListener != nullptr)
{
    const bool landed = pListener->ReceiveRaycastHit(attackerId, 25.0f,
                                    hitPosition, hitNormal, distance);
    // false: same side, Neutral, no Gameplay Team, or Enabled off
}
```

```cpp
// The player's own gun: hand over the last Screen Raycast hit
pRaycast->SendLastTeamRaycastHit(10.0f);
```
