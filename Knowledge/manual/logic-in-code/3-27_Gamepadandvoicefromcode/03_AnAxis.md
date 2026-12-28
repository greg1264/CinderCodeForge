# 3.27 Gamepad and voice from code: An axis
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: An axis only calls back while it moves.
status: reference (svfire manual v48)
---
### An axis

```cpp
m_pInputComponent->RegisterAction("player", "walk",
    [this](int activationMode, float value)
    {
        m_walkAxis = value;   // -1 back .. 1 forward, 0 at the centre
    });
m_pInputComponent->BindAction("player", "walk", eAID_XboxPad,
                              EKeyId::eKI_XI_ThumbLY,
                              false, false, true);   // hold events only
```
An axis only calls back while it moves. Keep the last value and use it every frame.
