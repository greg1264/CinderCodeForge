# 3.18 Hearing signals by name in code: Sending: Raycast From Screen
tags: hearing, signals, name, code, logic-in-code, svfire, manual, cryengine
about: Screen Raycast's Raycast From Screen node has a Text 2 field.
status: reference (svfire manual v48)
---
### Sending: Raycast From Screen
Screen Raycast's **Raycast From Screen** node has a **Text 2** field. Filled in, the node sends the raycast itself through SendSignalByName, with the pins a graph used to fill by hand. Empty, it only casts. The name is the component's **Send Name** property, raycast by default.

| Pin on the raycast signal | Filled with |
| --- | --- |
| Type | The hit's Entity Types, or its nearest parent's (what Get Types Of Entity gives). |
| Text | The hit's name. |
| Text 2 | Whatever was wired into Text 2: the action, such as use or attack1. |
| Number | Distance to the hit. |
| Entity, Bool, Vector | The hit, Hit, and the hit position. A miss is sent too, with no Entity. |
| Text 2 was added as the node's last pin, under the same GUID, so graphs kept their wiring. After the build, the node loaded without trouble once Sandbox's metadata repair had run. |  |
