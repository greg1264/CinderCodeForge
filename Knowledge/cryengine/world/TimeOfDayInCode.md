# Change the time of day
tags: time of day, sun, night, day night cycle, settime, itimeofday, preset, clock, sunset
about: Set the hour, run a day in minutes, and give the level its own time back.
status: from the user's own working code (Components/TimeOfDayComponent.cpp)
---
```cpp
#include <Cry3DEngine/ITimeOfDay.h>

ITimeOfDay* pTimeOfDay = gEnv->p3DEngine->GetTimeOfDay();
m_levelHour = pTimeOfDay->GetTime();                       // remember at Begin

m_hour += frameTime * 24.0f / (m_dayMinutes * 60.0f);      // a whole day in m_dayMinutes
while (m_hour >= 24.0f) m_hour -= 24.0f;
pTimeOfDay->SetTime(m_hour, false);                         // true = update everything at once

pTimeOfDay->SetTime(m_levelHour, true);                     // at the end of play
```

- The hour is 0 to 24, 18.5 is half past six in the evening.
- Force the update only for jumps. Every frame with true costs a lot.
- The engine can run the clock itself (animation speed in the level's Time of Day). Then both push the time: take your own **or** the engine's.
- Without giving the level its hour back, Sandbox keeps the night after your test, and it is saved with the level.
- "Is it night?" goes over midnight: `hour >= 20.0f || hour < 6.0f`, with an or.
