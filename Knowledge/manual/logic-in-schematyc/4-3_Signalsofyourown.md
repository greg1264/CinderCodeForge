# 4.3 Signals of your own
tags: signals, your, own, logic-in-schematyc, svfire, manual, cryengine
about: Split a graph in two with a signal.
status: reference (svfire manual v48)
---

# 4.3 Signals of your own
Split a graph in two with a signal.

> **Quick start**
> 1. In the Script Browser, add a signal. Give it the outputs it carries.
> 2. Send it where the thing happens. It shows as a **Send** node.
> 3. Start a new graph from its receive node. Put the work there.


> **Tip**
> Nothing is wired between the two halves, so either side can change without touching the other.


> **Common Mistake**
> A class signal stays on this entity. To reach another entity, use a signal by name (4.4).


### It works if…

**It works if…**
- The receiving graph runs when the signal is sent.

*Every setting and node is on the next pages: "4.3 Signals of your own: in detail".*

## 4.3 Signals of your own: in detail
A class's own signal is the cleanest way to split a graph in two. The sending side does its part and announces what happened; the receiving side is a separate graph that starts from that signal. Nothing is wired between them, so either side can be rearranged without touching the other.

| Step | Do this |
| --- | --- |
| 1 | Add a signal to the class in the Script Browser and give it the outputs it should carry, for example **weaponaction** carrying **switch**. |
| 2 | Send it from wherever the thing happens. It appears as a Send node with an input per output. |
| 3 | Start a new graph from the receive node, and put the work there. |

Both kinds appear in that one graph, which is the usual mix. A class signal stays on this entity; a signal by name leaves it. The next chapter is about the second kind.

