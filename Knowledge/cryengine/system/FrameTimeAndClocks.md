# Frame time, game time, real time
tags: frame time, gettimer, itimer, getcurrtime, getasynccurtime, delta time, pause, slow motion, time scale, clock
about: Which clock stands still in a pause and which one doesn't.
status: names checked against the CRYENGINE 5.7 headers (ITimer.h); written for this note, not run in a game
---
| Call | In a pause | Slow motion |
|---|---|---|
| `gEnv->pTimer->GetFrameTime()` | 0 | slower |
| `gEnv->pTimer->GetCurrTime()` | stands still | slower |
| `gEnv->pTimer->GetFrameTime(ITimer::ETIMER_UI)` | goes on | no change |
| `gEnv->pTimer->GetRealFrameTime()` | goes on | no change |
| `gEnv->pTimer->GetAsyncCurTime()` | goes on | no change |

```cpp
gEnv->pTimer->SetTimeScale(0.3f);                    // slow motion; 1.0f = normal again
const float menuFade = gEnv->pTimer->GetFrameTime(ITimer::ETIMER_UI);
```

- Game things use the update event's frame time. Menus and fades use the UI clock, or they freeze in the pause menu.
- Put the time scale back to 1 on Reset and in OnShutDown. It is global.
- Don't keep the time as a float over hours: a float loses its milliseconds. Count down small timers instead.
- To measure how long code takes, use GetAsyncTime() before and after.
