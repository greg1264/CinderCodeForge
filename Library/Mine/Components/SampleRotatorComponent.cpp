// SampleRotatorComponent.cpp
#include "StdAfx.h"
#include "SampleRotatorComponent.h"

#include <CryCore/StaticInstanceList.h>
#include <CryEntitySystem/IEntity.h>
#include <CrySchematyc/Env/IEnvRegistrar.h>
#include <CrySchematyc/Env/Elements/EnvComponent.h>
#include <CrySchematyc/Env/Elements/EnvFunction.h>
#include <CrySchematyc/Env/Elements/EnvSignal.h>
#include <CrySchematyc/IObject.h>

Cry::Entity::EventFlags CSampleRotatorComponent::GetEventMask() const
{
	return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset | Cry::Entity::EEvent::GameplayStarted;
}

void CSampleRotatorComponent::ProcessEvent(const SEntityEvent& event)
{
	if (event.event == Cry::Entity::EEvent::Reset)
	{
		if (event.nParam[0] == 1)
		{
			// Entering game mode in Sandbox: wherever it stands now is where it was placed.
			m_started = false;
			Begin();
		}
		else
		{
			End();   // leaving game mode
		}
		return;
	}
	if (event.event == Cry::Entity::EEvent::GameplayStarted)
	{
		// The game .exe sends no Reset event; in Sandbox this comes after Reset and does nothing.
		Begin();
		return;
	}
	if (event.event == Cry::Entity::EEvent::Update)
	{
		// Update also comes in the editor: only spin in game mode / simulation.
		if (!gEnv->IsGameOrSimulation())
		{
			return;
		}
		Begin();
		if (!m_bEnabled)
		{
			return;
		}
		Spin(event.fParam[0]);   // fParam[0] = frame time in seconds
	}
}

void CSampleRotatorComponent::Begin()
{
	if (m_started)
	{
		return;
	}
	m_started = true;
	m_placedRotation = m_pEntity->GetRotation();
	m_angle = 0.0f;
	m_turns = 0;
	m_warnedZeroAxis = false;
}

void CSampleRotatorComponent::End()
{
	if (m_started)
	{
		m_pEntity->SetRotation(m_placedRotation);   // back as it was placed
	}
	m_started = false;

	// Settings a Set node changed go back to their Properties values.
	m_tuning.Restore();
	if (m_axisChanged)
	{
		m_axis = m_authoredAxis;
		m_axisChanged = false;
	}
}

void CSampleRotatorComponent::SetAxis(const Vec3& axis)
{
	if (!m_axisChanged)
	{
		m_authoredAxis = m_axis;   // remember the Properties value the first time
		m_axisChanged = true;
	}
	m_axis = axis;
	m_warnedZeroAxis = false;
}

void CSampleRotatorComponent::Spin(float frameTime)
{
	if (m_axis.GetLengthSquared() < 0.000001f)
	{
		if (!m_warnedZeroAxis)   // once, not every frame
		{
			m_warnedZeroAxis = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Sample Rotator] '%s': Axis is 0,0,0, so there is nothing to spin around", m_pEntity->GetName());
		}
		return;
	}

	const float step = m_speed * frameTime;   // degrees this frame
	Quat rotation = m_pEntity->GetRotation() * Quat::CreateRotationAA(DEG2RAD(step), m_axis.GetNormalized());
	rotation.Normalize();
	m_pEntity->SetRotation(rotation);

	// count full turns either way and tell the graph
	m_angle += step;
	while (m_angle >= 360.0f || m_angle <= -360.0f)
	{
		m_angle += (m_angle > 0.0f) ? -360.0f : 360.0f;
		++m_turns;
		if (Schematyc::IObject* pObject = m_pEntity->GetSchematycObject())   // null when the entity has no graph
		{
			SSampleRotatorFullTurnSignal signal;
			signal.m_turns = m_turns;
			pObject->ProcessSignal(signal, GetGUID());
		}
	}
}

// Named rather than anonymous: game components are often compiled in one uber file (STEP 4b rule 13).
namespace SampleRotatorDetail
{
void RegisterSampleRotator(Schematyc::IEnvRegistrar& registrar)
{
	Schematyc::CEnvRegistrationScope scope = registrar.Scope(IEntity::GetEntityScopeGUID());
	Schematyc::CEnvRegistrationScope componentScope = scope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CSampleRotatorComponent));

	componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SSampleRotatorFullTurnSignal));
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CSampleRotatorComponent::SetEnabled, "{24A7B5A3-2E0E-46C0-A55A-CFB207507C97}"_cry_guid, "Set Enabled");
		pFunction->SetDescription("Turns the spinning on or off (until game mode ends)");
		pFunction->BindInput(1, 'enab', "Enabled");   // parameters start at 1 (0 = return value)
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CSampleRotatorComponent::SetSpeed, "{2C107BA9-1C18-40AB-B6F1-701AFE235AB9}"_cry_guid, "Set Speed");
		pFunction->SetDescription("Changes the speed in degrees per second (until game mode ends)");
		pFunction->BindInput(1, 'sped', "Speed");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CSampleRotatorComponent::SetAxis, "{17177942-E410-4B8E-A87B-A711969E74A0}"_cry_guid, "Set Axis");
		pFunction->SetDescription("Changes the axis it spins around, in the entity's own space (until game mode ends)");
		pFunction->BindInput(1, 'axis', "Axis");
		componentScope.Register(pFunction);
	}
}
}

// Last line: without it the component never shows up in the editor.
CRY_STATIC_AUTO_REGISTER_FUNCTION(&SampleRotatorDetail::RegisterSampleRotator)
