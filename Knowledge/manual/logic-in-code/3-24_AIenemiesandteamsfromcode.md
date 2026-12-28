# 3.24 AI enemies and teams from code
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: The same AIs in C++: sides, spawn zones, one AI's brain, its signals and settings, and the death switch.
status: reference (svfire manual v48)
---

# 3.24 AI enemies and teams from code
The same AIs in C++: sides, spawn zones, one AI's brain, its signals and settings, and the death switch.

> **Quick start**
> 1. Include **GameTokenSchematyc/GameTokenSchematyc.h** and **Components/GlobalNodes.h**, plus **Components/AISpawnZone.h** for zones.
> 2. Put any entity on a side with **Nodes::GameplayTeams::SetEntityTeam(id,** **EGameplayTeam::Team2)**. It adds a Gameplay Team when there is none.
> 3. Get a zone with **GetComponent<CAISpawnZoneComponent>()**, then call **SpawnAIGroup()**, **DespawnAIGroup()** or **SetZoneTeam()**.
> 4. Steer one AI through its **CBasicAIBrainComponent**: **SetTarget()**, **AlertAllies()**, **SetAiBrainViewAngle()** and the other Set/Get calls, and **SetEnabled(false)** when it dies.
> 5. Hear its signals: derive from **IAISignalListener**, override the ones you need, and call **AISignals::AddListener(this)**.
> 6. When the player dies: **Nodes::Input::SetPlayerInputEnabled("inputbindings", false)**, and true again at respawn.


> **Tip**
> **ReceiveRaycastHit()** on the target's Team Raycast Hit Listener lands a hit with no gun, such as a melee swing. It checks the teams the same way a shot does.


> **Common Mistake**
> Forgetting **AISignals::RemoveListener(this)** in the destructor. The list keeps the pointer, so the next AI signal calls an object that is gone and the game crashes.


### It works if…

**It works if…**
- Nodes::GameplayTeams::GetEntityTeam(id) gives back the team you set.
- SpawnAIGroup() returns how many it spawned, and the console shows the zone's [AI Spawn Zone] spawned line.
- Your OnBasicAITargetFound() runs when an AI sees the player, with or without a graph on that AI.

*Every setting and node is on the next pages: "3.24 AI enemies and teams from code: in detail".*

## 3.24 AI enemies and teams from code: in detail
Every graph piece of chapter 1.16 has a C++ call. Component nodes are public functions on their component; the global ones are in GlobalNodes.h with the rest (chapter 3.21). Chapter 6.5 lists every AI node with its full signature.

| Graph | C++ |
| --- | --- |
| Gameplay Teams::Set Entity Team | `bool Nodes::GameplayTeams::SetEntityTeam(EntityId entity,` `EGameplayTeam team);` |
| Gameplay Teams::Get Entity Team | `EGameplayTeam Nodes::GameplayTeams::GetEntityTeam(EntityId entity);` |
| Set Gameplay Team | `void CGameplayTeamComponent::SetTeam(EGameplayTeam team);` |
| Spawn AI Group | `int32 CAISpawnZoneComponent::SpawnAIGroup();` |
| Despawn AI Group | `void CAISpawnZoneComponent::DespawnAIGroup();` |
| Set Zone Team | `void CAISpawnZoneComponent::SetZoneTeam(EGameplayTeam team);` |
| Set Basic AI Target | `bool CBasicAIBrainComponent::SetTarget(const` `Schematyc::ExplicitEntityId& entity);` |
| Alert Basic AI Allies | `int32 CBasicAIBrainComponent::AlertAllies();` |
| Set Basic AI Enabled | `void CBasicAIBrainComponent::SetEnabled(bool enabled);` |
| Set / Get AI Brain View Angle and the rest | `void CBasicAIBrainComponent::SetAiBrainViewAngle(float v);` `float CBasicAIBrainComponent::GetAiBrainViewAngle() const;` |
| Get Basic AI Weapon | `Schematyc::ExplicitEntityId` `CBasicAIWeaponComponent::GetAiWeaponEntity() const;` |
| Send Last Team Raycast Hit | `bool CScreenRaycastComponent::SendLastTeamRaycastHit(float damage);` |
| Input::Set Player Input Enabled | `bool Nodes::Input::SetPlayerInputEnabled(const char* actionMap, bool` `enabled);` |
| Signals: Target Found, Team Raycast Hit and the rest | `struct IAISignalListener; AISignals::AddListener(this);` |


### Code only: no node
These are public, so C++ can call them, but no node runs them. A graph gets the same answer another way, mostly through a signal.

| C++ | What it does |
| --- | --- |
| `static bool CAISpawnZoneComponent::FindTeamFor(EntityId` `entityId, const Vec3& position, EGameplayTeam& outTeam);` | The team the zones would give that entity: the same answer the brain gets. False when no zone reaches it. With the zone's Debug Logging on it prints a claims line. |
| `bool CBasicAIBrainComponent::CanSee(IEntity* pTarget,` `bool useViewCone) const;` | The brain's own sight test: Search Radius and Line Of Sight, plus View Angle when useViewCone is true. |


| C++ | What it does |
| --- | --- |
| `bool CBasicAIBrainComponent::ReceiveAlert(EntityId` `targetId, EntityId fromId);` | Hands it one ally's alert. Taken only while the AI is on, has no target and is hostile to that target; then Basic AI Alerted is sent. |
| `bool CBasicAIWeaponComponent::IsWeaponSpawnPending()` `const; void` `CBasicAIWeaponComponent::RemoveSpawnedWeapon();` | True until the Weapon Class gun is in hand. Remove takes away only the gun it spawned, never one a graph attached. |
| `bool CTeamRaycastHitListenerComponent::ReceiveRaycastHit(` `EntityId attackerEntityId, float damage, const Vec3&` `hitPosition, const Vec3& hitNormal, float hitDistance);` | Lands a hit on this entity. True when the hit is hostile and taken, graph or no graph. |
| `static EGameplayRelationship` `CGameplayTeamComponent::Compare(EGameplayTeam first,` `EGameplayTeam second);` | Two teams against each other, with no entities: Neutral, Friendly or Hostile. |


### Switching sides
Set Entity Team works on any entity, and that entity's graph and any C++ listener still get Gameplay Team Changed. A change made in game mode goes back when game mode ends. An AI drops a target that is no longer hostile on its next search. GlobalNodes.h only names EGameplayTeam, so Team1 and Team2 need GameTokenSchematyc.h.

```cpp
#include "GameTokenSchematyc/GameTokenSchematyc.h"   // EGameplayTeam's values
#include "Components/GlobalNodes.h"
```

```cpp
// A captured enemy joins the player's side.
Nodes::GameplayTeams::SetEntityTeam(prisonerId, EGameplayTeam::Team1);
```

```cpp
if (Nodes::GameplayTeams::GetEntityTeam(prisonerId) == EGameplayTeam::Team1)
    CryLogAlways("the prisoner fights for the player now");
```

```cpp
// Two teams, no entities needed: Hostile here
const EGameplayRelationship relation =
    CGameplayTeamComponent::Compare(EGameplayTeam::Team1, EGameplayTeam::Team2);
```

### A zone from code
Find the zone's entity and get its component. SpawnAIGroup() returns how many it spawned, and 0 while its group is already out: with Spawn Distance 0 the zone spawned it at game start. Set Zone Team counts for AIs claimed or spawned after it.

```cpp
#include "Components/AISpawnZone.h"
```

```cpp
IEntity* pZoneEntity = gEnv->pEntitySystem->FindEntityByName("zone_north");
CAISpawnZoneComponent* pZone = pZoneEntity
    ? pZoneEntity->GetComponent<CAISpawnZoneComponent>() : nullptr;
if (pZone != nullptr)
{
    pZone->SetZoneTeam(EGameplayTeam::Team1);   // this group comes as friends
    pZone->DespawnAIGroup();                    // the old group goes, guns too
    pZone->m_count = 6;                         // 64 at most
    const int32 spawned = pZone->SpawnAIGroup();
    CryLogAlways("%d spawned, %d alive", spawned, pZone->GetAIGroupCount());
}
```
The settings are public members: m_count, m_spawnRadius, m_claimRadius and the rest. Set Zone Team is put back when game mode ends; a member you write yourself is not.

### One AI's brain
Get the brain from the AI's entity. SetTarget() is refused, false, when the entity is not hostile to the AI. With Automatically Command Actions on, a new target sends Chase by itself, as the node does.

```cpp
CBasicAIBrainComponent* pBrain = pAI->GetComponent<CBasicAIBrainComponent>();
if (pBrain != nullptr)
{
    const EntityId playerId = Nodes::Players::GetLocalPlayer();
    if (pBrain->SetTarget(Schematyc::ExplicitEntityId(playerId)))
    {
        const int32 joined = pBrain->AlertAllies();   // allies with no target join in
    }
```

```cpp
    // Can it see the player right now? true: only inside its View Angle
    IEntity* pPlayer = gEnv->pEntitySystem->GetEntity(playerId);
    const bool seen = pBrain->CanSee(pPlayer, true);
```

```cpp
    if (pBrain->HasTarget())
        CryLogAlways("%.1f m to its target", pBrain->GetTargetDistance());
}
```

### Sight and wander settings in play
Each of these has a Set and a Get node, and the same pair in C++. As with every Set node, a change made in game mode goes back when game mode ends. Values below 0 become 0, and View Angle stays between 0 and 360.

| Setting | C++ (CBasicAIBrainComponent unless named) |
| --- | --- |
| View Angle | `SetAiBrainViewAngle(float) / GetAiBrainViewAngle()` |
| Line Of Sight | `SetAiBrainLineOfSight(bool) / GetAiBrainLineOfSight()` |
| Eye Height | `SetAiBrainEyeHeight(float) / GetAiBrainEyeHeight()` |


| Setting | C++ (CBasicAIBrainComponent unless named) |
| --- | --- |
| Forget After | `SetAiBrainForgetAfter(float) / GetAiBrainForgetAfter()` |
| Alert Radius | `SetAiBrainAlertRadius(float) / GetAiBrainAlertRadius()` |
| Wander Radius, Speed, Pause | `SetAiBrainWanderRadius(float), SetAiBrainWanderSpeed(float),` `SetAiBrainWanderPause(float), and a Get for each` |
| Team Raycast Hits | `CAdvancedWeaponComponent::` `SetAdvancedWeaponTeamRaycastHits(bool) /` `GetAdvancedWeaponTeamRaycastHits()` |


```cpp
// Night falls: a narrow view, a short memory, and the group stays near home
pBrain->SetAiBrainViewAngle(90.0f);
pBrain->SetAiBrainForgetAfter(3.0f);
pBrain->SetAiBrainWanderRadius(8.0f);
const bool blocked = pBrain->GetAiBrainLineOfSight();  // true: terrain and statics hide
```

### Switching an AI off
There is no single kill call: the graph that counts health decides when. These are the pieces it has, and each one is a node as well. Leaving game mode switches them all back.

```cpp
pBrain->SetEnabled(false);                       // stops searching, drops its target
if (auto* pNav = pAI->GetComponent<CBasicAINavigatorComponent>())
    pNav->SetEnabled(false);                     // stops moving
if (auto* pAction = pAI->GetComponent<CBasicAIActionControllerComponent>())
    pAction->SetAction(EBasicAIAction::Dead);    // its gun only fires on Attack
```

```cpp
// Neutral: other AIs drop it as a target, and its listener refuses more hits
Nodes::GameplayTeams::SetEntityTeam(pAI->GetId(), EGameplayTeam::Neutral);
```

### Hits with no gun
The listener does the team check, so code can land a hit from anything: a melee swing, a trap, an explosion. Pass the character as the attacker, not its weapon, which has no team. True means the hit was taken: the target's graph and any C++ listener got Team Raycast Hit with that Damage.

```cpp
auto* pListener = pVictim->GetComponent<CTeamRaycastHitListenerComponent>();
if (pListener != nullptr)
{
    const bool landed = pListener->ReceiveRaycastHit(attackerId, 25.0f,
                                    hitPosition, hitNormal, distance);
    // false: same side, Neutral, no Gameplay Team, or Enabled off
}
```

```cpp
// The player's own gun: hand over the last Screen Raycast hit
pRaycast->SendLastTeamRaycastHit(10.0f);
```

### Hearing the AI in code
Every AI signal a graph gets, C++ can hear too: the graph first, then each listener, with the same values its pins carry. It works on an AI with no graph at all. entity is the one the signal belongs to; for AI Spawned that is the zone, and the new AI is spawned.entity.

```cpp
#include "GameTokenSchematyc/GameTokenSchematyc.h"
#include "Components/AISpawnZone.h"                  // only for OnAISpawned
```

```cpp
class CWaveCounter final : public IAISignalListener
{
public:
    CWaveCounter()  { AISignals::AddListener(this); }        // every entity
    ~CWaveCounter() { AISignals::RemoveListener(this); }
```

```cpp
    void OnTeamRaycastHit(EntityId entity, const STeamRaycastHitSignal& hit) override
    {
        CryLogAlways("%u hit for %.1f", entity, hit.damage);
    }
    void OnBasicAITargetFound(EntityId entity,
                              const SBasicAITargetFoundSignal& found) override
    {
        CryLogAlways("%u sees %u", entity, static_cast<EntityId>(found.targetEntity));
    }
    void OnAISpawned(EntityId zone, const SAISpawnZoneSpawnedSignal& spawned) override
    {
        ++m_spawned;
    }
private:
    int m_spawned = 0;
};
```
One AI only: **AISignals::AddListener(this, aiId)**. A component on the AI passes its own GetEntityId(). The others to override: OnGameplayTeamChanged, OnBasicAITargetLost, OnBasicAIAlerted, OnBasicAIActionChanged, OnBasicAIStartedMoving and OnBasicAIStoppedMoving.

### When the player dies

```cpp
Nodes::Input::SetPlayerInputEnabled("inputbindings", false);   // death cam
// ... respawn menu or timer ...
Nodes::Input::SetPlayerInputEnabled("inputbindings", true);    // respawn
```

```cpp
const bool on = Nodes::Input::IsPlayerInputEnabled("inputbindings");
```
False back means there is no action map with that name; the console warns once per name. A menu opened meanwhile still works, and leaving game mode puts input back.

### No Set yet
• **Properties only.** Brain: Automatic Team, Auto Command Actions, Debug Logging. The Navigator and
Action Controller settings. Team Raycast Hit Listener's Enabled and Debug Logging. • **Public, not put back.** Basic AI Weapon's Enabled, Auto Attack, Muzzle Height and Reload When Empty can be written from C++, but a change stays after game mode ends.

### What happens underneath

| Part | What it does |
| --- | --- |
| Sides | Compare: Neutral on either side gives Neutral, the same team Friendly, Team 1 against Team 2 Hostile. SetTeam in game mode remembers the Properties value, and Reset puts it back. |
| Zone teams | Each zone adds itself to one list when it initializes. On its first update in game mode the brain calls FindTeamFor: the zone that spawned it first, else the nearest enabled zone whose Claim Radius reaches it. |
| Spawning | One SpawnEntity per AI, flagged ENTITY_FLAG_NO_SAVE and named zone_ai_N, spread round a circle with a little jitter and dropped onto terrain or a static object by a ray from 5 m up. The zone sets the team once the AI's Gameplay Team exists (up to 5 updates), then sends AI Spawned. |
| First search | 0.5 s into game mode, then every Search Interval (0.05 s at least). An AI with a Weapon Class waits for its gun, checking every 0.1 s. |
| Sight | From Eye Height to 1 m above the target's feet. One ray against terrain and static objects only (ent_terrain \| ent_static), skipping both bodies. |
| Its gun | After 0.75 s the Weapon Class is spawned as <AI name>_weapon and attached to Weapon Joint by its own Weapon Attachment, tried every 0.25 s and given up after 20 tries. A class with no Weapon Attachment gets a plain one after 4. |
| Shots | With Team Raycast Hits, each shot casts one ray up to Range, skipping the gun and its holder (up to 4 passes past the holder's own bodies), and calls ReceiveRaycastHit with the holder's id. |
| C++ signals | Each component sends its signal to the graph, then to AISignals: every listener added with no entity, or with this one. The same listener added twice with the same entity is kept once. |
| Files | GameTokenSchematyc.h/.cpp: Gameplay Team, the listener, the Basic AI components and AISignals. Components/AISpawnZone.h/.cpp: the zone, built on its own (NoUberFile). Components/InputNodes.cpp: Input. Components/GlobalNodes.h: the global C++ calls. |


