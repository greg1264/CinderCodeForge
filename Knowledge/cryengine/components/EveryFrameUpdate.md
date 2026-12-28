# Every-frame update (GetEventMask / ProcessEvent)
tags: update, every frame, per frame, tick, frametime, frame time, delta time, geteventmask, processevent, eevent, eevent::update, events, timer, countdown, onshutdown
about: There is no Update() method. Ask for events in GetEventMask and handle them in ProcessEvent.
status: reference
---
**Rules:**

- There is **no** `Update()` function on `IEntityComponent`.
- Request events in `GetEventMask()`. Handle them in `ProcessEvent()`.
- Frame time (seconds since last frame) is `event.fParam[0]`.
- Update runs in the **editor** as well as in game. Guard gameplay code with `gEnv->IsGameOrSimulation()`.
- Timers: keep a `float` member and subtract the frame time. No separate timer objects needed.
- Every component has `m_bEnabled` (first property); update code returns early when it is false.
- The game launcher (.exe) sends **no** Reset event, only Sandbox does. Set-up that must happen when the game starts also listens to `GameplayStarted`; both call one `Begin()` guarded by a `bool m_started`.
- Reset with `nParam[0] == 0` (leaving game mode) puts back what Set nodes changed: `m_tuning.Restore()` (see the component template / manual 3.16).
- Clean up spawned entities / resources in `OnShutDown()` (entity system is still valid). Do **not** rely on the destructor (it can run during level teardown).

**Minimal pattern**
```cpp
// .h
virtual Cry::Entity::EventFlags GetEventMask() const override;
virtual void ProcessEvent(const SEntityEvent& event) override;
virtual void OnShutDown() override;

float m_timer = 0.0f;
float m_interval = 0.5f;
CTuningRestore m_tuning;   // #include "TuningRestore.h"

// .cpp
Cry::Entity::EventFlags CMyComponent::GetEventMask() const
{
    return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset;
}

void CMyComponent::ProcessEvent(const SEntityEvent& event)
{
    if (event.event == Cry::Entity::EEvent::Reset)
    {
        m_timer = 0.0f;
        if (event.nParam[0] == 0)
            m_tuning.Restore();   // leaving game mode: Set nodes' changes go back (CTuningRestore, "TuningRestore.h")
        return;
    }
    if (event.event != Cry::Entity::EEvent::Update)
        return;

    if (!m_bEnabled || !gEnv->IsGameOrSimulation())   // off, or in the editor
        return;

    float frameTime = event.fParam[0];
    m_timer += frameTime;
    if (m_timer >= m_interval)
    {
        m_timer = 0.0f;
        // do the periodic work
    }
}

void CMyComponent::OnShutDown()
{
    // destroy anything this component spawned
}
```

Do not invent an `Update(float)` override. It does not exist.
