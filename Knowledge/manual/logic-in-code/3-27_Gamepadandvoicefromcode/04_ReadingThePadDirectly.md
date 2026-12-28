# 3.27 Gamepad and voice from code: Reading the pad directly
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: Player Mouse Yaw, Climber, Aim Zoom and Simple UI Menu skip the action map: they are IInputEventListener and look at each SInputEvent.
status: reference (svfire manual v48)
---
### Reading the pad directly
Player Mouse Yaw, Climber, Aim Zoom and Simple UI Menu skip the action map: they are IInputEventListener and look at each SInputEvent. Do the same when a component should work with no binding. Return false, so the event still reaches everyone else.

```cpp
class CMyComponent : public IEntityComponent, public IInputEventListener
{
    virtual void Initialize() override { gEnv->pInput->AddEventListener(this); }
    // RemoveEventListener(this) in OnShutDown and the destructor
    virtual bool OnInputEvent(const SInputEvent& event) override;
    float m_stickX = 0.0f;
};
```

```cpp
bool CMyComponent::OnInputEvent(const SInputEvent& event)
{
    if (!gEnv->IsGameOrSimulation() || event.deviceType != eIDT_Gamepad)
        return false;
    if (event.keyId == eKI_XI_ThumbRX)                  // axis: keep it
        m_stickX = event.value;
    else if (event.keyId == eKI_XI_A && event.state == eIS_Pressed)
        Jump();
    return false;                                      // never eat it
}
```
