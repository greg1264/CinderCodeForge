# Health bar and numbers
tags: health bar, bar, fill, progress bar, hud value, number, easing, smooth bar, percent, ammo text, health
about: A bar that slides, a number that doesn't, and no division by zero.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
const float maximum = std::max(1.0f, m_maximum);
const float wanted = clamp_tpl(m_value / maximum, 0.0f, 1.0f);
m_shown += (wanted - m_shown) * (1.0f - expf(-10.0f * frameTime));      // the bar slides
const float fillWidth = barWidth * m_shown;

string text;
text.Format("%d / %d", static_cast<int>(m_value + 0.5f), static_cast<int>(maximum));   // the number is exact
```

- Whole numbers divide to 0: `75 / 100` is 0. Make one of them a float.
- Ease the bar, never the number. A counting number looks nice and lies.
- Draw a line of 1 to 2 pixels while the value is above 0, or "almost dead" looks like dead.
- When a new player or a new maximum comes in, set m_shown at once instead of letting the bar fly.
