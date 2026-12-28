# Characters: in the air, pause, move
tags: character, living, pe_living, in air, flying, falling, jump, capsule, pause physics, cutscene, ladder, pe_player_dynamics, pe_status_living
about: Ask whether a character is in the air, and hold him still without taking his capsule away.
status: from the user's own working code (Components/Climb.cpp)
---
In the air?

```cpp
pe_status_living status;
const bool airborne = pPhysics->GetStatus(&status) != 0 && status.bFlying != 0;
```

Pause him (ladder, cutscene) but keep the capsule, so rays still hit him and SetPos moves it:

```cpp
pe_player_dynamics dynamics;
dynamics.bActive = 0;            // no gravity, no ground, no steps
pPhysics->SetParams(&dynamics);

pe_action_move move;
move.dir = Vec3(ZERO);
move.iJump = 1;                  // at once: drops the fall or jump speed now
pPhysics->Action(&move);
```

Back on: bActive = 1, the same move once, then SetPos to a spot a millimetre up, so the physics comes along.

- m_pEntity->EnablePhysics(false) takes the capsule away: nothing can hit him.
- Whoever paused it must switch it on again on every way out: dropped, died, target removed, game mode ended.
