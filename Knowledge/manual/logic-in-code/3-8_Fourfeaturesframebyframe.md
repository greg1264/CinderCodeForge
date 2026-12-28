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

## 3.8 Four features, frame by frame: in detail
The chapters so far cover the shape of the code. This one follows four things in the project from the moment they are asked for to the moment they appear, because the reasoning between those two points is the part that is hard to get from a header.

### A HUD bar losing health
Three pieces of code run, and none of them do what you would expect from the node names alone. The setter stores, the update animates, the draw decides how it looks.
1. **The value arrives. SetHUDBarValue** stores it, and does one decision on the way in: it compares the new value with the old and starts a flash only when it dropped.


```cpp
const float newValue = static_cast<float>(value);
// Only a drop flashes. Healing or reloading should not read as damage.
if (newValue < pBar->value - 0.001f)
    pBar->flashRemaining = m_flashSeconds;
pBar->value = newValue;
```
The small margin is there because the value is a float and the graph may be writing the same number every frame. Without it, rounding noise would flash the bar continuously.
1. **Every frame, the bar catches up. UpdateBars** moves a separate **displayValue** toward the real one, so the fill slides rather than jumping:


```cpp
if (bar.displayValue < 0.0f)
{
    bar.displayValue = bar.value;        // first frame snaps
}
else if (m_easeSpeed > 0.0f)
{
    // Same fraction of the remaining distance per second,
    // regardless of frame time.
    const float t = 1.0f - expf(-m_easeSpeed * frameTime);
    bar.displayValue += (bar.value - bar.displayValue) * t;
}
```

```cpp
bar.flashRemaining = max(0.0f, bar.flashRemaining - frameTime);
bar.pulsePhase += frameTime * 4.5f;      // wrapped at 2 pi
```
That easing line is worth keeping. The naive version, moving a fixed step per frame, runs at a different speed on a different machine; multiplying the step by frame time is closer but still overshoots at low frame rates. Taking a fraction of the *remaining* distance, with the fraction worked out from an exponential, gives the same curve at any frame rate and can never overshoot. The **-1** starting value is a sentinel meaning "never drawn yet", which is how a bar avoids sweeping up from zero when the level loads.
1. **The draw decides the look.** Everything visual is worked out here, from state the update has already advanced:


```cpp
const float shown = bar.displayValue < 0.0f ? bar.value : bar.displayValue;
float ratio = bar.maximum > 0.0f ? shown / bar.maximum : 0.0f;
ratio = clamp(ratio, 0.0f, 1.0f);
```

```cpp
ColorF fill = bar.fillColor;
if (bar.flashRemaining > 0.0f)                  // fading white flash
{
    const float k = bar.flashRemaining / m_flashSeconds;
    fill.r += (1.0f - fill.r) * k;              // and g, b
}
if (ratio > 0.0f && ratio <= m_lowThreshold)    // gentle breathing when low
{
    fill.a *= 0.72f + 0.28f * (0.5f + 0.5f * sinf(bar.pulsePhase));
}
```
• The fill is drawn from the eased value, but the text prints the real one. A player reading a number wants it
accurate; a player watching a bar wants it smooth. • The flash blends toward white by the fraction of flash time left, so it fades out instead of switching off. • The low warning modulates alpha with a sine rather than blinking. A hard blink is noticed once and then becomes irritating. • Sprites are used when the atlas has them and plain rectangles when it does not, so a missing texture degrades to the old look rather than to nothing.
Notice where the state lives. The value belongs to the slot, the animation belongs to the component, and the graph never sees either. That separation is what lets the layout file reload underneath a running bar without interrupting it.

### A layout file changing while the game runs
Live reload sounds like "check the timestamp and reload". The interesting part is everything around that:

```cpp
m_layoutPollTimer -= frameTime;
const bool viewportChanged = ...;             // window resized
if (m_layoutPollTimer > 0.0f && !viewportChanged)
    return;
m_layoutPollTimer = 0.5f;
```

```cpp
const string previous = m_layoutDigest;
SHUDBar savedBars[6];                         // keep runtime state
for (int32 i = 0; i < 6; ++i)
    savedBars[i] = m_bars[i];
const bool savedVisible = m_isVisible;
```

```cpp
if (!ApplyLayoutFile(false))
    return;
```

```cpp
if (m_layoutDigest == previous)
    // nothing actually changed: put the saved state back
```
• **Twice a second, not every frame.** Reading a file every frame would be visible in the frame time for no
benefit; half a second is below what feels like a delay while designing. • **A resize forces a re-check immediately**, because positions are worked out from the viewport and waiting half a second there is visible. • **The comparison is a digest of the file's contents**, not its timestamp. Some editors rewrite a file without changing it, and a timestamp check would re-apply the layout each time. • **Runtime state is saved and put back when nothing changed.** Applying a layout writes straight into the bars, including visibility, so without this a poll would quietly undo Hide HUD and every colour set from a graph. This was a real bug, and the comment in the code still says so.
The general lesson is the one the whole file-watching pattern rests on: a reload has to be idempotent. Applying the same file twice must leave the game exactly as it was, or the polling itself becomes a source of bugs.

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

### An ability frame
Player Abilities shows the whole shape in one Update, in a deliberate order:

```cpp
// Signals queued last frame go out first, never from inside a node call.
FlushSignals();
```

```cpp
const float frameTime = event.fParam[0];
m_mana = min(m_maxMana, m_mana + m_manaRegen * frameTime);
```

```cpp
for (int i = 0; i < kSlotCount; ++i)
{
    m_cooldownLeft[i] = max(0.0f, m_cooldownLeft[i] - frameTime);
```

```cpp
    if (m_activeLeft[i] > 0.0f)                 // a buff running down
    {
        m_activeLeft[i] -= frameTime;
        if (m_activeLeft[i] <= 0.0f)
            queue an Ability Ended signal for slot i;
    }
}
```

```cpp
// Key presses are only noted in the input callback and acted on here.
for (int i = 0; i < kSlotCount; ++i)
    if (m_keyPressed[i]) { m_keyPressed[i] = false; /* try to use it */ }
```
• **Flush first.** Last frame's signals go out before this frame's state changes, so a graph never sees a signal
about a state that has already moved on. • **Clamp instead of branching. max(0, x - dt)** ends a countdown without a special case, and a cooldown that is already zero costs nothing. • **Duration and cooldown are separate timers.** An ability can be off cooldown while its buff is still running, which is what a player expects and what one timer cannot express. • **The key flag is cleared as it is read.** Two presses in one frame count once, and a press during a loading hitch cannot queue up and fire twice.
None of these four features are complicated. What they have in common is where the decisions sit: values stored when they arrive, time advanced in one place, appearance worked out at draw time from that state, and anything that could re-enter the engine deferred to the next update. Written that way, a feature stays correct when the frame rate changes, when the window resizes, and when a graph does something unexpected in the middle of it.

