# A sleeping body ignores you
tags: sleep, asleep, awake, wake, pe_action_awake, ignores, doesn't move, stuck, first push, gravity change
about: Physics puts still bodies to sleep. After that a new gravity or a pedal does nothing until you wake it.
status: from the user's own working code (Components/Race.cpp, Components/RadialGravity.cpp)
---
```cpp
pe_status_awake status;
if (pPhysics->GetStatus(&status) == 0)      // 0 = asleep
{
	pe_action_awake awake;
	awake.bAwake = 1;
	pPhysics->Action(&awake);
}
```

Wake it after changing its gravity (pe_simulation_params), and before driving a vehicle that stood still (pe_action_drive). Only when it is asleep: waking it every frame means it never rests.
