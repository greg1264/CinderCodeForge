# Index: cryengine/signals
- cryengine/signals/LoopsBetweenGraphs - A node that fires a signal at once can be wired back into itself. Count the depth.
- cryengine/signals/OnlyWhenItChanges - Remember the last answer and only send when it is a different one.
- cryengine/signals/SendByName - Reach other entities' graphs and components by a name, without knowing them.
- cryengine/signals/SendFromUpdate - Queue a signal when something happens and send it on the next update, so a graph can't call back into the middle of your code.
- cryengine/signals/SignalWithValues - The struct, its values, the registration and the send, for a graph's signal node with output pins.
- cryengine/signals/TellCppCodeToo - A small listener interface next to the graph signal, safe when a listener removes itself.
- cryengine/signals/WatchAStateMachine - Read the current state of an entity's own graph with IObject::Dump.
