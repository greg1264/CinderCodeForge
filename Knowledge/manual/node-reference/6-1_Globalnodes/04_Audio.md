# 6.1 Global nodes: Audio
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Audio, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Audio
**C++:** Nodes::Audio, in Components/GlobalNodes.h. Defined at the end of Components/SimpleAudio.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Play Sound 2D** ['m', 'In: Sound Name'] ['m', 'Out: Played'] | Plays a sound flat, the same everywhere (UI, music); 3D settings are ignored. |
|  |  |
| **Play Sound At Position** ['m', 'In: Sound Name, Position'] ['m', 'Out: Played'] | Plays a sound at a point in the world; a 2D sound plays flat. |
|  |  |
| **Stop Sound** ['m', 'In: Sound Name'] ['m', 'Out: Stopped'] | Stops every playing copy of a sound, from any entity. |
|  |  |
| **Stop All Sounds** ['m', 'No pins'] | Stops every sound that is playing. |
|  |  |
| **Is Sound Playing** ['m', 'In: Sound Name'] ['m', 'Out: Playing'] | True while any copy of the sound is playing. |
|  |  |
| **Set Group Volume** ['m', 'In: Group, Volume'] ['m', 'Out: Set'] | Player volume for a group, e.g. Music 0.5 from an options menu; 0 is silent, 1 is as mixed in the sounds file. |
|  |  |
| **Get Group Volume** ['m', 'In: Group'] ['m', 'Out: Volume'] | The volume last set with Set Group Volume (1 if never set). |
|  |  |
| **Set Master Volume** ['m', 'In: Volume'] | Volume of everything; 0 is silent, 1 is normal. |
|  |  |
| **Get Master Volume** ['m', 'Out: Volume'] | The volume last set with Set Master Volume (1 if never set). |
|  |  |
