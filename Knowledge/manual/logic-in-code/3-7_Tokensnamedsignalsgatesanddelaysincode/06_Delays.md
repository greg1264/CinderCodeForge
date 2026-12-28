# 3.7 Tokens, named signals, gates and delays in code: Delays
tags: tokens, named, signals, gates, and, delays, code, logic-in-code, svfire, manual, cryengine
about: Input Delay is a countdown with a signal at the end, and its public side is usable directly: StartDelay returns false when a delay is already running and restar
status: reference (svfire manual v48)
---
### Delays
Input Delay is a countdown with a signal at the end, and its public side is usable directly:

```cpp
bool  StartDelay(float seconds, bool restartIfRunning);
bool  CancelDelay();
bool  IsDelayRunning() const;
float GetRemainingDelay() const;
```
StartDelay returns false when a delay is already running and restartIfRunning is false, which is how a graph keeps a key press from restarting a cooldown it has already begun. Inside, it is the same three lines any component would write:

```cpp
m_remainingSeconds -= event.fParam[0];
if (m_remainingSeconds <= 0.0f)
{
    m_isRunning = false;
    EmitFinished();
}
```
So in code, write those three lines rather than adding a component. Player Abilities does exactly that for its cooldowns. The component earns its place when the countdown has to start in one graph and continue in another, which is the graph-shaped version of the same problem the gate solves.
