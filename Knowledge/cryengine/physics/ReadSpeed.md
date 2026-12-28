# How fast is it moving?
tags: speed, velocity, pe_status_dynamics, moving, still, underwater, submerged, spin, angular velocity, pe_status_living, km/h, vehicle speed
about: Read speed, spin and how deep a body is under water; living characters use another struct.
status: names checked against the CRYENGINE 5.7 headers (physinterface.h); written for this note, not run in a game
---
```cpp
pe_status_dynamics dynamics;
if (pPhysics->GetStatus(&dynamics))
{
	const float metresPerSecond = dynamics.v.GetLength();
	const float kilometresPerHour = metresPerSecond * 3.6f;
	const bool inWater = dynamics.submergedFraction > 0.1f;     // 0 to 1
	const bool still = dynamics.v.GetLengthSquared() < 0.01f && dynamics.w.GetLengthSquared() < 0.01f;
}

pe_status_living living;                                         // characters only
if (pPhysics->GetType() == PE_LIVING && pPhysics->GetStatus(&living))
{
	const bool inTheAir = living.bFlying != 0;
	const Vec3 platformSpeed = living.velGround;                  // what the character stands on
}
```

- GetStatus gives 0 when the body can't answer that question (a static mesh has no speed).
- Entities moved with SetPos have no physics speed. Measure those yourself: (new position - old position) / frame time.
- Speed forward only: `dynamics.v.Dot(pEntity->GetForwardDir())`, negative when it rolls back.
