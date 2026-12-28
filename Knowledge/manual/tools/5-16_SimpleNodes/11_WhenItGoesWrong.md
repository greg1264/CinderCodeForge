# 5.16 Simple Nodes: When it goes wrong
tags: simple, nodes, tools, svfire, manual, cryengine
about: When it goes wrong: Symptom, Generate is greyed, Build fails: a file can't be overwritten, The new node isn't in the menu, Node lines gone from Code/CMakeLists.txt
status: reference (svfire manual v48)
---
### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Generate is greyed | The Problems list under the node says why: an empty name, two pins with one name, a setting that doesn't exist ... |
| Flow node not in the menu; log says NOT registered | The engine change (5.17) isn't built, or the node's pins break a rule (the line says which). |
| Build fails: a file can't be overwritten | Sandbox was still open. Close it, then build Game. |
| The new node isn't in the menu | Sandbox wasn't restarted after the build. |
| Node lines gone from Code/CMakeLists.txt | Generate Solution rewrote it. Use right-click the .cryproject > Open CMake GUI instead; older copies are in OldBackups. |
