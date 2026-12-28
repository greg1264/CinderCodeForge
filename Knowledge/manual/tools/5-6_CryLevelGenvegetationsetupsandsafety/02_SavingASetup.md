# 5.6 CryLevelGen: vegetation, setups and safety: Saving a setup
tags: crylevelgen, vegetation, setups, and, safety, tools, svfire, manual, cryengine
about: Save config... writes everything to a readable .clgen.json file: terrain, layer rules, roads, models, fence runs with their points and openings, and vegetation.
status: reference (svfire manual v48)
---
### Saving a setup
**Save config...** writes everything to a readable **.clgen.json** file: terrain, layer rules, roads, models, fence runs with their points and openings, and vegetation. **Load config...** brings it back. Layer rules are matched to the current level by layer id; rules for missing layers are dropped with a note in the log. Roads and fences are stored in world coordinates, so on a different level they land at the same coordinates.
