# Minimal entity component skeleton
tags: component, ientitycomponent, minimal component, schematyc, reflecttype, register, cry_static_auto_register_function, new component
about: The smallest complete IEntityComponent: Enabled property + SetEnabled node + one function, matching the app's component template.
status: reference (matches the app's component template v4)
---
Two files. The class lives in the header; registration lives in the `.cpp`.
Every component has `m_bEnabled` as its FIRST property plus a `SetEnabled` node, and its code returns early when it is off.

**Header (MyComponent.h)**
```cpp
// MyComponent.h
#pragma once
#include <CryEntitySystem/IEntityComponent.h>
#include <CrySchematyc/Reflection/TypeDesc.h>
#include <CrySchematyc/Env/IEnvRegistrar.h>
#include <CrySchematyc/Env/Elements/EnvComponent.h>
#include <CrySchematyc/Env/Elements/EnvFunction.h>
#include <CryCore/StaticInstanceList.h>
#include "TuningRestore.h"   // svfire: puts back what Set nodes changed

class CMyComponent final : public IEntityComponent
{
public:
    static void ReflectType(Schematyc::CTypeDesc<CMyComponent>& desc)
    {
        desc.SetGUID("{NEW-GUID}"_cry_guid);
        desc.SetEditorCategory("Game");
        desc.SetLabel("My Component");
        desc.SetDescription("Minimal example");
        desc.SetComponentFlags({ IEntityComponent::EFlags::Transform, IEntityComponent::EFlags::Socket, IEntityComponent::EFlags::Attach });
        desc.AddMember(&CMyComponent::m_bEnabled, 'enab', "Enabled", "Enabled", "Turns the component on or off", true);
    }

    virtual void Initialize() override {}   // cheap, safe to run twice

    // Reset with nParam[0] == 0 = leaving game mode: put back what Set nodes changed
    virtual Cry::Entity::EventFlags GetEventMask() const override { return Cry::Entity::EEvent::Reset; }
    virtual void ProcessEvent(const SEntityEvent& event) override
    {
        if (event.event == Cry::Entity::EEvent::Reset && event.nParam[0] == 0)
            m_tuning.Restore();
    }

    void SetEnabled(bool bEnabled) { m_tuning.Remember(m_bEnabled); m_bEnabled = bEnabled; }
    void DoSomething();                     // body in the .cpp (declared once, defined once)

public:   // properties (public is simplest; protected/private also work inside the class's own ReflectType)
    bool m_bEnabled = true;

private:
    CTuningRestore m_tuning;
};
```

**Source (MyComponent.cpp)**
```cpp
// MyComponent.cpp
#include "StdAfx.h"
#include "MyComponent.h"

void CMyComponent::DoSomething()
{
    if (!m_bEnabled) return;
    CryLog("DoSomething called");
}

static void RegisterMyComponent(Schematyc::IEnvRegistrar& registrar)
{
    Schematyc::CEnvRegistrationScope scope = registrar.Scope(IEntity::GetEntityScopeGUID());
    {
        Schematyc::CEnvRegistrationScope componentScope = scope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CMyComponent));
        {
            auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::SetEnabled, "{NEW-GUID}"_cry_guid, "Set Enabled");
            pFunction->SetDescription("Turns the component on or off");
            pFunction->BindInput(1, 'enab', "Enabled");
            componentScope.Register(pFunction);
        }
        {
            auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::DoSomething, "{NEW-GUID}"_cry_guid, "Do Something");
            pFunction->SetDescription("Logs a message");
            componentScope.Register(pFunction);
        }
    }
}
CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterMyComponent);
```

- A function body goes in the header OR the `.cpp`, never both (that is a redefinition error).
- `Initialize()` runs on add **and** whenever a property changes in the editor: keep it cheap and idempotent.
- It asks only for Reset (to undo Set nodes). Add `Update` to `GetEventMask` only if it must run every frame.
- Node names shown in the graph have spaces ("Set Enabled"), like the rest of svfire.
- Each `SCHEMATYC_MAKE_ENV_FUNCTION` gets its own GUID. Pin numbers: 0 = return value, parameters start at 1.
