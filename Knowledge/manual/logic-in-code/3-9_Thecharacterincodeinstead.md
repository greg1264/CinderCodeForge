# 3.9 The character in code instead
tags: the, character, code, instead, logic-in-code, svfire, manual, cryengine
about: Move and turn the player from C++ rather than graphs.
status: reference (svfire manual v48)
---

# 3.9 The character in code instead
Move and turn the player from C++ rather than graphs.

> **Quick start**
> 1. Get the **Input** and **Camera** components in CPlayerComponent.
> 2. **RegisterAction** and **BindAction** for each key.
> 3. Press sets a flag, release clears it.
> 4. In Update: speed times frame time, then **SetWorldTM**.


> **Tip**
> Code when it is reused or heavy. A graph when it is for one entity, or still being tried out.


> **Common Mistake**
> svfire leaves **InitializeLocalPlayer** empty on purpose. Its camera would steal the view from the player in the level.


### It works if…

**It works if…**
- W moves the player, the mouse turns him, and he never rolls.

*Every setting and node is on the next pages: "3.9 The character in code instead: in detail".*

## 3.9 The character in code instead: in detail
Section 1 drives the character from graphs. The same work can be done entirely in C++, and the Blank template's **CPlayerComponent** is where the engine expects it: it creates the camera, registers the keys, and moves the entity in its Update.

```cpp
// header
#include <DefaultComponents/Input/InputComponent.h>
#include <DefaultComponents/Cameras/CameraComponent.h>
```

```cpp
Cry::DefaultComponents::CInputComponent*  m_pInputComponent  = nullptr;
Cry::DefaultComponents::CCameraComponent* m_pCameraComponent = nullptr;
```

### Keys, in one place
**RegisterAction** gives an action name a callback; **BindAction** ties a key to it. It is the same action map the graphs use, so C++ and Schematyc can register actions side by side.

```cpp
m_pInputComponent = m_pEntity->GetOrCreateComponent<CInputComponent>();
```

```cpp
m_pInputComponent->RegisterAction("player", "moveforward",
    [this](int activationMode, float value)
    {
        HandleInputFlagChange(EInputFlag::MoveForward,
                              (EActionActivationMode)activationMode);
    });
m_pInputComponent->BindAction("player", "moveforward",
                              eAID_KeyboardMouse, EKeyId::eKI_W);
```
The callback fires on press and on release, which is why the flag helper takes the activation mode: press sets the bit, release clears it. That bitfield is the code version of the Boolean variables in chapter 1.3, and it holds two directions at once for the same reason.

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

### Which way round to do it

| Do it in code when | Do it in a graph when |
| --- | --- |
| The same logic is wanted on many entities, or in many projects. | It belongs to one entity in one level. |
| It runs every frame over a lot of things, or the maths is long. | It is a handful of steps and reads better as a picture. |
| It needs engine interfaces a graph has no node for. | The nodes for it already exist. |
| The behaviour is settled and unlikely to change much. | It is still being tried out: a graph edit costs seconds, a rebuild costs minutes. |
| The two mix freely, and the usual shape of a project this size is the one svfire has: the heavy and reusable parts in C++, exposed as a small set of well-named nodes, and the decisions about this particular character and this particular menu left in graphs. |  |


