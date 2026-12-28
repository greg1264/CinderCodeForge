# 1.15 Interactive plants and brushes: What the raycast signal carries
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: Raycast From Screen with Text 2 filled in sends the raycast signal as before.
status: reference (svfire manual v48)
---
### What the raycast signal carries
Raycast From Screen with Text 2 filled in sends the raycast signal as before. For an interactive plant or brush its pins are:

| Pin | For an interactive plant or brush |
| --- | --- |
| Entity | Its stand-in, named veg_ or brush_, the model name and a number, such as veg_mv_garden_sorrel_1. The same plant gives the same stand-in every time. |
| Type | The stand-in's Entity Type: the Types from Interactive Models, or else the model name. |
| Text | The stand-in's name. |
| Text 2 | The key, such as use, as before. |
| Integer | The vegetation group number; -1 for a brush. Every other hit now sends -1. |
| Text 3 | The full model path, such as objects/natural/ground/mv_plants/mv_garden_sorrel.cgf. |
| Number, Bool, Vector | Distance, Hit and the hit position, as before. |
| On the cast node, **Entity Id** is the stand-in and **World Hit** is false. A plant that is not interactive still reports its model name on **Entity Name**, with World Hit true. |  |
