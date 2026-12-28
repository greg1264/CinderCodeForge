# 3.21 Every graph node from code: Every graph node from code: in detail
tags: every, graph, node, from, code, logic-in-code, svfire, manual, cryengine
about: svfire is a community example, so nothing in it should be graph-only: whatever a graph can do, C++ can do too.
status: reference (svfire manual v48)
---
## 3.21 Every graph node from code: in detail
svfire is a community example, so nothing in it should be graph-only: whatever a graph can do, C++ can do too. There are two kinds of node, and each is reached its own way.

| Kind | Where it is in Add Node | From C++ |
| --- | --- | --- |
| Global node | Under a group: Doors, Audio, Game Tokens and so on. Nothing has to be on the entity. | Components/GlobalNodes.h: Nodes::Doors::OpenDoor(door). 129 nodes in 21 groups. |
| Component node | Under the component's name, once the entity has the component. | A public function on the component class: pDoor->OpenDoor(). 390 nodes on 42 components. |
