# Sample component (Rotator): Enabled + Set nodes, per-frame spin, Begin/End on game mode, a signal with a value
tags: sample component, component template, rotator, rotate, rotation, spin, turn, set node, property node, set enabled, enabled property, tuningrestore, tuning restore, signal, signal with value, processsignal, begin, end, reset, gameplaystarted, iseditorgamemode, isgameorsimulation, vec3 property, warn once, every frame, update event
about: A small complete component following every Components guide rule: Enabled first, every setting a property AND a node, undo on leaving game mode, per-frame code, signal.
status: built and working (svfire Components, CinderCode sample, 2026-12-20)
---
CinderCode's sample component: copy its STRUCTURE for a new component that does something every frame.
- Enabled is the FIRST property with a Set Enabled node; Speed -> Set Speed, Axis -> Set Axis (every setting a property AND a node).
- Set nodes undo themselves when game mode ends: plain values through CTuningRestore (TuningRestore.h below, the same file as svfire's), a Vec3 through its own copy (m_authoredAxis + m_axisChanged).
- Update also comes in the editor: check gEnv->IsGameOrSimulation() first. Starts on Reset (Sandbox) or GameplayStarted (game .exe) through one Begin(); Reset with nParam[0] == 0 calls End(), which puts the entity back.
- Signal struct with a member (Turns), registered with SCHEMATYC_MAKE_ENV_SIGNAL, sent with GetSchematycObject()->ProcessSignal (null-checked).
- Registration in a NAMED namespace (uber files), CRY_STATIC_AUTO_REGISTER_FUNCTION last.
- TuningRestore.h: add it to the project only if it isn't there yet (svfire already has it in Components).


```cpp
// Tuning Restore: lets a component's Set nodes change its properties during
// play without the change outliving the play session.
//
// The first time a Set node changes a property, its value from the Properties
// panel is remembered; leaving game mode puts every remembered value back.
// Without this, a value changed in game mode would still be there afterwards,
// show in the Properties panel and could be saved into the level.
//
// Only for plain values: float, int, bool and enums.
#pragma once

#include <cstring>
#include <type_traits>
#include <vector>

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

```cpp
// SampleRotatorComponent.h
// CinderCode sample component: spins its entity around an axis.
//
// A small, complete example of the Components guide rules:
//  - Enabled is the FIRST property, with a Set Enabled node (STEP 4c rule 2)
//  - every setting is a property AND a node: Speed -> Set Speed, Axis -> Set Axis (STEP 4c)
//  - Set nodes undo themselves when game mode ends: plain values (bool, float) through
//    CTuningRestore, a Vec3 through its own copy (STEP 4c rule 4)
//  - per-frame code on the Update event, which also comes in the editor: it checks
//    gEnv->IsGameOrSimulation() first (STEP 2, STEP 4b rule 6)
//  - starts on Reset (Sandbox) or GameplayStarted (the game .exe) through one Begin(),
//    and leaving game mode puts the entity back as it was placed (STEP 4b rule 14)
//  - a signal with a value: Full Turn, sent after every 360 degrees (STEP 4b rule 8)
//  - a warning shown once, not every frame (STEP 4b rule 12)
//
// Use: add it to any entity with a mesh, set Speed, press Ctrl+G.
#pragma once

#include <CryEntitySystem/IEntityComponent.h>
#include <CrySchematyc/CoreAPI.h>
#include <CrySchematyc/MathTypes.h>

#include "TuningRestore.h"

// Sent to the entity's graph after every full turn.
struct SSampleRotatorFullTurnSignal
{
	static void ReflectType(Schematyc::CTypeDesc<SSampleRotatorFullTurnSignal>& desc)
	{
		desc.SetGUID("{NEW-GUID}"_cry_guid);
		desc.SetLabel("Full Turn");
		desc.SetDescription("The entity finished another full turn (360 degrees)");
		desc.AddMember(&SSampleRotatorFullTurnSignal::m_turns, 'turn', "Turns", "Turns", "Full turns since game mode started", 0);
	}

	int32 m_turns = 0;
};

class CSampleRotatorComponent final : public IEntityComponent
{
public:
	CSampleRotatorComponent() = default;
	virtual ~CSampleRotatorComponent() = default;

	static void ReflectType(Schematyc::CTypeDesc<CSampleRotatorComponent>& desc)
	{
		desc.SetGUID("{NEW-GUID}"_cry_guid);
		desc.SetEditorCategory("Game/Samples");
		desc.SetLabel("Sample Rotator");
		desc.SetDescription("Spins its entity around an axis (CinderCode sample component)");
		desc.SetComponentFlags({ IEntityComponent::EFlags::Transform, IEntityComponent::EFlags::Socket, IEntityComponent::EFlags::Attach });
		// Enabled always comes first (guide STEP 4c rule 2)
		desc.AddMember(&CSampleRotatorComponent::m_bEnabled, 'enab', "Enabled", "Enabled", "Turns the spinning on or off", true);
		desc.AddMember(&CSampleRotatorComponent::m_speed, 'sped', "Speed", "Speed", "Degrees per second (a negative value spins the other way)", 90.0f);
		desc.AddMember(&CSampleRotatorComponent::m_axis, 'axis', "Axis", "Axis", "The axis it spins around, in the entity's own space (0,0,1 = up)", Vec3(0.0f, 0.0f, 1.0f));
	}

	// IEntityComponent
	// Initialize() also runs every time a property is edited: nothing to set up here (STEP 4b rule 5).
	virtual void Initialize() override {}
	virtual Cry::Entity::EventFlags GetEventMask() const override;
	virtual void ProcessEvent(const SEntityEvent& event) override;
	// ~IEntityComponent

	// Schematyc nodes: one per setting (STEP 4c). They last until game mode ends.
	void SetEnabled(bool bEnabled) { m_tuning.Remember(m_bEnabled); m_bEnabled = bEnabled; }
	void SetSpeed(float speed)     { m_tuning.Remember(m_speed); m_speed = speed; }
	void SetAxis(const Vec3& axis);

public:   // properties (public is simplest)
	bool  m_bEnabled = true;
	float m_speed = 90.0f;
	Vec3  m_axis = Vec3(0.0f, 0.0f, 1.0f);

private:
	void Begin();
	void End();
	void Spin(float frameTime);

	bool  m_started = false;                 // Begin() already ran (Reset and GameplayStarted can both come)
	Quat  m_placedRotation = Quat(IDENTITY); // how it was placed: put back when game mode ends
	float m_angle = 0.0f;                    // degrees into the current turn
	int32 m_turns = 0;
	bool  m_warnedZeroAxis = false;

	// Properties values before a Set node changed them, put back when game mode ends.
	CTuningRestore m_tuning;                 // plain values: m_bEnabled, m_speed
	Vec3 m_authoredAxis = Vec3(0.0f, 0.0f, 1.0f);   // a Vec3 keeps its own copy
	bool m_axisChanged = false;
};
```

```cpp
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
			// Entering game mode in Sandbox. Don't set m_started = false here: the graph's Start signal
			// can come before this Reset, and what its node just started would be lost.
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
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CSampleRotatorComponent::SetEnabled, "{NEW-GUID}"_cry_guid, "Set Enabled");
		pFunction->SetDescription("Turns the spinning on or off (until game mode ends)");
		pFunction->BindInput(1, 'enab', "Enabled");   // parameters start at 1 (0 = return value)
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CSampleRotatorComponent::SetSpeed, "{NEW-GUID}"_cry_guid, "Set Speed");
		pFunction->SetDescription("Changes the speed in degrees per second (until game mode ends)");
		pFunction->BindInput(1, 'sped', "Speed");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CSampleRotatorComponent::SetAxis, "{NEW-GUID}"_cry_guid, "Set Axis");
		pFunction->SetDescription("Changes the axis it spins around, in the entity's own space (until game mode ends)");
		pFunction->BindInput(1, 'axis', "Axis");
		componentScope.Register(pFunction);
	}
}
}

// Last line: without it the component never shows up in the editor.
CRY_STATIC_AUTO_REGISTER_FUNCTION(&SampleRotatorDetail::RegisterSampleRotator)
```
