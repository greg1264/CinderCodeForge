# A new character isn't ready in its first frame
tags: attachment, weapon, character swap, attachment manager, first frame, hand, delay, auto attach, 2667
about: Wait a moment before attaching things to a character that was just loaded or spawned.
status: from the user's own working code (Components/CharacterSelect.cpp, Components/AISpawnZone.cpp)
---
A character made in this frame may not have its attachment manager ready. Attaching a weapon at once crashes or does nothing.

```cpp
constexpr float kReattachDelay = 0.3f;         // seconds after the new body is in
```

- Count the delay down in Update, then try. Not there yet: try again on the next frames, with a limit (20 times).
- **Detaching is queued by the engine.** Don't remove or replace the body while an unbind is still under way (AttachmentManager.cpp 2667 assert). When the whole character goes in this frame, don't unbind at all.
- Hide the weapon while it is off the hand, and show it again on every way out.
- A model that didn't load: put the old one back, don't leave the player invisible.
