# 3.21 Every graph node from code: Global nodes: GlobalNodes.h
tags: every, graph, node, from, code, logic-in-code, svfire, manual, cryengine
about: The header declares one function per global node, in a namespace named after the node's group.
status: reference (svfire manual v48)
---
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
