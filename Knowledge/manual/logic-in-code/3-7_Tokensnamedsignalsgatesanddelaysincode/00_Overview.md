# 3.7 Tokens, named signals, gates and delays in code
tags: tokens, named, signals, gates, and, delays, code, logic-in-code, svfire, manual, cryengine
about: The code side of what graphs use most.
status: reference (svfire manual v48)
---
# 3.7 Tokens, named signals, gates and delays in code
The code side of what graphs use most.

> **Quick start**
> 1. Tokens: **gEnv->pGameFramework->GetIGameTokenSystem()**, then **FindToken** or **SetOrCreateToken**.
> 2. Watch a token: a listener, with a name check first in the callback.
> 3. Signals by name: one send function. Graphs receive them, C++ does not.
> 4. Gates and delays: in code, use a bool and a countdown instead.


> **Tip**
> A countdown in code is three lines: subtract frame time, check for zero, act. Player Abilities does its cooldowns this way.


> **Common Mistake**
> A token listener must UnregisterListener in the destructor. Otherwise the next token change crashes.


### It works if…

**It works if…**
- The token value changes in the graph too.

*Every setting and node is on the next pages: "3.7 Tokens, named signals, gates and delays in code: in detail".*
