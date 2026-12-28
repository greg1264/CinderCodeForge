# 5.12 Signal Map: Rename, Delete and Undo
tags: signal, map, tools, svfire, manual, cryengine
about: • They first scan the whole Assets folder, then list everything the change touches.
status: reference (svfire manual v48)
---
### Rename, Delete and Undo
• They first scan the whole Assets folder, then list everything the change touches. Cancel has the focus. • Then you type the signal's name (or undo) to unlock the button. • Delete is blocked while any graph still has that signal's node. Undo is blocked if it would remove one a
graph uses. • **Undo last change** puts NamedSignals.cpp back to the copy from before the last change, and warns if the file was edited since. • Every change first copies NamedSignals.cpp into CrySignalMap_backups in the project folder, with a journal.json. Backups are never deleted. • Only the lines of SIGNAL_BY_NAME_LIST change, and the file keeps its line endings. If the file changed on disk since it was read, nothing is written.
Signal Map and SimpleUI are Sandbox plugins in the engine source (Code/Sandbox/Plugins/EditorSignalMap and EditorSimpleUI). Rebuild them with the engine solution, not the Code project (chapter 3.13).
