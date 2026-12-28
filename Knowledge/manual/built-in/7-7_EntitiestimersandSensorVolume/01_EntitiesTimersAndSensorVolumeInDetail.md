# 7.7 Entities, timers and Sensor Volume: Entities, timers and Sensor Volume: in detail
tags: entities, timers, and, sensor, volume, built-in, svfire, manual, cryengine
about: Every Schematyc entity class has the hidden Entity component, and with it these nodes.
status: reference (svfire manual v48)
---
## 7.7 Entities, timers and Sensor Volume: in detail
Every Schematyc entity class has the hidden Entity component, and with it these nodes. They are listed under the Entity type in Add Node and take the entity as their first input. The C++ line is the IEntity call each one makes, read from EntitySchematycUtilFunctions.h; that file is internal to the engine, so game code calls IEntity directly.
