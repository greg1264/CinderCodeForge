# 5.16 Simple Nodes: Simple Nodes: the flow node panel
tags: simple, nodes, tools, svfire, manual, cryengine
about: Simple Nodes: the flow node panel: Section, **Input pins, Output pins**, **Copies**, **Settings**, **Remembered values**, **Code**, Insert a name...
status: reference (svfire manual v48)
---
## 5.16 Simple Nodes: the flow node panel

| Section | What goes in it |
| --- | --- |
| **Input pins, Output pins** | Exec = a flow pin (the triangle). As many as you like. Data pins get a Default. |
| **Copies** | One pin, or one copy per a setting's value: In %d becomes In 1, In 2 ... (like the Sequentializer's Out 1 to Out N). |
| **Settings** | Whole numbers in the properties panel of each copy of the node in a graph, saved with the graph: Name, Saved as, Default, Min, Max. |
| **Remembered values** | Values kept between runs, separately for every entity (the Sequentializer's place in the sequence). They start again each game. |
| **Code** | C++ that runs every time an Exec input fires. **Insert a name...** puts a name in; **Edit in a** **bigger window...** for long Code. |
