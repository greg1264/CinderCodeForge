# 3.8 Four features, frame by frame: A HUD bar losing health
tags: four, features, frame, logic-in-code, svfire, manual, cryengine
about: Three pieces of code run, and none of them do what you would expect from the node names alone.
status: reference (svfire manual v48)
---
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
