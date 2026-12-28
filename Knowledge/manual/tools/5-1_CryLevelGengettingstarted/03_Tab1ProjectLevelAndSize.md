# 5.1 CryLevelGen: getting started: Tab 1: project, level and size
tags: crylevelgen, getting, started, tools, svfire, manual, cryengine
about: Project root: browse to the folder holding the .cryproject file.
status: reference (svfire manual v48)
---
### Tab 1: project, level and size
**Project root**: browse to the folder holding the .cryproject file. The tool also checks one level down and one level up, so landing close is good enough. If it cannot find a project it lists the folders it did see, which usually makes the mistake obvious.
**Level**: every level under Assets/Levels that has a heightmap.
**Confirm level size**: read from the level, never typed. Size and resolution are fixed when Sandbox creates the level, so reading the real value makes this a check: every setting after it is bounded by a number known to be true.
