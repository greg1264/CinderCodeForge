# 3.8 Four features, frame by frame
tags: four, features, frame, logic-in-code, svfire, manual, cryengine
about: How the HUD, live reload, menu clicks and abilities work inside.
status: reference (svfire manual v48)
---
# 3.8 Four features, frame by frame
How the HUD, live reload, menu clicks and abilities work inside.

> **Quick start**
> 1. Values are stored when they arrive.
> 2. Time moves forward in one place, the Update.
> 3. How it looks is worked out when it is drawn.
> 4. Anything that could call back into a graph waits for the next Update.


> **Tip**
> The rule to copy: note it in the callback, act in Update.


> **Common Mistake**
> Acting straight from an input callback lets a graph close the menu or delete the entity while the code is still using it.


### It works if…

**It works if…**
- The feature behaves the same at 30 and 144 frames a second.

*Every setting and node is on the next pages: "3.8 Four features, frame by frame: in detail".*
