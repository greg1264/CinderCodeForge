# Walk around without getting stuck
tags: wander, patrol, roam, random point, stuck, idle walk, unreachable, give up
about: Pick a point near home, walk there, and give up when it doesn't work.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
const float angle = cry_random(0.0f, gf_PI2);
const float distance = cry_random(m_wanderMin, m_wanderMax);
Vec3 point = m_home + Vec3(cosf(angle), sinf(angle), 0.0f) * distance;
point.z = gEnv->p3DEngine->GetTerrainElevation(point.x, point.y);

// every frame while walking there
m_walkTime += frameTime;
const bool isMoving = m_navigator.IsMoving();
m_hasMoved |= isMoving;
const bool arrived  = m_hasMoved && !isMoving;
const bool noPath   = !m_hasMoved && m_walkTime > 2.0f;     // never started: can't be reached
const bool tooLong  = m_walkTime > 20.0f;
if (arrived || noPath || tooLong) StartWaiting(cry_random(2.0f, 6.0f));
```

- Points are measured from home, not from where it stands now. Otherwise it drifts out of the level over an hour.
- "Not moving" alone doesn't mean arrived: in the first frames it hasn't started yet.
- Only wander out of a calm action. A graph's Search or Hurt must not be replaced.
- GetTerrainElevation knows no buildings. For floors cast a ray down: cryengine/physics/FindTheGround.
