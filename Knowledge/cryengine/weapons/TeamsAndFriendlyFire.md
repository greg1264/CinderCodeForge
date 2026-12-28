# Teams: who may hurt whom
tags: team, friendly fire, hostile, neutral, faction, enemy, ally, relationship, damage check, hurt each other, enemies
about: Compare two teams in one function and let the target decide about the hit.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
enum class ETeam { Neutral, Player, Enemy };

bool IsHostile(ETeam a, ETeam b)
{
	return a != ETeam::Neutral && b != ETeam::Neutral && a != b;     // neutral never fights
}

ETeam TeamOf(EntityId id)
{
	IEntity* pEntity = gEnv->pEntitySystem->GetEntity(id);
	const CTeamComponent* pTeam = pEntity != nullptr ? pEntity->GetComponent<CTeamComponent>() : nullptr;
	return pTeam != nullptr ? pTeam->GetTeam() : ETeam::Neutral;      // no component = neutral
}
```

- One place decides, and everything asks it: rays, projectiles, explosions, the AI's search for a target.
- The attacker is the holder of the weapon. Passing the weapon's id gives Neutral, and every hit is refused.
- Doors, crates and animals can be hit by anyone. Check for those before the team check.
- A team changed during play goes back to the Properties value when game mode ends, see cryengine/lifecycle/SetNodesUndoThemselves.
- Hits "do nothing"? Log attacker team and target team on refusal. That line finds it in seconds.
