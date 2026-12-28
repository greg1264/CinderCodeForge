# Aim ahead of a moving target
tags: lead, predict, projectile, bullet speed, moving target, aim, flight time, shoot
about: Where the target will be when the projectile gets there.
status: from the user's own working code (Components/Turret.cpp)
---
```cpp
Vec3 point = pTarget->GetWorldPos() + Vec3(0.0f, 0.0f, m_ai.aimHeight);
pe_status_dynamics dynamics;
if (speed > 1.0f && pTarget->GetPhysics() != nullptr && pTarget->GetPhysics()->GetStatus(&dynamics))
{
	const float flightTime = (point - GetMuzzlePosition()).GetLength() / speed;
	point += dynamics.v * flightTime;
}
```

- Not for hitscan weapons (a ray hits at once).
- The aim point is the chest: the origin of a character is at his feet.
- A target in a vehicle has no speed of its own: take the parent's physics.
- Turn towards the point at a limited speed (degrees per second), not at once.
