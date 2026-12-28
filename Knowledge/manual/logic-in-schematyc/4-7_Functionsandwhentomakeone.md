# 4.7 Functions, and when to make one
tags: functions, and, when, make, one, logic-in-schematyc, svfire, manual, cryengine
about: Reuse a run of nodes instead of copying it.
status: reference (svfire manual v48)
---

# 4.7 Functions, and when to make one
Reuse a run of nodes instead of copying it.

> **Quick start**
> 1. The same nodes appear twice? Make a function.
> 2. Add it in the Script Browser. Build it between **Begin** and **Return**.
> 3. Call it from any graph on the class. It is listed under the class's name.


> **Tip**
> Want something else to react, not wait? That is a signal, not a function.


> **Common Mistake**
> A function for one or two nodes costs more reading than it saves.


### It works if…

**It works if…**
- The four FMove functions in 1.4 replace four copies of the same nodes.

*Every setting and node is on the next pages: "4.7 Functions, and when to make one: in detail".*

## 4.7 Functions, and when to make one: in detail
A function is a graph with **Begin** and **Return**. It does not run on its own: something calls it, and it appears in the Add Node menu under the class's own name. The four **FMove** graphs in chapter 1.4 are the clearest example, and the reason for them is plain, because the same eight nodes would otherwise be copied four times.
• **Make one** when the same run of nodes appears twice, or when a branch of a graph has grown big enough
that the rest is hard to follow. • **Make one** when a piece of work needs to be startable from several places, for example both from Start and from an input. • **Don't** for a single node or two. The call costs more reading than the nodes save. • **Don't** when what you actually want is for something else to react. That is a signal, not a call: a function makes the caller wait, a signal does not.

### The C++ equivalents, and the line between them
Section 3 is the same set of ideas in the other language, and it is useful to know which is which when reading either:

| In a graph | In code |
| --- | --- |
| A class variable | A member on the component. |
| A game token | Global state, or a static on a component. |
| A class signal | A signal struct sent with **ProcessSignal** (chapter 3.6). |
| A signal by name | One of the 51 registered signals, sent by name (chapter 3.6). |
| A Signal Gate | A bool member, or a free function the other side asks, like **IsHUDSuppressed** (chapter 3.11). |
| A function graph | A method on the component. |
| An Update graph | The **Update** case in ProcessEvent (chapter 3.3). |
| Anything in the left column can be moved to the right one without the rest of the project noticing, as long as the nodes it exposes keep their names and their GUIDs. That is the usual path here: build it in graphs until it works and stops changing, then move the heavy part into C++ and leave the decisions in the graph. |  |


