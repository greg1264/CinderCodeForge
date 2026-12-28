# 3.9 The character in code instead
tags: the, character, code, instead, logic-in-code, svfire, manual, cryengine
about: Move and turn the player from C++ rather than graphs.
status: reference (svfire manual v48)
---
# 3.9 The character in code instead
Move and turn the player from C++ rather than graphs.

> **Quick start**
> 1. Get the **Input** and **Camera** components in CPlayerComponent.
> 2. **RegisterAction** and **BindAction** for each key.
> 3. Press sets a flag, release clears it.
> 4. In Update: speed times frame time, then **SetWorldTM**.


> **Tip**
> Code when it is reused or heavy. A graph when it is for one entity, or still being tried out.


> **Common Mistake**
> svfire leaves **InitializeLocalPlayer** empty on purpose. Its camera would steal the view from the player in the level.


### It works if…

**It works if…**
- W moves the player, the mouse turns him, and he never rolls.

*Every setting and node is on the next pages: "3.9 The character in code instead: in detail".*
