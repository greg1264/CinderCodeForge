# Properties that can't be set wrong
tags: range, slider, limit, min max, schematyc range, positive float, clamp, property limit, validate
about: Give a number a slider with limits, and clamp it in code anyway.
status: names checked against the CRYENGINE 5.7 headers (MathTypes.h); written for this note, not run in a game
---
```cpp
#include <CrySchematyc/MathTypes.h>

Schematyc::Range<0, 100> m_volume = 80.0f;          // 0 to 100, shown with a slider
Schematyc::PositiveFloat m_radius = 5.0f;            // 0 and up

desc.AddMember(&CSoundComponent::m_volume, 'volu', "Volume", "Volume", "In percent", 80.0f);
const float volume = m_volume * 0.01f;               // it converts to float by itself
```

- The limits are whole numbers in the angle brackets. For 0 to 1 use a percentage or a plain float with a clamp.
- The property grid is one way in. A graph, a script and an old level are others, so clamp where the value is **used**: `std::max(0.01f, m_interval)`.
- A division by a property always needs that clamp. Somebody types 0.
- Say the unit in the description: metres, seconds, degrees.
