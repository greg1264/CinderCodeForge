# Minimal component: one Schematyc function that drives another component
tags: component, entity component, ientitycomponent, minimal component, schematyc function, schematyc node, light, point light, getorcreatecomponent, reflecttype, register, cry_static_auto_register_function, new component
about: The smallest complete component: .h + .cpp, a node in Schematyc, using a built-in component.
status: built and working in svfire (Components/LightComponent.h + .cpp (svfire, built and working))
---
The whole Light Controller from svfire, the shape every component starts from.
- Two files: the class in the .h, registration in the .cpp.
- Initialize() runs when the component is added AND every time a property is edited in the editor: keep it cheap and safe to run twice.
- GetOrCreateComponent<T>() adds the built-in component if the entity doesn't have it yet.
- No GetEventMask/ProcessEvent: a component that only reacts to Schematyc calls doesn't need them.
- Each SCHEMATYC_MAKE_ENV_FUNCTION needs its own NEW GUID. CRY_STATIC_AUTO_REGISTER_FUNCTION is the LAST line of the .cpp, never in the .h.

```cpp
// LightComponent.h
#pragma once
#include <CryEntitySystem/IEntityComponent.h>
#include <CrySchematyc/Reflection/TypeDesc.h>
#include <CrySchematyc/Env/IEnvRegistrar.h>
#include <CrySchematyc/Env/Elements/EnvComponent.h>
#include <CrySchematyc/Env/Elements/EnvFunction.h>
#include <CryCore/StaticInstanceList.h>
#include <DefaultComponents/Lights/PointLightComponent.h>

class CLightComponent final : public IEntityComponent
{
public:
    CLightComponent() = default;
    virtual ~CLightComponent() = default;

    static void ReflectType(Schematyc::CTypeDesc<CLightComponent>& desc)
    {
        desc.SetGUID("{NEW-GUID}"_cry_guid);
        desc.SetEditorCategory("Game");
        desc.SetLabel("Light Component");
        desc.SetDescription("Controls a point light");
        desc.SetComponentFlags({ IEntityComponent::EFlags::Transform, IEntityComponent::EFlags::Socket, IEntityComponent::EFlags::Attach });
    }

    // IEntityComponent
    virtual void Initialize() override
    {
        m_pLight = m_pEntity->GetOrCreateComponent<Cry::DefaultComponents::CPointLightComponent>();
    }

    // ONLY add GetEventMask/ProcessEvent if the component needs events (e.g. per-frame Update).
    // A component that just reacts to Schematyc function calls does NOT need them.

    // called from Schematyc (registered in the .cpp)
    void TurnOn() { if (m_pLight) m_pLight->Enable(true); }
    void TurnOff() { if (m_pLight) m_pLight->Enable(false); }

protected:
    Cry::DefaultComponents::CPointLightComponent* m_pLight = nullptr;
};
```

```cpp
// LightComponent.cpp
#include "StdAfx.h"
#include "LightComponent.h"


static void RegisterLightComponent(Schematyc::IEnvRegistrar& registrar)
{
    Schematyc::CEnvRegistrationScope scope = registrar.Scope(IEntity::GetEntityScopeGUID());
    {
        Schematyc::CEnvRegistrationScope componentScope = scope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CLightComponent));

        // expose a function as a Schematyc node (each function needs its own NEW guid)
        auto pTurnOnFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CLightComponent::TurnOn, "{NEW-GUID}"_cry_guid, "TurnOn");
        pTurnOnFunction->SetDescription("Turns the light on");
        componentScope.Register(pTurnOnFunction);

        auto pTurnOffFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CLightComponent::TurnOff, "{NEW-GUID}"_cry_guid, "TurnOff");
        pTurnOffFunction->SetDescription("Turns the light off");
        componentScope.Register(pTurnOffFunction);
    }
}
CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterLightComponent);
```
