# 7.9 Graph nodes
tags: graph, nodes, built-in, svfire, manual, cryengine
about: Every node that comes with Schematyc itself: Branch, Switch, Sequence, loops, arrays, signals and the rest.
status: reference (svfire manual v48)
---
# 7.9 Graph nodes
Every node that comes with Schematyc itself: Branch, Switch, Sequence, loops, arrays, signals and the rest.

> **Quick start**
> 1. Right-click in the graph for Add Node. These nodes are at the top level, not under a component.
> 2. Branch splits on a Bool; Switch splits on a number or a string.
> 3. Sequence runs several things in order; For repeats.
> 4. Signal::Send and Signal::Receive are signals of your own; Get and Set are variables.
> 5. Sequentializer and Animation End Watcher were added to this engine build; stock 5.7.1 does not have them.


> **Tip**
> Switch on a String is how one signal fans out by name (chapter 4.6). Unmatched text goes to Default, so wire a Log there.


> **Common Mistake**
> Leaving a Switch case empty. The editor reports "Empty case!" and the graph does not compile.


### It works if…

**It works if…**
- Each output fires when it should with a Log node on it.
- Sequence outputs run top to bottom.

*Every setting and node is on the next pages: "7.9 Graph nodes: in detail".*
