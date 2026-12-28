# Keyboard, mouse and gamepad input in a component (IInputEventListener)
tags: input, keyboard, mouse, gamepad, key, keys, press, presses, pressed, key press, key pressed, mouse button, mouse wheel, iinputeventlistener, oninputevent, eki_, eis_pressed, eis_released, action map, iactionmap, controls, hold, toggle
about: Listen to raw input in a component, with press/release, and respect a disabled action map.
status: built and working in svfire (Components/AimZoom.h + AimZoom.cpp (svfire, built and working), trimmed)
---
- Derive from IInputEventListener as well as IEntityComponent, override OnInputEvent.
- AddEventListener in Initialize, RemoveEventListener in the destructor. Keep a bool so you never add twice (Initialize runs again on property edits).
- event.keyId (eKI_Mouse2, eKI_MouseWheelUp, eKI_Space, eKI_E, eKI_XI_TriggerLBtn...), event.state (eIS_Pressed / eIS_Released / eIS_Down), event.deviceType (eIDT_Mouse, eIDT_Keyboard, eIDT_Gamepad).
- Return false so other listeners still get the input.
- Input arrives in the editor too: check gEnv->IsGameOrSimulation().
- Always handle Released even when you ignore Pressed (menus), or a held state can get stuck.

```cpp
// .h
#include <CryInput/IInput.h>
class CAimZoomComponent final
    : public IEntityComponent
    , public IInputEventListener
{
public:
    virtual ~CAimZoomComponent();
    virtual void Initialize() override;
    virtual bool OnInputEvent(const SInputEvent& event) override;
private:
    void AttachInput();
    void DetachInput();
    bool m_inputAttached = false;
    bool m_holdToZoom = true;
};
```

```cpp
// .cpp
CAimZoomComponent::~CAimZoomComponent()
{
    DetachInput();   // never leave a listener pointing at a deleted component
}

void CAimZoomComponent::Initialize()
{
    AttachInput();   // Initialize runs again on every property edit: AttachInput guards against adding twice
}

bool CAimZoomComponent::OnInputEvent(const SInputEvent& event)
{
    // Out In Front: wheel or D-pad up/down steps out and in while zoomed.
    // Nothing is swallowed.
    if (m_wheelSteps && m_outSteps > 0 && m_zoomRequested && event.state == eIS_Pressed &&
        gEnv != nullptr && gEnv->IsGameOrSimulation())
    {
        const bool out = event.keyId == eKI_MouseWheelUp || event.keyId == eKI_XI_DPadUp;
        const bool in = event.keyId == eKI_MouseWheelDown || event.keyId == eKI_XI_DPadDown;
        if ((out || in) && IsActionMapEnabled())
        {
            if (out)
            {
                StepOut();
            }
            else
            {
                StepIn();
            }
            return false;
        }
    }

    // Right mouse, or the pad's left trigger used as a button (aim on the
    // left trigger like most shooters).
    const bool isMouseZoom = event.deviceType == eIDT_Mouse && event.keyId == eKI_Mouse2;
    const bool isPadZoom = event.deviceType == eIDT_Gamepad && event.keyId == eKI_XI_TriggerLBtn;
    if (!m_automaticInput || gEnv == nullptr || !gEnv->IsGameOrSimulation() ||
        (!isMouseZoom && !isPadZoom))
    {
        return false;
    }

    if (event.state == eIS_Pressed)
    {
        if (!IsActionMapEnabled())
        {
            return false;
        }
        if (m_holdToZoom)
        {
            StartZoom();
        }
        else
        {
            ToggleZoom();
        }
    }
    else if (event.state == eIS_Released && m_holdToZoom)
    {
        // Released always counts, even with a menu open, so a menu opened
        // mid-zoom cannot leave the scope stuck on.
        StopZoom();
    }
    return false;
}

void CAimZoomComponent::AttachInput()
{
    if (!m_inputAttached && gEnv != nullptr && gEnv->pInput != nullptr)
    {
        gEnv->pInput->AddEventListener(this);
        m_inputAttached = true;
    }
}

void CAimZoomComponent::DetachInput()
{
    if (m_inputAttached && gEnv != nullptr && gEnv->pInput != nullptr)
    {
        gEnv->pInput->RemoveEventListener(this);
    }
    m_inputAttached = false;
}
```
