# 1.15 Interactive plants and brushes: Interactive Models
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: One component, on one entity in the level.
status: reference (svfire manual v48)
---
### Interactive Models
One component, on one entity in the level. svfire keeps it on an
entity class of its own, interactivemodel. It has eight slots. Each pairs **Models**, model file names without folder or .cgf, comma separated, with **Types**, the names their stand-ins get.
Neither is case sensitive. A slot whose Types is empty is skipped. For more than eight, put a second Interactive Models on another entity: all of them are checked.
A brush needs a slot to be interactive at all. A Pickable plant only needs one to get a name other than its model name. It is under Logic Utilities in Add Component.
Figure 1.28. Interactive Models on the interactivemodel entity: the aspen tree brush reaches the raycast as tree.
