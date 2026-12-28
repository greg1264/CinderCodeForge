# 3.22 Interactive plants and brushes from code: Interactive plants and brushes from code: in detail
tags: interactive, plants, and, brushes, from, code, logic-in-code, svfire, manual, cryengine
about: Every graph piece of chapter 1.15 has a C++ call.
status: reference (svfire manual v48)
---
## 3.22 Interactive plants and brushes from code: in detail
Every graph piece of chapter 1.15 has a C++ call. Component nodes are public functions on their component; the global node is in GlobalNodes.h with the rest (chapter 3.21).

| Graph | C++ |
| --- | --- |
| Raycast From Screen | `bool CScreenRaycastComponent::RaycastFromScreenAndSend(float x, float y, float` `maxDistance, Vec3& position, Vec3& normal, Schematyc::ExplicitEntityId&` `entity, Schematyc::CSharedString& name, float& distance, bool& worldHit, const` `Schematyc::CSharedString& text2);` |
| The cast alone, no signal | `bool CScreenRaycastComponent::RaycastFromScreen(...); // same, without text2` |
| Get Last Hit Type | `Schematyc::CSharedString CScreenRaycastComponent::GetLastHitType() const;` |
| Get Last Hit Vegetation | `bool CScreenRaycastComponent::GetLastHitVegetation(Schematyc::CSharedString&` `type, int32& id, Schematyc::CSharedString& model, bool& usable) const;` |
| Remove Interactive Object | `bool Nodes::InteractiveObjects::RemoveInteractiveObject(EntityId entity);` |
| Interactive Models | `CInteractiveModelsComponent::m_models1 ... m_models8, m_types1 ... m_types8,` `FindTypes(); InteractiveModels::TypesForModel(model, types);` |
