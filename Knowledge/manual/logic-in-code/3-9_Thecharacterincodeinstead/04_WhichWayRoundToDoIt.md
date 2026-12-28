# 3.9 The character in code instead: Which way round to do it
tags: the, character, code, instead, logic-in-code, svfire, manual, cryengine
about: Which way round to do it: Do it in code when
status: reference (svfire manual v48)
---
### Which way round to do it

| Do it in code when | Do it in a graph when |
| --- | --- |
| The same logic is wanted on many entities, or in many projects. | It belongs to one entity in one level. |
| It runs every frame over a lot of things, or the maths is long. | It is a handful of steps and reads better as a picture. |
| It needs engine interfaces a graph has no node for. | The nodes for it already exist. |
| The behaviour is settled and unlikely to change much. | It is still being tried out: a graph edit costs seconds, a rebuild costs minutes. |
| The two mix freely, and the usual shape of a project this size is the one svfire has: the heavy and reusable parts in C++, exposed as a small set of well-named nodes, and the decisions about this particular character and this particular menu left in graphs. |  |
