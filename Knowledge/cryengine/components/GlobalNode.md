# A node that needs no component
tags: global node, module, schematyc_make_env_module, function, registrar, rootscope, group, entity pin, standalone
about: A free function as a node in a group of its own, usable in every graph.
status: from the user's own working code (Components/GameEvents.cpp, Components/SkillPoints.cpp)
---
```cpp
namespace SkillPointsDetail
{
constexpr CryGUID g_skillsModuleGuid = "{NEW-GUID}"_cry_guid;

bool GiveSkillPoints(const Schematyc::ExplicitEntityId& entity, int32 amount)
{
	EntityId id = static_cast<EntityId>(entity);
	if (id == INVALID_ENTITYID) id = CLocalPlayerComponent::GetLocalPlayerId();     // empty = the player
	IEntity* pEntity = id != INVALID_ENTITYID ? gEnv->pEntitySystem->GetEntity(id) : nullptr;
	CSkillPointsComponent* pSkills = pEntity != nullptr ? pEntity->GetComponent<CSkillPointsComponent>() : nullptr;
	if (pSkills == nullptr) return false;
	pSkills->AddPoints(amount);
	return true;
}

void RegisterNodes(Schematyc::IEnvRegistrar& registrar)
{
	registrar.RootScope().Register(SCHEMATYC_MAKE_ENV_MODULE(g_skillsModuleGuid, "Skills"));
	Schematyc::CEnvRegistrationScope scope = registrar.Scope(g_skillsModuleGuid);
	auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&GiveSkillPoints, "{NEW-GUID}"_cry_guid, "Give Skill Points");
	pFunction->BindInput(1, 'enti', "Entity");
	pFunction->BindInput(2, 'amnt', "Amount");
	pFunction->BindOutput(0, 'ok__', "Done");
	scope.Register(pFunction);
}
}
CRY_STATIC_AUTO_REGISTER_FUNCTION(&SkillPointsDetail::RegisterNodes)
```

- Each module is registered once in the whole game: a second file that adds nodes to the group only uses registrar.Scope with the same GUID.
- An Entity pin lets any graph act on any entity. Refuse politely (return false) when the entity or the component isn't there.
- In this project the same function is also declared in Components/GlobalNodes.h under Nodes::Group, so C++ code can call it.
