# 3.9 The character in code instead: Moving on Update
tags: the, character, code, instead, logic-in-code, svfire, manual, cryengine
about: Everything in that block has a counterpart in Section 1.
status: reference (svfire manual v48)
---
### Moving on Update

```cpp
case Cry::Entity::EEvent::Update:
{
    const float frameTime = event.fParam[0];
    const float moveSpeed = 20.5f;
    Vec3 velocity = ZERO;
```

```cpp
    if (m_inputFlags & EInputFlag::MoveForward) velocity.y += moveSpeed * frameTime;
    if (m_inputFlags & EInputFlag::MoveBack)    velocity.y -= moveSpeed * frameTime;
```

```cpp
    Matrix34 transformation = m_pEntity->GetWorldTM();
    transformation.AddTranslation(transformation.TransformVector(velocity));
```

```cpp
    Ang3 ypr = CCamera::CreateAnglesYPR(Matrix33(transformation));
    ypr.x += m_mouseDeltaRotation.x * 0.002f;
    ypr.y += m_mouseDeltaRotation.y * 0.002f;
    ypr.z = 0;                       // no roll
    transformation.SetRotation33(CCamera::CreateOrientationYPR(ypr));
```

```cpp
    m_mouseDeltaRotation = ZERO;     // used this frame
    m_pEntity->SetWorldTM(transformation);
}
break;
```
Everything in that block has a counterpart in Section 1. **velocity** multiplied by frame time is what the FMove functions do with their speed variable; the yaw/pitch arithmetic is what Player Mouse Yaw and Local Camera Pitch do, including zeroing roll so the body never tips; and clearing the mouse delta each frame is why the components read the mouse themselves rather than being asked twice.
In svfire, **InitializeLocalPlayer** is deliberately left empty. The template created a camera, input and audio listener here, and in the launcher that entity spawns after the level's own entities, so its camera activated last and stole the view from the player placed in the level. The entity is still spawned for the network bookkeeping; it just owns nothing.
