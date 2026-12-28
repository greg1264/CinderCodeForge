# Who moves the character: code or animation?
tags: root motion, animation driven motion, locomotion, sliding feet, character stands still, velocity, setanimationdrivenmotion
about: Animation-driven movement against velocity, and why both together fail.
status: works like CRYENGINE 5.7's own default component (AdvancedAnimationComponent.h); not run in a game
---
| | Animation moves | Code moves |
|---|---|---|
| How | the root bone's movement is applied | SetVelocity on the controller |
| Good for | attacks, climbing, realistic walking | exact control, multiplayer |
| Trouble | speed is fixed by the clip | feet slide |

```cpp
m_pAnimation->SetAnimationDrivenMotion(false);       // CAdvancedAnimationComponent: code moves
m_pController->SetVelocity(direction * m_speed);
```

- Runs on the spot, or twice as fast: both are on, or neither.
- SetVelocity every frame, even with zero, cancels the animation's movement. Only call it while you drive.
- Sliding feet: match the playback speed to the real one, `speed / speedOfTheClip`.
- An in-place clip (no root movement) can't move anybody. That is a matter of the export.
