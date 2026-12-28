# 5.1 CryLevelGen: getting started: CryLevelGen: getting started: in detail, Before you start
tags: crylevelgen, getting, started, tools, svfire, manual, cryengine
about: CryLevelGen fills in CRYENGINE levels you have already created in Sandbox.
status: reference (svfire manual v48)
---
## 5.1 CryLevelGen: getting started: in detail
CryLevelGen fills in CRYENGINE levels you have already created in Sandbox. It generates terrain, paints surface layers, carves roads, scatters models by rule, builds fence and wall runs along paths you draw, and grows engine vegetation.
It never creates a level from scratch. You make the project and an empty level in Sandbox, point the tool at them, and it patches the files Sandbox wrote. The parts nobody wants to reverse-engineer stay exactly as the editor left them.

### Before you start
• **Close Sandbox before generating.** If the level is open, the editor holds the files and overwrites your
changes the next time it saves. • **Run Verify orientation once per project.** It takes a minute and rules out a whole class of silent errors (below). • **Every write keeps a backup.** Files are written to a temporary name and swapped in atomically, leaving a **.levelgen.bak** beside the original.
