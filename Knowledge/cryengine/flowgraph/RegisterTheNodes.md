# My node isn't in the flow graph editor
tags: register flow node, node missing, cryregisterflownodes, esystem_event_register_flownodes, node list, unregister, macro, doesn't show up, flow node, editor
about: The two places a plugin must call, and the usual reasons a node is missing.
status: from the user's own working code (Components/SimpleAudioFlowNodes.cpp)
---
REGISTER_FLOW_NODE only puts the node on a list inside your DLL. The plugin has to hand that list to the engine.

```cpp
#include <CryFlowGraph/IFlowBaseNode.h>

// in the plugin's OnSystemEvent
case ESYSTEM_EVENT_REGISTER_FLOWNODES:
	CryRegisterFlowNodes();
	break;

// in the plugin's destructor
CryUnregisterFlowNodes();
```

Not in the list?
1. The .cpp isn't part of the project: add it to CMakeLists.txt and run CMake.
2. The plugin isn't in the .cryproject file, or the DLL is an old one because the editor was open while building.
3. No SetCategory in GetConfiguration: the node then counts as EFLN_DEBUG, which the editor hides by default. Use EFLN_APPROVED. EFLN_OBSOLETE hides it for good.
4. Two nodes with the same name: the second one is dropped.
5. The call comes too late: only this event is right.

- "MyGame:Sound:Play" makes nested groups at the colons. Renaming it breaks the graphs that use it.
