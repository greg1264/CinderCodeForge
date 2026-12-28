# 1.23 Flying a helicopter: Signals
tags: flying, helicopter, character, svfire, manual, cryengine
about: From C++: CHeliDriverComponent in Components/HeliDriver.h (EnterHeli, ExitHeli, GetAirspeed ...
status: reference (svfire manual v48)
---
### Signals

| Signal and pins | When |
| --- | --- |
| **Heli Entered** ['m', 'Passenger'] | Someone got in. |
| **Heli Exited** ['m', 'Passenger'] | They got out. |
| **Heli Landed Changed** ['m', 'Landed'] | It touched down or lifted off. |

From C++: **CHeliDriverComponent** in Components/HeliDriver.h (EnterHeli, ExitHeli, GetAirspeed ... and Set / Get for every setting, put back when game mode ends). **IHeliListener** with HeliSignals::AddListener hears the three signals. The Vehicles global nodes (chapter 1.12) find a Heli Driver too.
