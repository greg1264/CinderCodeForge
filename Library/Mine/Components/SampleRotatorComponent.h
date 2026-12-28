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
		desc.SetGUID("{092912BB-F00A-4C18-B888-7403962EC3A0}"_cry_guid);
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
		desc.SetGUID("{16790DB9-35AD-48F4-B409-E666693038C8}"_cry_guid);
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
