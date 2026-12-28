# 3.9 The character in code instead: Keys, in one place
tags: the, character, code, instead, logic-in-code, svfire, manual, cryengine
about: RegisterAction gives an action name a callback; BindAction ties a key to it.
status: reference (svfire manual v48)
---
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
