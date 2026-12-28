# 3.22 Interactive plants and brushes from code
tags: interactive, plants, and, brushes, from, code, logic-in-code, svfire, manual, cryengine
about: The same pickups in C++: what the ray hit, what a model is called, and taking it away.
status: reference (svfire manual v48)
---

# 3.22 Interactive plants and brushes from code
The same pickups in C++: what the ray hit, what a model is called, and taking it away.

> **Quick start**
> 1. Include **GameTokenSchematyc/GameTokenSchematyc.h**, **Components/EntityType.h** and **Components/GlobalNodes.h**.
> 2. Cast with **CScreenRaycastComponent::RaycastFromScreen**. An interactive plant or brush comes back as its stand-in's Entity Id.
> 3. Read the hit's Type with **GetLastHitType()**, and a plant's details with **GetLastHitVegetation()**.
> 4. Take it away with **Nodes::InteractiveObjects::RemoveInteractiveObject(id)**.
> 5. To hear the use key with no graph, derive from **INamedSignalListener** as Door does (chapter 3.18).


> **Tip**
> **InteractiveModels::TypesForModel("chest_small", types)** tells you what a model is called without casting a ray: handy for prompts and inventory icons.


> **Common Mistake**
> Keeping an IRenderNode pointer to a plant. The engine deletes and rebuilds painted-layer vegetation as the player moves, so the pointer goes stale. Keep the stand-in's Entity Id, or the model path and position.


### It works if…

**It works if…**
- Your C++ gets the same Type the graph's Switch sees.
- RemoveInteractiveObject returns true and the plant disappears.

*Every setting and node is on the next pages: "3.22 Interactive plants and brushes from code: in detail".*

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


### Reading a hit

```cpp
// What is under the crosshair? Negative X and Y mean the viewport centre.
CScreenRaycastComponent* pRaycast = pPlayer->GetComponent<CScreenRaycastComponent>();
if (pRaycast != nullptr)
{
    Vec3 position, normal;
    Schematyc::ExplicitEntityId hit;
    Schematyc::CSharedString name;
    float distance = 0.0f;
    bool worldHit = false;
    if (pRaycast->RaycastFromScreen(-1.0f, -1.0f, 5.0f, position, normal,
                                    hit, name, distance, worldHit))
    {
        // sorrel, tree, door ... empty for plain world geometry
        const Schematyc::CSharedString type = pRaycast->GetLastHitType();
```

```cpp
        Schematyc::CSharedString model, path;
        int32 group = -1;
        bool usable = false;
        if (pRaycast->GetLastHitVegetation(model, group, path, usable))
        {
            // a plant: model is mv_garden_sorrel, usable means interactive
        }
    }
}
```

### Picking up with no graph
A component can hear the raycast signal itself. This one does what the interactivemodel graph does. Register it like any component (chapter 3.3).

```cpp
#include "Components/NamedSignals.h"
#include "Components/GlobalNodes.h"
```

```cpp
class CHerbPickupComponent final : public IEntityComponent, public INamedSignalListener
{
public:
    // GUID and label, as in chapter 3.3
    static void ReflectType(Schematyc::CTypeDesc<CHerbPickupComponent>& desc);
```

```cpp
    virtual ~CHerbPickupComponent() override { NamedSignals::RemoveListener(this); }
    virtual void Initialize() override { NamedSignals::AddListener(this); }
```

```cpp
    virtual void OnSignalByName(const char* szName, const SNamedSignalReceived& payload,
                                EntityId /*target*/) override
    {
        if (!NamedSignals::NameInList("raycast", szName) ||
            stricmp(payload.m_text2.c_str(), "use") != 0)
            return;
```

```cpp
        const EntityId hit = static_cast<EntityId>(payload.m_entity);
        // Check before Remove, which deletes the stand-in.
        if (Nodes::Types::IsEntityType(hit, "sorrel"))
        {
            Nodes::GameTokens::AddInt("healthpotions", 1);
            Nodes::InteractiveObjects::RemoveInteractiveObject(hit);
        }
    }
};
```

### Changing the list at run time
The slots are public members. A change counts for stand-ins made afterwards; ones already made keep their Types until game mode ends.

```cpp
auto* pModels = pEntity->GetComponent<CInteractiveModelsComponent>();
if (pModels != nullptr)
{
    pModels->m_models2 = "barrel_a,barrel_b";
    pModels->m_types2 = "container";
}
```

```cpp
Schematyc::CSharedString types;
if (InteractiveModels::TypesForModel("barrel_a", types))
    CryLogAlways("barrel_a is %s", types.c_str());   // container
```

### What happens underneath

| Part | What it does |
| --- | --- |
| Finding the object | The ray's collider carries the plant's or brush's render node as static foreign data. GetEntityStatObj() gives the model, GetStatObjGroupId() the vegetation group, and the ERF_PICKABLE render flag the Pickable tick. |
| The stand-in | A default-class entity flagged ENTITY_FLAG_CLIENT_ONLY and ENTITY_FLAG_NO_SAVE, with an Entity Type, no model and no physics. Kept in a list by model path and position, to 1 cm, never by render node pointer. |
| Removing | Every render node with that model at that spot is hidden with SetRndFlags(ERF_HIDDEN, true), dephysicalized and dropped from cached shadows. The spot goes on a removed list. |
| Coming back | The Screen Raycast's Update hides removed ones again every half second, and its cast passes through them. Its Reset, entering or leaving game mode, shows them again and deletes every stand-in. |
| Files | GameTokenSchematyc.h/.cpp: Screen Raycast and Remove Interactive Object. Components/EntityType.h/.cpp: Interactive Models. Components/GlobalNodes.h: the C++ call. |


