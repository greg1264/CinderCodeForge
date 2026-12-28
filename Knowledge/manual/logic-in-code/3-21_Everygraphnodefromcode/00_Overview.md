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
