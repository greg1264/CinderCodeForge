# 3.8 Four features, frame by frame: A click reaching a menu button
tags: four, features, frame, logic-in-code, svfire, manual, cryengine
about: A pixel arrives; a button runs.
status: reference (svfire manual v48)
---
### A click reaching a menu button
A pixel arrives; a button runs. In between, two problems get solved: which element is under the pointer, and when it is safe to act on that.
**Where the element is.** The layout stores an anchor, an offset and a size in reference pixels. One expression turns that into a screen rectangle:

```cpp
const float scale = viewportHeight / m_refHeight;
```

```cpp
rect.w = element.width  * scale;
rect.h = element.height * scale;
rect.x = element.anchorH * OverlayWidth()
       + element.offsetX * scale - element.anchorH * rect.w;
rect.y = element.anchorV * OverlayHeight()
       + element.offsetY * scale - element.anchorV * rect.h;
```
The anchor is a fraction, 0, 0.5 or 1. The first term moves to the anchor point on screen, the second applies the offset, and the third pulls the box back by its own size so the anchor is the corner the designer expects. Everything scales by *height* only, which is what keeps shapes from stretching on a wider screen, and it is the same maths the HUD uses.
**Which element is hit.** The search runs backwards:

```cpp
// Last drawn is on top, so search from the end.
for (int32 i = (int32)pPage->elements.size() - 1; i >= 0; --i)
{
    if (!IsSelectable(element)) continue;      // panels and labels skipped
    const SRect rect = ResolveRect(element);
    if (x >= rect.x && x <= rect.x + rect.w &&
        y >= rect.y && y <= rect.y + rect.h)
        return i;
}
return -1;
```
Drawing order is list order, so the last element drawn is the top one, and hit testing has to run the other way to agree with what the player sees. Getting this backwards is the classic UI bug where a button behind a panel still takes the click.
**When it is safe to act.** The input callback does almost nothing:

```cpp
case eKI_Up:    case eKI_XI_DPadUp:   m_pendingNav = ENav::Up;   break;
case eKI_Enter: case eKI_XI_A:        m_pendingActivate = true;  break;
case eKI_Escape: case eKI_Backspace:  m_pendingBack = true;      break;
```
It notes what happened and returns. The Update then acts on the note, and only then are signals flushed to the graph. The reason is the same one behind every queue in this project: acting immediately would run a graph from inside the engine's input handling, and that graph is allowed to close the menu or delete the entity whose element list the code is still walking.
This is the pattern to recognise, because it is everywhere: **note it in the callback, act in Update**. The menu does it for keys, Player Abilities does it for ability keys, the plane and car do it for their signals, and every one of them exists because something crashed before it did.
