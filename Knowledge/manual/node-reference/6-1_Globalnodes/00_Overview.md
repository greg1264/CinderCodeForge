# 6.1 Global nodes
tags: global, nodes, node-reference, svfire, manual, cryengine
about: The 129 nodes that need no component, in 21 groups, and the C++ call for each.
status: reference (svfire manual v48)
---
# 6.1 Global nodes
The 129 nodes that need no component, in 21 groups, and the C++ call for each.

> **Quick start**
> 1. In a graph: Add Node, then the group, such as Doors or Game Tokens. Nothing has to be on the entity.
> 2. In C++: #include "Components/GlobalNodes.h".
> 3. Call Nodes::*Group*::*Name*, spaces taken out: Game Tokens::Set Float is Nodes::GameTokens::SetFloat("Health", 100.0f).
> 4. The first output is the return value. Any other output is a reference you pass in.


> **Tip**
> An empty Entity means the Local Player on the Animations, Characters and Skills nodes, so a menu's graph, or any code, can act on the player without finding him first.


> **Common Mistake**
> Range wants entity names, where @player works. Doors, Types and Vehicles want entity ids, such as the Entity Id a raycast hit.


### It works if…

**It works if…**
- The node is under its group in Add Node, and its call builds with only GlobalNodes.h included.
- Node and call give the same result for the same pins.

*Every setting and node is on the next pages: "6.1 Global nodes: in detail".*
