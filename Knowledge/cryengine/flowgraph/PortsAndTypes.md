# Ports: types, defaults, drop-downs
tags: port, input port, output port, getportfloat, getportstring, inputportconfig, enum port, port type, default value
about: How to declare each port type and read it.
status: names checked against the CRYENGINE 5.7 headers (IFlowSystem.h); written for this note, not run in a game
---
| Port | Declare | Read |
|---|---|---|
| trigger | `InputPortConfig_Void("Play")` | `IsPortActive(pActInfo, eIn_Play)` |
| bool | `InputPortConfig<bool>("On", true)` | `GetPortBool` |
| int | `InputPortConfig<int>("Count", 3)` | `GetPortInt` |
| float | `InputPortConfig<float>("Speed", 1.0f)` | `GetPortFloat` |
| text | `InputPortConfig<string>("Name")` | `GetPortString` |
| position | `InputPortConfig<Vec3>("Pos")` | `GetPortVec3` |
| entity | `InputPortConfig<EntityId>("Target")` | `GetPortEntityId` |
| anything | `InputPortConfig_AnyType("In")` | `GetPortAny` |

```cpp
const string sound = GetPortString(pActInfo, eIn_Sound);        // keep a copy
ActivateOutput(pActInfo, eOut_Done, true);                       // bool port
ActivateOutput(pActInfo, eOut_Name, string("Door"));             // a text port wants a string, not const char*
```

- The type in ActivateOutput must fit the port: an EntityId is a number too, so `ActivateOutput(pActInfo, eOut_Id, id)` with an int variable sends an int.
- The name in the port list is what saved graphs remember. Renaming a port cuts the wires in every level. Change the label (humanName) instead.
- New ports go at the end of the list and of the enum.
