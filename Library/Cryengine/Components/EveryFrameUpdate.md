# Every-frame update and events (GetEventMask / ProcessEvent)
tags: update, every frame, per frame, tick, frametime, frame time, delta time, geteventmask, processevent, eevent, eevent::update, events, timer, countdown, onshutdown
about: How a component runs code every frame, gets the frame time, and counts down timers.
status: built and working in svfire (pattern taken from Components/TimedParticle.cpp + ProximityTrigger.cpp (svfire, built and working); names made generic)
---
- There is NO Update() function. Ask for events in GetEventMask(), handle them in ProcessEvent().
- Frame time (seconds since last frame) = event.fParam[0].
- Update runs in the EDITOR too (not only in game mode). Check gEnv->IsGameOrSimulation() before gameplay code.
- Timers: keep a float member and subtract the frame time; no timer objects needed.
- Clean up spawned things in OnShutDown() (entity system still sound), not in the destructor (can run during level teardown).

```cpp
// .h (inside the class)
virtual void Initialize() override;
virtual Cry::Entity::EventFlags GetEventMask() const override;
virtual void ProcessEvent(const SEntityEvent& event) override;
virtual void OnShutDown() override;

float m_timer = 0.0f;
float m_interval = 0.5f;   // a property
```

```cpp
// .cpp
Cry::Entity::EventFlags CMyComponent::GetEventMask() const
{
    return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset;
}

void CMyComponent::ProcessEvent(const SEntityEvent& event)
{
    CRY_PROFILE_FUNCTION(PROFILE_GAME);
    if (event.event == Cry::Entity::EEvent::Reset)
    {
        m_timer = 0.0f;           // entering or leaving game mode: start clean
        return;
    }
    if (event.event != Cry::Entity::EEvent::Update)
    {
        return;
    }
    if (gEnv == nullptr || !gEnv->IsGameOrSimulation())
    {
        return;                   // in the editor, not playing
    }

    const float frameTime = event.fParam[0];
    m_timer -= frameTime;         // countdown timer
    if (m_timer > 0.0f)
    {
        return;
    }
    m_timer = m_interval;
    // ... do the work every m_interval seconds ...
}

void CMyComponent::OnShutDown()
{
    // remove anything this component spawned
}
```
