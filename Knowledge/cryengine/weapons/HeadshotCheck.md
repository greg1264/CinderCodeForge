# Was it a headshot?
tags: headshot, head, bone, joint, critical hit, damage, hit position, skeleton, capsule
about: Measure how close the shot's line passes to the head joint; the hit point alone is not enough.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
The ray hits the outside of the movement capsule, which is wider than the head. So follow the line of the shot on through the body and measure its closest pass to the head.

```cpp
bool GetHead(IEntity* pEntity, const char* szJoint, Vec3& head)
{
	for (int slot = 0; slot < pEntity->GetSlotCount(); ++slot)
	{
		ICharacterInstance* pCharacter = pEntity->GetCharacter(slot);
		if (pCharacter == nullptr || pCharacter->GetISkeletonPose() == nullptr) continue;
		const int joint = pCharacter->GetIDefaultSkeleton().GetJointIDByName(szJoint);
		if (joint < 0) continue;
		head = pEntity->GetSlotWorldTM(slot) * pCharacter->GetISkeletonPose()->GetAbsJointByID(joint).t;
		return true;
	}
	return false;
}

bool IsHeadshot(const Vec3& head, const Vec3& hitPos, const Vec3& shotDirection, float headRadius)
{
	const float along = clamp_tpl((head - hitPos).Dot(shotDirection), 0.0f, 1.5f);   // 1.5 m into the body
	return (hitPos + shotDirection * along - head).GetLength() <= headRadius;
}
```

- `shotDirection` must be normalized.
- The head joint sits at the neck end of the head. Add a small height offset to reach the middle.
- No headshots at all: the joint name differs per skeleton. Log it once when GetJointIDByName gives -1.
- For a projectile the direction is `pCollision->vloc[index]`, its speed at the hit.
