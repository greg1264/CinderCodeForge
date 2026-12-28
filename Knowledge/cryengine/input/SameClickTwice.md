# The click that starts something also triggers it
tags: click, double action, same frame, enter and exit, start frame, one press, nmainframeid
about: One press must not both open and use, or both get in and get out.
status: from the user's own working code (Components/BrushSpawner.cpp)
---
```cpp
m_startFrame = gEnv->nMainFrameID;                       // when placing starts

if (gEnv->nMainFrameID <= m_startFrame) return;          // the click that started it doesn't also place
```

The same for get in / get out on one key, or open a menu and press its first button: remember the frame, ignore the key in it.

When a key comes in through OnInputEvent, only set a request (m_enterRequested = true) and handle it in Update, where you know whether he is already in. Clear the request there, also when it is refused.
