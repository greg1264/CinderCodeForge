# Game start, leaving game mode, editor vs game (Reset / GameplayStarted)
tags: game mode, gameplaystarted, gameplay started, reset, eevent::reset, start game, stop game, editor mode, isgameorsimulation, iseditor, isediting, restore properties, set node, play session, ctuningrestore, in game
about: React to the start and end of game mode, and make Set nodes not change the saved level.
status: built and working in svfire (Components/TimedParticle.cpp, StateListener.cpp, ProximityTrigger.cpp, TuningRestore.h (svfire, built and working))
---
- Reset arrives when ENTERING and LEAVING game mode. event.nParam[0] == 0 means LEAVING (back to the editor); any other value means entering.
- GameplayStarted arrives once when play starts (ask for it in GetEventMask).
- In game? gEnv->IsGameOrSimulation(). StateListener uses !(gEnv->IsEditor() && gEnv->IsEditing()) which is also true in the launcher.
- The graph's Start signal can arrive BEFORE this component's own Reset: don't wipe something that was set up this very frame.
- A value changed by a Set node in game mode would stay afterwards and get saved into the level. Remember the Properties value first and put it back on leaving (CTuningRestore below, plain values only; strings by hand).
- Saving a class in the Schematyc editor overwrites per-copy settings on all placed copies: per-instance values can't live in Schematyc class properties.

```cpp
void CTimedParticleComponent::ProcessEvent(const SEntityEvent& event)
{
    CRY_PROFILE_FUNCTION(PROFILE_GAME);
    if (event.event == Cry::Entity::EEvent::Reset)
    {
        // Entering or leaving game mode: nothing left playing from before.
        // The graph's Start signal is sent while the entity is being reset, and
        // can arrive before this component's own Reset; a copy played this very
        // frame is that Start's, so it is kept.
        RemoveCopies(true);
        if (event.nParam[0] == 0)
        {
            // Leaving game mode: values a Set changed go back.
            m_tuning.Restore();
            if (m_effectChanged)
            {
                m_effect.value = m_authoredEffect;
                m_effectChanged = false;
            }
            if (m_offsetChanged)
            {
                m_offset = m_authoredOffset;
                m_offsetChanged = false;
            }
        }
        return;
    }
    if (event.event == ENTITY_EVENT_UPDATE && !m_copies.empty())
    {
        UpdateCopies(event.fParam[0]);
    }
}
```

```cpp
// Set node that is undone when game mode ends
void SetDuration(float v) { m_tuning.Remember(m_duration); m_duration = std::max(0.0f, v); }

class CTuningRestore
{
public:
    template<typename T>
    void Remember(T& member)
    {
        static_assert(std::is_trivially_copyable<T>::value, "Tuning Restore only handles plain values");
        static_assert(sizeof(T) <= kMaxBytes, "Tuning Restore value is too large");
        for (const SEntry& entry : m_entries)
        {
            if (entry.pMember == &member)
            {
                return;   // already holds the Properties value
            }
        }
        SEntry entry;
        entry.pMember = &member;
        entry.size = sizeof(T);
        std::memcpy(entry.bytes, &member, sizeof(T));
        m_entries.push_back(entry);
    }

    //! Puts every remembered value back, then forgets them.
    void Restore()
    {
        for (const SEntry& entry : m_entries)
        {
            std::memcpy(entry.pMember, entry.bytes, entry.size);
        }
        m_entries.clear();
    }

private:
    static const size_t kMaxBytes = 16;

    struct SEntry
    {
        void*         pMember = nullptr;
        size_t        size = 0;
        unsigned char bytes[kMaxBytes] = {};
    };

    std::vector<SEntry> m_entries;
};
```
