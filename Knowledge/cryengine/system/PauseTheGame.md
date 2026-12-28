# Pause the game
tags: pause, pausegame, unpause, pause menu, freeze, isgamepaused, stop time
about: Stop the world and keep the menu alive.
status: names checked against the CRYENGINE 5.7 headers (IGameFramework.h); written for this note, not run in a game
---
```cpp
gEnv->pGameFramework->PauseGame(true, false);          // pause, not forced
if (gEnv->pGameFramework->IsGamePaused()) { }
gEnv->pGameFramework->PauseGame(false, false);
```

- While paused the game clock stands still, so your update may get a frame time of 0. Divide by it and you get infinity: guard with `if (frameTime <= 0.0f) return;`.
- Animate the menu with the UI clock: cryengine/system/FrameTimeAndClocks.
- Take the pause back when the menu goes for **any** reason: closed, level changed, game mode left, component removed.
- Only the one who paused may unpause. Keep a member `m_pausedByMe`.
- Multiplayer has no pause.
