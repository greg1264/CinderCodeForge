# 3.20 Character Select from code: Rules it keeps
tags: character, select, from, code, logic-in-code, svfire, manual, cryengine
about: • Nothing goes into the graph from inside a node: Character Changed is sent from the next Update (chapter 3.12).
status: reference (svfire manual v48)
---
### Rules it keeps
• Nothing goes into the graph from inside a node: Character Changed is sent from the next Update (chapter
3.12). • Esc (Reset with nParam[0] == 0): the Animated Mesh gets its own File and Default Animation back and reloads, unless an unbind is still queued, and each Animation Set restores its own folder.
