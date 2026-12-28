# Turn a character towards something
tags: turn, face, yaw, rotate, look at, atan2, shortest way, spin, turn speed, heading
about: Yaw from a direction, the short way round, at a turn speed in degrees per second.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
void TurnTowards(IEntity* pEntity, Vec3 face, float degreesPerSecond, float frameTime)
{
	face.z = 0.0f;
	if (face.GetLengthSquared() < 0.0001f) return;             // no direction: keep the old one

	const float target = atan2f(-face.x, face.y);               // +Y is forward in CRYENGINE
	const float current = Ang3(pEntity->GetRotation()).z;
	float delta = target - current;
	while (delta > gf_PI)  delta -= gf_PI2;                     // the short way round
	while (delta < -gf_PI) delta += gf_PI2;
	if (fabs_tpl(delta) < DEG2RAD(0.5f)) return;                // not worth a physics update

	const float step = DEG2RAD(degreesPerSecond) * frameTime;
	pEntity->SetRotation(Quat::CreateRotationZ(current + clamp_tpl(delta, -step, step)));
}
```

What goes wrong:
- `atan2f(x, y)` or `atan2f(y, x)` turns the character to the wrong side. It is minus x first, then y.
- Without the two while lines it spins almost a full circle when the angle passes 180 degrees.
- SetRotation every frame disturbs a character controller. Skip tiny turns, or turn only the model: cryengine/animation/TurnOnlyTheModel.
- The model looks sideways: it was made facing another axis. Add a fixed yaw offset in degrees.
