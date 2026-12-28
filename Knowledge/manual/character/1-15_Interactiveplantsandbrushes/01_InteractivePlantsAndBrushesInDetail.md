# 1.15 Interactive plants and brushes: Interactive plants and brushes: in detail
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: Vegetation and brushes are not entities.
status: reference (svfire manual v48)
---
## 1.15 Interactive plants and brushes: in detail
Vegetation and brushes are not entities. The engine keeps them as render nodes: cheap enough for thousands, but with no Entity Id, no Entity Type and no graph. When the Screen Raycast hits one that counts as interactive, it gives it a **stand-in**: a small entity at the same spot, with no model and no physics, carrying an Entity Type. From then on the hit is an ordinary entity hit, and every node that takes an Entity works on it.
