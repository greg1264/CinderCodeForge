# 5.16 Simple Nodes
tags: simple, nodes, tools, svfire, manual, cryengine
about: Make a Schematyc node, and its Flow Graph twin, by picking pins and a Logic: no C++ to type. Flow nodes with many In and Out pins come ready
status: reference (svfire manual v48)
---

# 5.16 Simple Nodes
Make a Schematyc node, and its Flow Graph twin, by picking pins and a Logic: no C++ to type. Flow nodes with many In and Out pins come ready from templates. A Sandbox pane: Tools > Simple Nodes.

> **Quick start**
> 1. **Tools > Simple Nodes**. First time: **Settings...**, check **Project root** (your svfire folder) and **Engine** **root**.
> 2. **From template...**, pick **Gate**, **OK**.
> 3. **Generate...**: look over the files it will write, then **Write files**.
> 4. Close Sandbox. Build **Game** (no CMake). Start Sandbox.
> 5. In a Schematyc graph: right-click, type **My Gate**. Wire it like any node.


> **Tip**
> New nodes compile inside Nodes/SimpleNodesRegistry.cpp, so a new node never needs CMake. Just build Game.


> **Common Mistake**
> Flow nodes (all templates, and Type **Flow**) need the game flow nodes engine change (5.17) once. Without it the log says NOT registered and the node isn't in the menu.


### It works if…

**It works if…**
- Generate... ends with "No CMake: just build Game. Restart Sandbox."
- After the build, My Gate is in the Schematyc right-click menu.
- In passes to Out only after Open, and stops after Close.

*Every setting and step is on the next pages: "5.16 Simple Nodes: in detail".*

## 5.16 Simple Nodes: in detail
The pane shows the node as it will look on the left and its properties on the right. Problems are listed under the node; Generate and Save as new stay greyed until there are none.

### Toolbar

| Button | What it does |
| --- | --- |
| **New** | Starts an empty node. Files already written stay as they are. |
| **From template...** | A ready flow node: Any, Any (data only), Is Editor, Sequentializer, Gate, Once, Counter, Route By Number. Only Generate is left to do. |
| **Open...** | Opens a node made here (its .cpp) to change it, or any component .cpp to look at its nodes. |
| **Generate...** | Shows every file and CMakeLists line first. Nothing is written until **Write files**. With a new Name it renames the node: same GUID, old files removed, graphs keep their wires. |
| **Save as new...** | Writes the node as a NEW node: new name, new GUID. The node it came from stays as it is. |
| **Settings...** | Project root (the folder with Code and Assets) and Engine root (the folder with Code/CryEngine). |


### Node types

| Type | Pins and when it runs |
| --- | --- |
| **Action** | In runs the Logic, then Out fires. |
| **Branch** | In runs the Logic, then True or False fires. The Schematyc node gets an Is True output instead (a Schematyc function has one Out): wire it into Schematyc's Branch. |
| **Calculate** | Value only, no In / Out. Schematyc: runs whenever a node reading its outputs runs, like Get. Flow Graph: at start and whenever an input changes. |
| **Timer** | Flow Graph only: Start, Stop, Interval. Tick fires every Interval seconds (0 = every frame). |
| **Flow** | Schematyc only, needs 5.17. Any number of In and Out pins, repeated pins, settings in the properties panel, values remembered per entity, and Code you write. |


## 5.16 Simple Nodes: nodes with a Logic
Action, Branch and Calculate nodes run a Logic: a ready piece of C++ picked from a list. You set the pins; the tool writes the Schematyc node, the Flow Graph node and a C++ call that does the same, so code can use it too.

### Node

| Field | What it does |
| --- | --- |
| **Type** | Action, Branch, Calculate, Timer or Flow (page before). |
| **Name** | On the node, e.g. Add Numbers. Without spaces it is also the file name: Nodes/AddNumbers.cpp. |
| **Group** | Where the node is listed, e.g. Simple Math. |
| **Description** | The tooltip. Empty = the Logic's description. |
| **CMakeLists, Project, Browse...** | Which CMakeLists the files belong to. **Project** = your Code/CMakeLists.txt (builds Game). |
| **Folder** | Folder for the files, next to that CMakeLists, e.g. Nodes. |
| **Schematyc node, Flow Graph** **node** | Which nodes to make. The C++ call is always made. |


### Logic and pins

| Field | What it does |
| --- | --- |
| **Category, Logic** | Over 100 ready Logics in groups: Math, Integer, Compare, Bool, Text, Convert, Entity, Time, Debug, Console, Signal. None (pins only) = no Logic. |
| **<slot> from** | Which input pin feeds each Logic slot. Auto picks a pin of the same type. |
| **<slot> goes to** | Which output pin gets each result. |
| **Decide with (Bool)** | Branch only: the Bool that picks True or False. |
| **Make pins from Logic** | Adds a pin for every slot that has none yet, named after the slot. |
| **Pins** | How many. More adds Float pins at the end; fewer removes from the end. |
| **Name, Type, Help** | The pin's name on the node, its type (String, Float, Int, Bool, Entity) and help text. |


> **Example**
> A Round node: Type **Calculate**, Category **Math**, Logic **Round**, **Make pins from Logic**, Name Round Float Value, **Generate...**. Build Game.


## 5.16 Simple Nodes: flow nodes and templates
A flow node works like a Flow Graph node: several In pins, several Out pins, and it remembers things for each entity. The quickest way in is a template: pins, settings and Code are filled in, so you only press Generate. Change names or pins first if you like.

### Templates

| Template | What it makes |
| --- | --- |
| **Any** | <Type> Any: whichever In fires passes its Value on to Result, then Out fires (the most recent wins). Which = the number of that In. Inputs (properties panel) = how many. Value type String, Float, Int, Bool or Entity. |
| **Any (data only)** | No In / Out: Result = the Value that changed most recently. The same value sent again isn't noticed. |
| **Is Editor** | Is Editor (running in Sandbox) and In Game Mode (Ctrl+G), like Flow Graph's Game:Start InEditor / InGame. Nothing to wire in. |
| **Sequentializer** | My Sequentializer: each In fires the next Out and wraps after the last. Reset, Close / Open, Reverse; Outputs in the properties panel. |
| **Gate** | My Gate: In passes to Out only while open. Open / Close switch it; Start Closed begins closed. |
| **Once** | My Once: In passes the first time only. Reset lets one more through. |
| **Counter** | My Counter: every In adds 1 to Count and fires Out. Reset sets Count to 0. |
| **Route By Number** | In fires the Out whose number is Number; nothing when it is out of range. Outputs in the properties panel. |


## 5.16 Simple Nodes: the flow node panel

| Section | What goes in it |
| --- | --- |
| **Input pins, Output pins** | Exec = a flow pin (the triangle). As many as you like. Data pins get a Default. |
| **Copies** | One pin, or one copy per a setting's value: In %d becomes In 1, In 2 ... (like the Sequentializer's Out 1 to Out N). |
| **Settings** | Whole numbers in the properties panel of each copy of the node in a graph, saved with the graph: Name, Saved as, Default, Min, Max. |
| **Remembered values** | Values kept between runs, separately for every entity (the Sequentializer's place in the sequence). They start again each game. |
| **Code** | C++ that runs every time an Exec input fires. **Insert a name...** puts a name in; **Edit in a** **bigger window...** for long Code. |


## 5.16 Simple Nodes: Code and files

### Names in the Code

| Write | Means |
| --- | --- |
| **{Reset} (an Exec input)** | True when that In fired. |
| **{Value} (a data input)** | Its value. A repeated one: {Value %d}(number). |
| **{Result} = ... (a data output)** | Sets the output. A repeated one: {Result %d}(number, value). |
| **Fire({Out}), Fire({Out %d}, n)** | Fires an Exec output. |
| **{Count}, {Total}** | A setting's value; a remembered value (read or set). |
| **{fired number}, {entity}** | Which copy of a repeated In fired (1, 2 ...); the entity running the graph. |
| **return** | Stops early. Remembered values and outputs are kept either way. |

The Any template's whole Code, for a String Any:
`// Any In: pass that In's Text on (the most recent one wins).` `{Result} = {Text %d}({fired number});` `{Which} = {fired number};` `Fire({Out});`

### What Generate writes

| Part | Where |
| --- | --- |
| **Node files** | Nodes/<Name>.cpp and .h. Their first lines hold the node's settings, so Open... reads it back. |
| **Registry** | Nodes/SimpleNodesRegistry.cpp includes every node file. Only the first node ever adds it (and Nodes/SimpleNodes.h) to the CMakeLists: CMake that once. |
| **CMakeLists** | Checked in a temp copy before it is written. Backup CMakeLists.txt.bak; older ones go to OldBackups (last 10 kept). |
| **After writing** | The status line says what to build, e.g. No CMake: just build Game. Restart Sandbox. |


## 5.16 Simple Nodes: hand-written nodes
**Open...** also takes any component .cpp, e.g. Components/Door.cpp. It lists the component, its properties, function nodes, signals and global nodes, with a preview. Pick a node and press **Edit this node...** to change its name, help texts or Flow Graph twin; the rest is read only.
Pins are drawn in Schematyc's colours: Bool green, Int orange-red, Float mint, String purple, Vec3 yellow, Entity and the rest grey.

### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Generate is greyed | The Problems list under the node says why: an empty name, two pins with one name, a setting that doesn't exist ... |
| Flow node not in the menu; log says NOT registered | The engine change (5.17) isn't built, or the node's pins break a rule (the line says which). |
| Build fails: a file can't be overwritten | Sandbox was still open. Close it, then build Game. |
| The new node isn't in the menu | Sandbox wasn't restarted after the build. |
| Node lines gone from Code/CMakeLists.txt | Generate Solution rewrote it. Use right-click the .cryproject > Open CMake GUI instead; older copies are in OldBackups. |


## 5.16 Simple Nodes: errors under the canvas
Generate stays greyed until the error list is empty. Each line says what the Logic still needs: here the Value input has no Float pin feeding it and the Result goes to no output pin. **Make pins from Logic** adds the missing pins.

