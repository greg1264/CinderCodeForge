# 4.4 Signals by name: Adding a name, Channels on a component: Named Signal Receiver
tags: signals, name, logic-in-schematyc, svfire, manual, cryengine
about: The list is SIGNAL_BY_NAME_LIST in Components/NamedSignals.cpp.
status: reference (svfire manual v48)
---
### Adding a name
The list is SIGNAL_BY_NAME_LIST in Components/NamedSignals.cpp. Add a line at the end with a new GUID; the label is what the node shows, the name is what is typed into Name. Or let Signal Map do it: **New signal...** adds the line and keeps a backup (chapter 5.12). Then rebuild Game.dll.

```cpp
X(PlayerAction, "Player Action", "player action",
  "{NEW-GUID}"_cry_guid)
```
Avoid changing a GUID in that list once a graph uses its receiver, and never reuse one. The graph finds the receiver by its GUID, not by its name. If one has to change, right-click the project's .cryproject file and run Generate/repair metadata.

### Channels on a component: Named Signal Receiver
The other way to do it. Add **Named Signal Receiver** (Logic Utilities) and type a **Channel**, or several: interact,damage. Its **Named Signal Received** fires for anything sent on one of those channels with **Send** **Named Signal**, **... To Type** or **... To Entity**, and its Channel pin says which. Any name works, but every entity that listens needs the component; Set Channel and Get Channel change and read it.
