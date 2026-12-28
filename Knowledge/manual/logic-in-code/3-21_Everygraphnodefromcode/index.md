# Index: manual/logic-in-code/3-21_Everygraphnodefromcode
- manual/logic-in-code/3-21_Everygraphnodefromcode/00_Overview - Call any node from C++: global nodes through one header, component nodes on the component itself.
- manual/logic-in-code/3-21_Everygraphnodefromcode/01_EveryGraphNodeFromCodeInDetail - svfire is a community example, so nothing in it should be graph-only: whatever a graph can do, C++ can do too.
- manual/logic-in-code/3-21_Everygraphnodefromcode/02_GlobalNodesGlobalNodesH - The header declares one function per global node, in a namespace named after the node's group.
- manual/logic-in-code/3-21_Everygraphnodefromcode/03_ComponentNodesTheComponentsOwnFunctions - A component node is a member function registered in the component's scope (chapter 3.5).
- manual/logic-in-code/3-21_Everygraphnodefromcode/04_RulesItKeeps - • Components in GameTokenSchematyc/GameTokenSchematyc.h, such as Screen Raycast, the weapons and the AI, are included from a .c...
- manual/logic-in-code/3-21_Everygraphnodefromcode/05_HeadersYouNoLongerNeedToWrite - Chapters 3.14 and 3.15 show small headers made by hand, to reach functions that had no declaration.
- manual/logic-in-code/3-21_Everygraphnodefromcode/06_StillGraphOnly - • Signals. A component's signals, such as Door Opened or Ability Used, go to its entity's graph with ProcessSignal, so C++ cann...
