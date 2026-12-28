# 4.1 Where a graph lives
tags: where, graph, lives, logic-in-schematyc, svfire, manual, cryengine
about: Know the pieces of a Schematyc entity before you build.
status: reference (svfire manual v48)
---

# 4.1 Where a graph lives
Know the pieces of a Schematyc entity before you build.

> **Quick start**
> 1. **Variables**: this entity's own values. Set [name] and Get [name].
> 2. **Signals**: things this entity can announce.
> 3. **Construction graph**: runs once as the entity is built. Register keys here.
> 4. **Graphs**: each starts from a signal, like Start or Update.
> 5. **Functions**: Begin to Return, run only when called.


> **Tip**
> One graph per thing that can happen, named after its signal. Not one huge Update graph.


> **Common Mistake**
> The construction graph runs in the editor too. Anything that needs other entities does not belong there.


### It works if…

**It works if…**
- Each graph is small and named after what starts it.

*Every setting and node is on the next pages: "4.1 Where a graph lives: in detail".*

## 4.1 Where a graph lives: in detail
A Schematyc entity is a class, not a single graph. The Script Browser on the left holds everything that class owns, and the pieces are worth telling apart before building anything: a variable is not a signal, and a function is not a graph that runs by itself.

| Piece | What it is |
| --- | --- |
| Variables | The class's own values. **Set [name]** writes one, **Get [name]** reads it. They live as long as the entity does and reset with the level. |
| Signals | Things this class can announce. Adding one gives every graph on the class a receive node for it and a Send node to fire it. |
| Construction graph | Runs once as the entity is built, in the editor as well as in game. Registering keys belongs here (chapter 1.2); anything needing other entities does not. |
| Graphs | The ordinary ones, started by a signal: **Start**, **Update**, an input signal, or one of your own. |
| Functions | Graphs with a **Begin** and a **Return** that something else calls. They do not run on their own. |

Splitting by signal rather than by size is what keeps this workable. One graph per thing that can happen, named after the signal that starts it, beats one enormous Update graph that does everything.

