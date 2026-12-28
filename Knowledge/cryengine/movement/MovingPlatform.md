# Elevator, lift, moving platform with floors
tags: elevator, lift, platform, floor, floors, floor height, number of floors, call, shaft, moving platform, rider, floating, bobs up and down
about: Several stops at even heights: which floor it is on, what happens when it is called while it moves.
status: from the user's own working code (Components/Elevator.cpp)
---
Floor 0 is where the entity was placed. Floor N is N * Floor Height above it. Store the target floor, and mark "on no floor" while it moves:

```cpp
void CElevatorComponent::GoToFloor(int32 floor)
{
	if (!m_bEnabled || m_floorCount < 1) return;
	m_targetFloor = std::max(0, std::min(floor, m_floorCount - 1));   // out of range = first / last
}

void CElevatorComponent::Move(float frameTime)
{
	if (m_currentFloor == m_targetFloor) return;
	const Vec3 pos = m_pEntity->GetPos();
	const float targetZ = m_basePos.z + m_targetFloor * m_floorHeight;
	const float direction = targetZ > pos.z ? 1.0f : -1.0f;
	const float newZ = pos.z + direction * std::max(0.0f, m_speed) * frameTime;
	if ((direction > 0.0f && newZ >= targetZ) || (direction < 0.0f && newZ <= targetZ))
	{
		m_pEntity->SetPos(Vec3(pos.x, pos.y, targetZ));   // exactly on the floor
		m_currentFloor = m_targetFloor;
		SendFloorReached();
	}
	else
	{
		m_pEntity->SetPos(Vec3(pos.x, pos.y, newZ));
		m_currentFloor = -1;   // between floors
	}
}
```

What goes wrong (seen in a real run):
- Without `m_currentFloor = -1`: sent to 2 and called back to 0 on the way, it stops between floors, because 0 still counts as "here".
- A negative Speed runs away from the target for ever: clamp it to 0.
- Floor numbers are int32 pins, not float.
- Not tested yet: a player standing on a platform moved with SetPos. Test going down as well as up, and tell the user to.
