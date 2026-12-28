# 4.8 When a graph does nothing
tags: when, graph, does, nothing, logic-in-schematyc, svfire, manual, cryengine
about: Work down this list before taking a graph apart.
status: reference (svfire manual v48)
---

# 4.8 When a graph does nothing
Work down this list before taking a graph apart.

> **Quick start**
> 1. A ***** next to the graph name? Save it.
> 2. Changed the class? Reload the level, so the entity is not an old copy.
> 3. A wire into an input beats the number typed in it.
> 4. Add a **Log** node. It answers most questions at once.
> 5. Check the console for **[HUD Layout]**, **[UI Menu]**, **[Player Abilities]**... warnings.


> **Tip**
> The **Debug Log** component puts log lines on screen, for when the game has the mouse.


> **Common Mistake**
> Only the first thing happens? An execution wire is missing. Value wires do not carry execution.


### It works if…

**It works if…**
- The Log node prints when the graph runs.

*Every setting and node is on the next pages: "4.8 When a graph does nothing: in detail".*

## 4.8 When a graph does nothing: in detail
Graph problems are nearly always one of a short list, and none of them announce themselves. Work down it before taking the graph apart.

| Symptom | Cause and fix |
| --- | --- |
| Nothing happens at all | The file is unsaved. A ***** next to the graph name in the Script Browser means the running game is still using the old version. |
| Nothing happens in game, but it looks right | The graph is on the class, but the entity in the level is an older copy of it. Reload the level after changing the class. |
| A node ignores the number you typed | Something is wired to that input. A wire always beats a typed value; typed values are only used on inputs with no wire. |
| A value is right one frame and wrong the next | Two graphs write it. A Log node on each writer, showing alternating numbers, confirms it in seconds. |
| A Switch case never fires | The string does not match. Add a Default branch with a Log node and read what actually arrived. |
| A signal never arrives | The receive node is on a different class from the sender, or the name is not the one being sent. |
| It worked before a rebuild | A node's GUID changed in code, so the saved graph no longer resolves it (chapter 3.12). The node shows as missing rather than wrong. Right-click the project's .cryproject file and run Generate/repair metadata. |
| Only the first of several things happens | An execution wire is missing further along. Outputs that carry values do not carry execution. |


### Two tools worth using earlier than feels necessary
• The **Log** node. A string and a value into the console costs nothing and answers most questions
immediately. Take them out afterwards; one left in an Update graph writes every frame. • The **Debug Log** component, which puts the same lines on the screen instead of in the console. It is the only way to read them while the game has the mouse and the console is closed.
The console and Game.log also carry the components' own messages, tagged **[HUD Layout]**, **[UI Menu]**, **[UI Sprite]**, **[Console]** and **[Player Abilities]**. A successful load says what it applied, and a bad file, name or index is a warning rather than a silence.

