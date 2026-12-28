# 6.1 Global nodes: Console
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Console, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Console
**C++:** Nodes::Console, in Components/GlobalNodes.h. Defined at the end of Components/ConsoleVarNodes.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Console Number** ['m', 'In: Name'] ['m', 'Out: Value'] | Reads a setting as a number, for example r_VSync or sys_spec. |
|  |  |
| **Get Console Text** ['m', 'In: Name'] ['m', 'Out: Value'] | Reads a setting as text, ready to show on a menu button. |
|  |  |
| **Set Console Number** ['m', 'In: Name, Value'] ['m', 'Out: Applied'] | Writes a number to a setting; false when there is no setting with that name. |
|  |  |
| **Set Console Text** ['m', 'In: Name, Value'] ['m', 'Out: Applied'] | Writes text to a setting; false when there is no setting with that name. |
|  |  |
| **Run Console Command** ['m', 'In: Command, Next Frame'] ['m', 'Out: Ran'] | Runs a console command, optionally on the next frame. |
|  |  |
| **Load Level** ['m', 'In: Level Name'] ['m', 'Out: Started'] | Loads a level by name, e.g. mainmenu; launcher only, Sandbox just warns. |
|  |  |
