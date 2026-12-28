# 1.15 Interactive plants and brushes: The pickup graph
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: svfire's interactivemodel entity hears the use key with the Raycast signal by name (chapter 4.4).
status: reference (svfire manual v48)
---
### The pickup graph
svfire's interactivemodel entity hears the use key with the Raycast signal by name (chapter 4.4). Its first Switch takes Text 2 and lets only use through. The second takes Type, with one case per pickup. In each case: • **Add Int**, or whatever the pickup does, first. • **Interactive Objects::Remove Interactive Object** with the signal's Entity. It hides the plant or brush, takes
its physics away and deletes the stand-in. Removed is false when the Entity is not a stand-in. • **Types::Is Entity Type** works on a stand-in like on any entity. Use it before Remove, which deletes the stand-in. Remove can also come before the Type Switch, because the Type is already on the signal. Then, though, use takes away any interactive object, even one with no case.
