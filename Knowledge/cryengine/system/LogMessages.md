# Write to the log and the console
tags: log, crylog, cryalways, crywarning, console output, game.log, debug print, warning, error
about: Which log call to use and where the text ends up.
status: names checked against the CRYENGINE 5.7 headers (ISystem.h); written for this note, not run in a game
---
```cpp
CryLogAlways("[Door] '%s' opened after %.1f s", m_pEntity->GetName(), seconds);   // always written
CryLog("[Door] tick");                                                              // only at higher log_Verbosity
CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Door] '%s' has no mesh", m_pEntity->GetName());
CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_ERROR, "[Door] file missing: %s", szPath);
```

- The text also lands in Editor.log or Game.log in the project folder. Look there after a crash.
- "My log line never appears": it was CryLog. Use CryLogAlways, or set log_Verbosity higher.
- Start with a [Name] so you can filter, and name the entity. "no mesh" alone finds nothing.
- Not every frame. Log changes, or once: cryengine/debug/WarnOnce.
- In release builds without logging the calls are empty. Never put work into the arguments.
