# 6.1 Global nodes: Debug Log
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::DebugLog, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Debug Log
**C++:** Nodes::DebugLog, in Components/GlobalNodes.h. Defined at the end of Components/UIDebugLog.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Log** ['m', 'In: Text'] ['m', 'Out: Logged'] | Adds a line to the on-screen debug log. |
|  |  |
| **Clear** ['m', 'No pins'] | Empties the log and returns the view to the newest line. |
|  |  |
| **Scroll** ['m', 'In: Lines'] | Positive scrolls back into history, negative returns toward the newest line. |
|  |  |
| **Set Position** ['m', 'In: X, Y'] | Overlay pixel position of the newest line; feed Get Viewport Center X and Y to centre it. |
|  |  |
| **Set Text Size** ['m', 'In: Size'] | Text height in overlay pixels. |
|  |  |
