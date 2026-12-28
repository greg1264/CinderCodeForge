# Gravity Lift Component
tags: gravity, lift, component, ientitycomponent, ienvregistrar, cgravityliftcomponent, schematyc::ctypedesc, cb5d9973cf59, eflags, eevent, sentityevent, iphysicalentity, ientity, schematyc::ienvregistrar, schematyc::cenvregistrationscope, schematyc_make_env_component
about: Gravity Lift Component
status: built and working
---
pushes physics objects up in a box above the entity, scaled by mass; Enabled + SetEnabled/SetLiftForce/SetRadius nodes.

```cpp
// GravityLiftComponent.h
#pragma once
#include <CryEntitySystem/IEntityComponent.h>
#include <CrySchematyc/Reflection/TypeDesc.h>
#include <CrySchematyc/Env/IEnvRegistrar.h>
#include <CrySchematyc/Env/Elements/EnvComponent.h>
#include <CrySchematyc/Env/Elements/EnvFunction.h>
#include <CryCore/StaticInstanceList.h>
#include <CryPhysics/physinterface.h>

class CGravityLiftComponent final : public IEntityComponent
{
public:
    CGravityLiftComponent() = default;
    virtual ~CGravityLiftComponent() = default;

    static void ReflectType(Schematyc::CTypeDesc<CGravityLiftComponent>& desc)
    {
        desc.SetGUID("{NEW-GUID}"_cry_guid);
        desc.SetEditorCategory("Game");
        desc.SetLabel("Gravity Lift Component");
        desc.SetDescription("Applies an upward force to entities in its area");
        desc.SetComponentFlags({ IEntityComponent::EFlags::Transform, IEntityComponent::EFlags::Socket, IEntityComponent::EFlags::Attach });
        desc.AddMember(&CGravityLiftComponent::m_bEnabled, 'enab', "Enabled", "Enabled", "Turns the component on or off", true);
        desc.AddMember(&CGravityLiftComponent::m_liftForce, 'lfts', "Lift Force", "Lift Force", "Upward acceleration", 10.0f);
        desc.AddMember(&CGravityLiftComponent::m_radius, 'radi', "Radius", "Radius", "Area to affect", 5.0f);
    }

    virtual void Initialize() override {}
    virtual Cry::Entity::EventFlags GetEventMask() const override { return Cry::Entity::EEvent::Update; }
    virtual void ProcessEvent(const SEntityEvent& event) override
    {
        if (event.event == Cry::Entity::EEvent::Update)
        {
            if (!gEnv || !m_bEnabled || !gEnv->IsGameOrSimulation()) return;
            const float frameTime = event.fParam[0];
            if (!gEnv->pPhysicalWorld) return;

            const Vec3 center = m_pEntity->GetWorldPos();
            const AABB box(center - Vec3(m_radius, m_radius, 0.0f), center + Vec3(m_radius, m_radius, m_radius));

            IPhysicalEntity** pList = nullptr;
            const int count = gEnv->pPhysicalWorld->GetEntitiesInBox(box.min, box.max, pList, ent_living | ent_rigid | ent_sleeping_rigid);
            if (count <= 0 || pList == nullptr) return;

            const Vec3 liftDir(0, 0, 1.0f);
            for (int i = 0; i < count; ++i)
            {
                IPhysicalEntity* pPhys = pList[i];
                if (!pPhys) continue;
                IEntity* pOther = gEnv->pEntitySystem->GetEntityFromPhysics(pPhys);
                if (!pOther || pOther == m_pEntity) continue;

                pe_status_dynamics dyn;
                const float mass = pPhys->GetStatus(&dyn) ? dyn.mass : 1.0f;

                pe_action_impulse push;
                push.impulse = liftDir * m_liftForce * mass * frameTime;
                pPhys->Action(&push);
            }
        }
    }

    void SetEnabled(bool bEnabled) { m_bEnabled = bEnabled; }
    void SetLiftForce(float force) { m_liftForce = force; }
    void SetRadius(float radius) { m_radius = radius; }

public:
    bool  m_bEnabled = true;
    float m_liftForce = 10.0f;
    float m_radius = 5.0f;
};
```

```cpp
// GravityLiftComponent.cpp
#include "StdAfx.h"
#include "GravityLiftComponent.h"

static void RegisterGravityLiftComponent(Schematyc::IEnvRegistrar& registrar)
{
    Schematyc::CEnvRegistrationScope scope = registrar.Scope(IEntity::GetEntityScopeGUID());
    {
        Schematyc::CEnvRegistrationScope componentScope = scope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CGravityLiftComponent));

        {
            auto pSetEnabledFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CGravityLiftComponent::SetEnabled, "{NEW-GUID}"_cry_guid, "SetEnabled");
            pSetEnabledFunction->SetDescription("Turns the component on or off");
            pSetEnabledFunction->BindInput(1, 'enab', "Enabled");
            componentScope.Register(pSetEnabledFunction);
        }
        {
            auto pSetLiftForceFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CGravityLiftComponent::SetLiftForce, "{NEW-GUID}"_cry_guid, "SetLiftForce");
            pSetLiftForceFunction->SetDescription("Changes the upward acceleration");
            pSetLiftForceFunction->BindInput(1, 'lfts', "Lift Force");
            componentScope.Register(pSetLiftForceFunction);
        }
        {
            auto pSetRadiusFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CGravityLiftComponent::SetRadius, "{NEW-GUID}"_cry_guid, "SetRadius");
            pSetRadiusFunction->SetDescription("Changes the area to affect");
            pSetRadiusFunction->BindInput(1, 'radi', "Radius");
            componentScope.Register(pSetRadiusFunction);
        }
    }
}
CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterGravityLiftComponent);
```

## History
- 2026-12-04 built and working: Gravity Lift Component
