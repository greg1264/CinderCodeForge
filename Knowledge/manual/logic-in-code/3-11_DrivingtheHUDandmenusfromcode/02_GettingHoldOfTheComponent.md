# 3.11 Driving the HUD and menus from code: Getting hold of the component
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: On the same entity it is one call.
status: reference (svfire manual v48)
---
### Getting hold of the component
On the same entity it is one call. The pattern from Player Abilities is worth copying whole, because it also warns once instead of every frame when the component is missing:

```cpp
CSimpleHUDComponent* pHUD = m_pEntity->GetComponent<CSimpleHUDComponent>();
if (pHUD == nullptr)
{
    if (!m_warnedNoHUD)
    {
        m_warnedNoHUD = true;
        CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
            "[My Thing] '%s' needs a Simple HUD component", m_pEntity->GetName());
    }
    return false;
}
```
From another entity, find the entity first. **GetComponent** returns null when it is not there, so both steps need checking:

```cpp
if (IEntity* pEntity = gEnv->pEntitySystem->FindEntityByName("mplayer"))
{
    if (CSimpleHUDComponent* pHUD = pEntity->GetComponent<CSimpleHUDComponent>())
        pHUD->SetHUDBarValue(1, health, maxHealth);
}
```
Cache the pointer for a frame if you like, but not across levels or a Sandbox game-mode toggle. The entity is rebuilt and the old pointer is stale; look it up again on **GameplayStarted**.
