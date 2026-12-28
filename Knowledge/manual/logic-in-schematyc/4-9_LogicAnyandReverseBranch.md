# 4.9 Logic Any and Reverse Branch
tags: logic, any, and, reverse, branch, logic-in-schematyc, svfire, manual, cryengine
about: Join several paths back into one, like Flow Graph.
status: reference (svfire manual v48)
---

# 4.9 Logic Any and Reverse Branch
Join several paths back into one, like Flow Graph.

> **Quick start**
> 1. Add **Logic Any** (Logic Utilities). Rename it on the entity.
> 2. Wire each path into **Any Input** with its own **Index**.
> 3. Handle **Any Out** once, and Switch on Index.
> 4. Joining a True and a False path? **Reverse Branch**: True In and False In, one Out.


> **Tip**
> Three buttons can call Any Input with Index 1, 2 and 3, and one Any Out graph handles them all.


> **Common Mistake**
> A chain that calls back into itself is stopped after 32 levels with a warning.


### It works if…

**It works if…**
- Any Out fires from every path, with the right Index.

*Every setting and node is on the next pages: "4.9 Logic Any and Reverse Branch: in detail".*

## 4.9 Logic Any and Reverse Branch: in detail
Two Flow Graph habits do not carry over. A Schematyc node has one execution input, and a signal's outputs only exist in the graph that received it. So "any of these paths carries on from here" and "two inputs, one output" need a component. These two do it.

### Logic Any
Flow Graph's Logic:Any. Wire as many paths as you like into **Any Input**, each with its own Index, and handle **Any Out** once. It fires straight away with what it was given.

| Node | What it does |
| --- | --- |
| Any Input | Index, Text and Number in. Fires Any Out now with them. |
| Any Out (signal) | The Index, Text and Number of the input that fired. |
| Get Last Any | The most recent values. Index is 0 when nothing has come in yet. |

Three buttons, for example, each call Any Input with Index 1, 2 and 3, and one Any Out graph switches on Index.

### Reverse Branch
Branch splits one path into True and False. Reverse Branch joins two back into one: **True In** and **False In** both come out of **Reverse Branch Out**, with Value saying which fired.

| Node | What it does |
| --- | --- |
| True In | Fires Reverse Branch Out now with Value true. |
| False In | Fires Reverse Branch Out now with Value false. |
| Reverse Branch Out (signal) | Value: true for True In, false for False In. |
| Get Last Value | True if True In fired most recently; false if False In did, or neither has. |

Both are under Logic Utilities. Add one component per join and rename it on the entity (chapter 1.1), so the nodes read as menuany::Any Input. A chain that calls back into itself is stopped after 32 levels with a warning, instead of hanging Sandbox.

### Set String
Flow Graph's String:SetString. Type the text once in Value; Out carries it to as many text pins as you wire it to. It is a global node, under String, so every graph has it and no component is needed.

| Node | What it does |
| --- | --- |
| String::Set String | Value in, Out out, when the node runs. Every node after it can read Out. |
| Use it where the same text would otherwise be typed into several nodes: a character's name going to Apply Player Character and to a Log node, say, or one folder path used by more than one set. |  |
| Set String lives in LogicAny.cpp, next to Logic Any and Reverse Branch. Like every node, it only runs when flow reaches it, so put it before the nodes that read Out. |  |


