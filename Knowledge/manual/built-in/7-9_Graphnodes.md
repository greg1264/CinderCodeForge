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

## 7.9 Graph nodes: in detail
Read from the engine's Script/Graph/Nodes. Where Add Node and the node's title differ, both are given. The last column of each row is how the same thing is written in C++.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Branch** ['m', 'In: In, Value (Bool)'] ['m', 'Out: True, False'] | Goes on through True or False, by Value. |
|  |  |
| **Switch** ['m', 'In: In, a value of the chosen type'] ['m', 'Out: Default, one output per case'] | Goes on through the output whose case matches the value; no match goes to Default. Cases are typed in the node's properties. The value can be Int32, UInt32, Int64, UInt64 or String. |
|  |  |
| **Sequence** ['m', 'In: In'] ['m', 'Out: one output per name in its properties'] | Runs each output in turn, top to bottom, in the same frame. Output names must be unique. |
|  |  |
| **For** ['m', 'In: In, Begin, End, Break'] ['m', 'Out: Out, Loop, Pos'] | Loop fires once for each Pos from Begin up to End minus 1, then Out. Break stops the loop. |
|  |  |
| **Array::Add (title: Array - Add)** ['m', 'In: In, Array, a value'] ['m', 'Out: Default'] | Adds the value to the end of the array. |
|  |  |
| **Array::For Each (title: Array - For** **Each)** ['m', 'In: In, Array'] ['m', 'Out: Out, Loop, the element'] | Loop fires once per element, with the element on its pin, then Out. |
|  |  |
| **Array::Remove By Value (title:** **Array - Remove By Value)** ['m', 'In: In, Array, a value'] ['m', 'Out: Default'] | Removes every element equal to the value. |
|  |  |
| **Set** ['m', 'In: In, Value'] ['m', 'Out: Out'] | Writes a variable. In this engine build it can also write a component property (chapter 3.17). |
|  |  |
| **Get** ['m', 'In: (none)'] ['m', 'Out: Value'] | Reads a variable, or a component property, whenever a node that uses Value runs. No flow pins. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Function** ['m', "In: In, the function's inputs"] ['m', "Out: Out, the function's outputs"] | Calls a function: an engine or Game.dll one, or one made in this class. In this engine build a function flagged Pure gets no In/Out; no stock or svfire function sets that flag (chapter 3.17). |
|  |  |
| **Begin** ['m', 'In: (none)'] ['m', "Out: Out, the function's inputs"] | The start of a function made in the graph. |
|  |  |
| **Return** ['m', "In: In, the function's outputs"] ['m', 'Out: (none)'] | The end of a function made in the graph; its outputs are set here. |
|  |  |
| **Signal::Receive** ['m', 'In: (none)'] ['m', "Out: Out, the signal's pins"] | Starts a graph when the signal arrives: Start, Stop, Update, a component's signal, or one of your own. |
|  |  |
| **Signal::Send** ['m', 'In: In, EntityId or ObjectId by Target, the'] ['m', "signal's inputs"] ['m', 'Out: Out'] | Sends one of your own signals. Target, in its properties: Self, Object, Broadcast to all objects, or Entity (the default). |
|  |  |
| **State** ['m', 'In: Select'] ['m', "Out: the state's signals and timers"] | For state machines: Select goes to the state; its outputs fire on the signals and timers that state listens to. |
|  |  |
| **Action** ['m', "In: Start, the action's properties"] ['m', "Out: the action's signals"] | Starts an action, such as the entity timer in chapter 7.7; its outputs are the action's signals. |
|  |  |
| **Expand** ['m', 'In: In (a signal)'] ['m', "Out: Out, the signal's pins"] | Splits a signal into its pins. |
|  |  |
| **Format String** ['m', 'In: In, the inputs added in its properties'] ['m', 'Out: Out, Result'] | Joins constant text and inputs, in the order listed in its properties, into Result. |
|  |  |
| **GetEntity (title: GetEntityId)** ['m', 'In: (none)'] ['m', 'Out: Entity'] | This entity's id. No flow pins. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetObjectId** ['m', 'In: (none)'] ['m', 'Out: ObjectId'] | This Schematyc object's id. No flow pins. |
|  |  |


### Added in this engine build
These two are engine changes made for svfire, in CrySchematyc's Script/Graph/Nodes. They need the source-built engine (chapter 3.13).

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Sequentializer** ['m', 'In: In, Reset, Open, Close, Start Closed,'] ['m', 'Reverse'] ['m', 'Out: Step, Out 1 to Out N'] | Each In fires the next output in turn and wraps after the last, like Flow Graph's Logic:Sequentializer. N is 1 to 32, in its properties. Reverse counts down from where it is. Close blocks In until Open; Start Closed begins closed. Reset starts again from Out 1. |
|  |  |
| **Animation End Watcher** ['m', 'In: In, Update, Character Slot, Layer,'] ['m', 'Finish Normalized Time'] ['m', 'Out: start, end, Watching, Reached End,'] ['m', 'Normalized Time'] | In arms it on the newest non-looping animation on Layer (default 1) and fires start, or end at once when there is nothing to watch. Wire Update to the Update signal. end fires once, with Reached End true, when the animation passes Finish Normalized Time (default 0.98), or false if it leaves the layer first. |
|  |  |


