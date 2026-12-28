# 7.7 Entities, timers and Sensor Volume: Signals every graph has
tags: entities, timers, and, sensor, volume, built-in, svfire, manual, cryengine
about: Signals every graph has: Signal and pins, **Start** ['m', 'No pins'], **Stop** ['m', 'No pins'], **Update** ['m', 'Pins: Time']
status: reference (svfire manual v48)
---
### Signals every graph has

| Signal and pins | When it is sent |
| --- | --- |
| **Start** ['m', 'No pins'] | When the object starts running: entering game mode, or when the entity is spawned during play. |
| **Stop** ['m', 'No pins'] | When the object stops running: leaving game mode, or when the entity is removed. |
| **Update** ['m', 'Pins: Time'] | Every frame, with Time the seconds since the last one. A class with no Update receiver is not updated at all, so it costs nothing per frame. |
