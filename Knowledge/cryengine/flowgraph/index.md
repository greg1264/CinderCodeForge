# Index: cryengine/flowgraph
- cryengine/flowgraph/NodeEveryFrame - Switch the update on and off, and send outputs only when something changed.
- cryengine/flowgraph/NodeSkeleton - The smallest complete node: ports, configuration, activation, registration.
- cryengine/flowgraph/NodeWithAnEntity - Let the designer assign an entity to the node, and handle "none".
- cryengine/flowgraph/PortsAndTypes - How to declare each port type and read it.
- cryengine/flowgraph/RegisterTheNodes - The two places a plugin must call, and the usual reasons a node is missing.
- cryengine/flowgraph/SingletonOrInstanced - One object for all nodes of a kind, or one each, and what happens if you pick wrong.
