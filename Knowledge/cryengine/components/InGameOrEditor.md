# Am I in the game or in the editor?
tags: isgameorsimulation, iseditor, isediting, editor, game mode, simulation, update in editor
about: Update runs in the editor as well. Which check to use.
status: from the user's own working code (Components/Door.cpp, Components/EntitySpawner.cpp)
---
```cpp
gEnv->IsGameOrSimulation()                    // game mode, simulation (Ctrl+P) or the game .exe: movement and game logic
!(gEnv->IsEditor() && gEnv->IsEditing())      // the game .exe, or Sandbox while it isn't editing: spawning
gEnv->IsEditor()                              // Sandbox is running, also while in game mode
```

- Every Update that changes something starts with this check. Without it a door opens while the level is being edited, and that gets saved.
- Nodes can be called in the editor too (a graph preview): check there as well when they move or spawn.
- Previews (a gizmo, a debug shape) are the exception: they draw in the editor on purpose.
- Check gEnv, gEnv->pRenderer and gEnv->pInput for nullptr before use: they aren't there at every moment.
