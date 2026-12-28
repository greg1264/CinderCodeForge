# 1.18 Gamepad and keyboard in one graph: Gamepad and keyboard in one graph: in detail
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: The Input component turns keys into action names, and a graph only ever sees the name: On Action Pressed says walkforward, not W.
status: reference (svfire manual v48)
---
## 1.18 Gamepad and keyboard in one graph: in detail
The Input component turns keys into action names, and a graph only ever sees the name: On Action Pressed says walkforward, not W. So if W and the left stick both send walkforward, everything after the Switch [String] is shared. Chapters 1.2 and 1.3 work unchanged.
