# Read and change console variables
tags: cvar, icvar, console, getcvar, setfromstring, executestring, command, setting, map, load level
about: Get and set an engine setting, run a command, and load a level safely.
status: from the user's own working code (Components/ConsoleVarNodes.cpp)
---
```cpp
ICVar* pVar = gEnv->pConsole->GetCVar("r_VSync");         // nullptr when there is no such name
const float value = pVar != nullptr ? pVar->GetFVal() : 0.0f;

string text;
text.Format("%g", newValue);                              // whole numbers stay whole: "2", not "2.000000"
pVar->SetFromString(text.c_str());

gEnv->pConsole->ExecuteString("map mainmenu s", false, true);   // last true = on the next frame
```

- GetString() gives a shared buffer that the next call overwrites: copy it at once.
- Loading a level or changing the display goes on the **next frame**, or the level is unloaded under the graph that asked.
- Sandbox can't load a level from game mode: check gEnv->IsEditor() and warn.
- Text from a graph goes into a command: refuse spaces, ; and quotes.
- Changed during play in Sandbox: keep the old value and put it back when game mode ends. sys_spec resets many others: write it first.
