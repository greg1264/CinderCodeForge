# 7.8 How a graph runs
tags: how, graph, runs, built-in, svfire, manual, cryengine
about: Signals start graphs, flow wires carry the run from node to node, and data wires carry values.
status: reference (svfire manual v48)
---

# 7.8 How a graph runs
Signals start graphs, flow wires carry the run from node to node, and data wires carry values.

> **Quick start**
> 1. A graph starts at a signal: Start, Update, a component's signal or one of your own.
> 2. White flow wires go from Out to In, one node at a time, in the same frame.
> 3. Data wires carry values. A wired value always beats a typed one.
> 4. Nodes with no In, such as Get and GetEntity, are read when a node using their value runs.
> 5. Functions you make start at Begin and end at Return.


> **Tip**
> Use Update only where something must happen every frame. A class with no Update receiver costs nothing per frame.


> **Common Mistake**
> Expecting a node to run without a flow wire into In. Only data-only nodes (Get, GetEntity, GetObjectId) run that way.


### It works if…

**It works if…**
- A Log node on the path prints when the signal fires.
- Changing a wired value changes what the next node gets.

*Every setting and node is on the next pages: "7.8 How a graph runs: in detail".*

## 7.8 How a graph runs: in detail
Schematyc is event driven. Nothing in a graph runs on its own: a signal starts it, and the run follows the flow wires until it reaches a node with nothing connected after it. One input can take many wires; an output fires the nodes on its wires in turn.

| Part | What it is |
| --- | --- |
| Signal graph | A graph that starts at a Signal::Receive node. Most of svfire's graphs are these. |
| Construction graph | Runs once as the entity is built, in the editor as well as in game (chapter 4.1). Only functions marked for it can be used there. |
| Function | Made in the Script Browser; runs from a Function node, Begin to Return, and can have inputs and outputs. |
| Variable | A value stored on the object. Get reads it, Set writes it. svfire keeps lasting values in game tokens instead (chapter 4.2). |
| Signal | One of your own, sent with Signal::Send (chapter 4.3). |
| Timer | Fires its own signal after its Duration (chapter 7.7). |
| State machine and states | Each state has its own signal graphs and timers; the State node selects one. |
| Component | An engine or Game.dll component on the class; its nodes and signals come with it. |


### Flow rules worth knowing
• Everything a signal starts finishes in the same frame. Use a timer, a Delay (chapter 4.5) or the next Update
to wait. • Sequence runs its outputs one after another in that frame; For and Array - For Each repeat their Loop output in it. • A node only reads its data inputs when it runs, so the value is whatever is on the wire at that moment. • Chapter 4.8 lists what to check when a graph does nothing.

