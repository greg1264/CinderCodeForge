# 5.16 Simple Nodes: Logic and pins
tags: simple, nodes, tools, svfire, manual, cryengine
about: Logic and pins: Field, **Category, Logic**, **<slot> from**, **<slot> goes to**, **Decide with (Bool)**, **Make pins from Logic**, **Pins**
status: reference (svfire manual v48)
---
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
