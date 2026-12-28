# Initialize() must be cheap and safe to run twice
tags: initialize, oninitialize, property change, editor, cheap, idempotent, getorcreatecomponent
about: Initialize runs when the component is added AND every time a property is edited in the editor.
status: reference
---
**Rule:** `Initialize()` is called:
1. When the component is first added to an entity.
2. Every time the user changes a property in the Properties panel.

Therefore it **must**:
- Be cheap (no heavy allocation, no file I/O, no spawning that is not cleaned up).
- Be safe to run more than once (idempotent).

**Good pattern**
```cpp
void CMyComponent::Initialize()
{
    // Re-apply current property values.
    // GetOrCreateComponent is safe to call repeatedly.
    if (!m_pLight)
        m_pLight = m_pEntity->GetOrCreateComponent<Cry::DefaultComponents::CPointLightComponent>();

    if (m_pLight)
    {
        m_pLight->GetColorParameters().m_diffuseMultiplier = m_brightness;   // re-apply the property
        m_pLight->Enable(m_bLightOn);   // Enable() re-runs the light setup, so the new values take effect
    }
}
```

Note: `CPointLightComponent` has **no** `SetRadius()` (its radius is a protected property; only `CProjectorLightComponent` has `SetRadius`).

**Bad pattern**
```cpp
void CMyComponent::Initialize()
{
    // BAD: spawns a new entity every time a property changes
    gEnv->pEntitySystem->SpawnEntity(...);

    // BAD: loads a large file or starts a thread every call
    LoadHeavyAsset();
}
```

**Cleanup**
- Anything created in `Initialize` that must not leak should be destroyed in `OnShutDown()` (or guarded so it is only created once).
- Do not rely on the destructor for entity-system cleanup.

If the component only reacts to Schematyc function calls and has no properties that need re-application, `Initialize` can be empty or omitted.
