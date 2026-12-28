# Spawn a group in a circle, and despawn by distance
tags: group, wave, horde, circle, spread, spawn radius, despawn, distance, hysteresis, enemies, random
about: Even places round a circle on the ground, and two distances so it doesn't flicker.
status: from the user's own working code (Components/AISpawnZone.cpp)
---
```cpp
// evenly round the circle with a little jitter: nobody stands inside another's capsule
const float angle = (static_cast<float>(index) / static_cast<float>(std::max(1, count))) * gf_PI2 + (RandomUnit() - 0.5f) * 0.6f;
const float radius = count > 1 ? m_spawnRadius * (0.6f + 0.4f * RandomUnit()) : 0.0f;
Vec3 point = m_pEntity->GetWorldPos() + Vec3(cosf(angle) * radius, sinf(angle) * radius, 0.0f);
```

A random spot in a disc: `distance = radius * sqrtf(random)`. Without the root they bunch up in the middle. Then put each point on the ground (cryengine/physics/FindTheGround).

Spawn when the player comes near, remove when he is far:

```cpp
if (!m_groupActive && distance <= m_spawnDistance) SpawnAIGroup();
else if (m_groupActive && distance > std::max(m_despawnDistance, m_spawnDistance)) DespawnAIGroup();
```

- The despawn distance is never smaller than the spawn distance, or the group flickers in and out.
- Nothing spawns in the first half second of game mode: Sandbox is still resetting entities.
