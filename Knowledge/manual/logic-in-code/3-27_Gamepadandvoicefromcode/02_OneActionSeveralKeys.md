# 3.27 Gamepad and voice from code: One action, several keys
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: BindAction adds one key each time it runs.
status: reference (svfire manual v48)
---
### One action, several keys

```cpp
m_pInputComponent->RegisterAction("player", "walkforward",
    [this](int activationMode, float value)
    {
        HandleInputFlagChange(EInputFlag::MoveForward,
                              (EActionActivationMode)activationMode);
    });
m_pInputComponent->BindAction("player", "walkforward",
                              eAID_KeyboardMouse, EKeyId::eKI_W);
m_pInputComponent->BindAction("player", "walkforward",
                              eAID_XboxPad, EKeyId::eKI_XI_ThumbLUp);
```
BindAction adds one key each time it runs. RegisterAction gives the name its one callback. Since the engine change, registering the same name again only swaps the callback and keeps the keys; the stock code dropped them. BindAction does not register: an unregistered name gives the console warning "Tried to bind input component action ... without registering it first".

| Call | What it does |
| --- | --- |
| RegisterAction(group, name, callback) | Makes the action map and the action if missing, and sets the callback: void(int activationMode, float value). |
| BindAction(group, name, device, keyId, onPress, onRelease, onHold) | Adds a key. Device: eAID_KeyboardMouse, eAID_XboxPad or eAID_PS4Pad. The three bools default to true. Enables the action map. |
