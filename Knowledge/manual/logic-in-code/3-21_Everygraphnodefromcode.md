# 3.21 Every graph node from code
tags: every, graph, node, from, code, logic-in-code, svfire, manual, cryengine
about: Call any node from C++: global nodes through one header, component nodes on the component itself.
status: reference (svfire manual v48)
---

# 3.21 Every graph node from code
Call any node from C++: global nodes through one header, component nodes on the component itself.

> **Quick start**
> 1. #include "Components/GlobalNodes.h" ("GlobalNodes.h" from inside Components).
> 2. A global node is Nodes::*Group*::*Name* with the spaces taken out: Doors::Open Door is Nodes::Doors::OpenDoor(doorId).
> 3. A component node is a public function on the component: GetComponent<CDoorComponent>(), then OpenDoor().
> 4. Pins become arguments, in the node's order. The first output is the return value; the rest come back through references.
> 5. Section 6 lists every node with the C++ that runs it.


> **Tip**
> An input the header gives a value after = can be left out, the way a pin can be left unwired: Nodes::NamedSignals::SendSignalByName("inventory") fills the other ten with their defaults.


> **Common Mistake**
> Calling through GetComponent without checking for nullptr. An entity without that component, or a name that finds no entity, gives nullptr.


### It works if…

**It works if…**
- The call builds with only GlobalNodes.h, or the component's own header, included.
- It gives the same result as the node with the same pins: it is the same function.

*Every setting and node is on the next pages: "3.21 Every graph node from code: in detail".*

## 3.21 Every graph node from code: in detail
svfire is a community example, so nothing in it should be graph-only: whatever a graph can do, C++ can do too. There are two kinds of node, and each is reached its own way.

| Kind | Where it is in Add Node | From C++ |
| --- | --- | --- |
| Global node | Under a group: Doors, Audio, Game Tokens and so on. Nothing has to be on the entity. | Components/GlobalNodes.h: Nodes::Doors::OpenDoor(door). 129 nodes in 21 groups. |
| Component node | Under the component's name, once the entity has the component. | A public function on the component class: pDoor->OpenDoor(). 390 nodes on 42 components. |


### Global nodes: GlobalNodes.h
The header declares one function per global node, in a namespace named after the node's group. Each is defined at the end of the .cpp its group comes from, under a comment that starts **[svfire] Graph/code parity**, and calls the very function the node runs. Nothing is copied, so the node and the call cannot drift apart.

```cpp
#include "Components/GlobalNodes.h"
```

```cpp
// Doors::Open Door, on what the raycast hit
const bool done = Nodes::Doors::OpenDoor(hitId);
```

```cpp
// Game Tokens::Set Float and Get Float
Nodes::GameTokens::SetFloat("Health", 100.0f);
const float health = Nodes::GameTokens::GetFloat("Health");
```

```cpp
// Animations::Set Character Folder. An empty Entity is the Local Player.
Nodes::Animations::SetCharacterFolder(INVALID_ENTITYID, "objects/Characters/demon");
```

```cpp
// Two outputs: Found is returned, Folder comes back through the reference
string folder;
if (Nodes::Animations::GetAnimationFolder(INVALID_ENTITYID, "pistol", folder))
    CryLog("pistol plays from %s", folder.c_str());
```

| In the graph | In GlobalNodes.h |
| --- | --- |
| A text pin | const char*. "demon" or a string's c_str(); nullptr counts as empty text. |
| An entity pin | EntityId. INVALID_ENTITYID is an empty pin. |
| Number, Integer, Bool, Vector | float, int32, bool, Vec3. |
| Text that comes out | string. |
| The first output | The return value: Found, Done, Sent and so on. |
| Any other output | A reference parameter after the inputs, such as string& folder. |
| An input with = in the header | Can be left out, like an unwired pin. |
| A group name with spaces | Run together: Game Tokens is Nodes::GameTokens, UI Utilities is Nodes::UIUtilities. |

One node differs. Players::Get Local Player has two outputs, Found and Entity; Nodes::Players::GetLocalPlayer() returns only the id, and INVALID_ENTITYID means Found would have been false.

### Component nodes: the component's own functions
A component node is a member function registered in the component's scope (chapter 3.5). Every one of them is public, so code calls it on the component. Section 6 names the class and header above each component's nodes.

```cpp
#include "Components/Door.h"
```

```cpp
IEntity* pEntity = gEnv->pEntitySystem->FindEntityByName("door1");
CDoorComponent* pDoor = pEntity ? pEntity->GetComponent<CDoorComponent>() : nullptr;
if (pDoor)
{
    pDoor->SetDoorLocked(false);             // Set Door Locked
    float distance = 0.0f;                   // Is In Door Use Range: In Range, Distance
    if (pDoor->IsInUseRange(distance))
        pDoor->ToggleDoor();                 // Toggle Door: false while Locked
}
```

| In the graph | On the component |
| --- | --- |
| A text pin | const Schematyc::CSharedString&. Plain "text" works; Schematyc::CSharedString("text") spells it out. |
| An entity pin | Usually const Schematyc::ExplicitEntityId&: pass Schematyc::ExplicitEntityId(id). One that comes out turns back with static_cast<EntityId>(...). |
| An Animation File pin | Schematyc::AnyLowLevelAnimationName: set its value to the .caf path (chapter 3.14). |
| A drop-down pin | The enum itself: EGameplayTeam::Team2, ESimpleWeaponFireMode::Burst, EBasicAIAction::Chase. |
| Outputs | As for global nodes: the first is the return value, the rest are references. |


### Rules it keeps
• Components in GameTokenSchematyc/GameTokenSchematyc.h, such as Screen Raycast, the weapons
and the AI, are included from a .cpp built on its own, under NoUberFile in CMakeLists.txt, as PlayerAbilities.cpp and CharacterSelect.cpp are. • GetComponent hands back the first one. Where an entity has several, such as Animation Sets or renamed gates, see chapters 3.14 and 3.7. • Player Abilities is on its own entity, so GetComponent on mplayer gives nullptr. The Abilities group finds it for you: Nodes::Abilities::UseAbility("Armor"). • Is Basic AI Moving was the one node code could not reach. IsMoving() on the Basic AI Navigator is public now.

### Headers you no longer need to write
Chapters 3.14 and 3.15 show small headers made by hand, to reach functions that had no declaration. They still build, but GlobalNodes.h now declares the same calls:

| Chapter | Before | Now |
| --- | --- | --- |
| 3.14 | NamedSignalsAPI.h, then NamedSignalsDetail::SendSignalByName with all eleven arguments. | Nodes::NamedSignals::SendSignalByName("objective", "", 0, 0.0f, "Rogan", "elvin", "120", "80"); |
| 3.15 | SimpleAudioAPI.h, then SimpleAudio::GlobalPlaySound2D("click"). | Nodes::Audio::PlaySound2D("click"); |
| 3.15 | Declaring PlayerAbilitiesDetail::FindActive(), then calling the component. | Nodes::Abilities::UseAbility("Armor"); Nodes::Abilities::AddMana(25.0f); |


### Still graph-only
• Signals. A component's signals, such as Door Opened or Ability Used, go to its entity's graph with
ProcessSignal, so C++ cannot hear them yet. Poll the matching Is or Get function instead, as chapters 3.14 and 3.15 do. Signals by name are the exception: chapter 3.18. • Indexed Signals. IndexedSignals.cpp is no longer built, since named signals replaced it, so those nodes are in neither the graphs nor the header.

