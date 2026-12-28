# 1.18 Gamepad and keyboard in one graph: Axes: one action with a value
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: For speed by how far the stick is pushed, bind Left Thumb Y Axis to a name of its own, say walk, with Receive Hold Events ticked.
status: reference (svfire manual v48)
---
### Axes: one action with a value
For speed by how far the stick is pushed, bind **Left Thumb Y Axis** to a name of its own, say walk, with Receive Hold Events ticked. On Action Changed then sends walk with Value: above 0 is forward, below 0 is back, 0 is the centre. Figure 1.43 checks it three ways.
An axis only sends while it moves. Held still, nothing new arrives, so treat Value as a position you keep, not as a press. Keys cannot join an axis name: W and S would both send 1. Keep the keys on walkforward and walkbackward and add the axis next to them.
