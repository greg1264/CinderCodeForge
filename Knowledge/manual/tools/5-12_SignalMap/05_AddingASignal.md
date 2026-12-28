# 5.12 Signal Map: Adding a signal
tags: signal, map, tools, svfire, manual, cryengine
about: Adding a signal: Step, 1, New signal..., 2, 3, 4, 5
status: reference (svfire manual v48)
---
### Adding a signal

| Step | Where | What happens |
| --- | --- | --- |
| 1 | Signal Map | **New signal...** and type the name, for example levels. A line with a new GUID is added at the end of SIGNAL_BY_NAME_LIST in NamedSignals.cpp. |
| 2 | Sandbox | Save, then close Sandbox. Game.dll is in use while it runs. |
| 3 | Visual Studio | Build the project's Code solution (chapter 3.1). Game.dll now has the new receiver. |
| 4 | Sandbox | Open the project again. The banner is gone and the receiver is in the node list. |
| 5 | Schematyc | Add the receiver where it is heard, and Send Signal By Name with levels where it happens. |
| Layouts, notes and graphs are files the game reads while it runs. A signal by name is code: each one is a line in NamedSignals.cpp that becomes a receiver node in Game.dll. Rename and Delete change the same list, so they need the same rebuild. |  |  |
| **TIP** |  |  |
| The banner at the top shows while the running Game.dll and NamedSignals.cpp hold different names. |  |  |


> **Tip**
