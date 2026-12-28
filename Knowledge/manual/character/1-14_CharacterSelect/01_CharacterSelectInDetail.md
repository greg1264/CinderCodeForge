# 1.14 Character Select: Character Select: in detail
tags: character, select, svfire, manual, cryengine
about: Character Select swaps mplayer's body.
status: reference (svfire manual v48)
---
## 1.14 Character Select: in detail
Character Select swaps mplayer's body. It gives the **Animated Mesh** a
new File and reloads it, the same way editing File in the Properties panel does. The entity, its components and its graphs stay as they are, so one set of graphs serves every character.
Each character's clips live in a folder of their own. The Animation Sets (chapter 1.6) find clips by folder and name, so to the animation side a new character is just a new folder.
Figure 1.23. Character Select on mplayer. Character 1 is the original, elvin; Character 2 is demon. From / To are empty here because the graph moves the folders.
