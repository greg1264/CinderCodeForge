# 7.9 Graph nodes: Added in this engine build
tags: graph, nodes, built-in, svfire, manual, cryengine
about: These two are engine changes made for svfire, in CrySchematyc's Script/Graph/Nodes.
status: reference (svfire manual v48)
---
### Added in this engine build
These two are engine changes made for svfire, in CrySchematyc's Script/Graph/Nodes. They need the source-built engine (chapter 3.13).

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Sequentializer** ['m', 'In: In, Reset, Open, Close, Start Closed,'] ['m', 'Reverse'] ['m', 'Out: Step, Out 1 to Out N'] | Each In fires the next output in turn and wraps after the last, like Flow Graph's Logic:Sequentializer. N is 1 to 32, in its properties. Reverse counts down from where it is. Close blocks In until Open; Start Closed begins closed. Reset starts again from Out 1. |
|  |  |
| **Animation End Watcher** ['m', 'In: In, Update, Character Slot, Layer,'] ['m', 'Finish Normalized Time'] ['m', 'Out: start, end, Watching, Reached End,'] ['m', 'Normalized Time'] | In arms it on the newest non-looping animation on Layer (default 1) and fires start, or end at once when there is nothing to watch. Wire Update to the Update signal. end fires once, with Reached End true, when the animation passes Finish Normalized Time (default 0.98), or false if it leaves the layer first. |
|  |  |
