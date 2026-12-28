# Choose a target and stick to it
tags: target, nearest, enemy, hostile, flip flop, switch target, forget, aggro, search, team, turret, shoots the nearest enemy
about: The nearest one that can be seen, without jumping between two at the same distance.
status: from the user's own working code (Components/Turret.cpp)
---
```cpp
// distance first: the sight check casts a ray, so only for one that would win
if (distanceSq <= nearestSq && IsTargetCandidate(pCandidate) && CanSee(pCandidate))
{
	nearestSq = distanceSq;
	nearest = pCandidate->GetId();
}
```

Keep the current one unless there is a good reason:

```cpp
// out of sight gives way to one in sight; one in sight only to a clearly nearer one
if (kept == INVALID_ENTITYID || !keptSeen || spottedDistance < keptDistance * 0.7f) chosen = spotted;
```

- Keep it for a few seconds after it goes out of sight (Forget After), so a moment behind a pillar doesn't end the fight.
- Search on a timer, aim every frame.
- Send "target lost" before "target found".
- Hostile = CGameplayTeamComponent on both, not Neutral, not the same team. Hidden, dead and garbage entities are no candidates.
