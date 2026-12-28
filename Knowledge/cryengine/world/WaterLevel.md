# How high is the water here?
tags: water, water level, ocean, swim, underwater, depth, getwaterlevel, water_level_unknown, dive
about: Read the water height, and tell "no water" from "water at 0".
status: names checked against the CRYENGINE 5.7 headers (I3DEngine.h); written for this note, not run in a game
---
```cpp
const Vec3 position = m_pEntity->GetWorldPos();
const float level = gEnv->p3DEngine->GetWaterLevel(&position);      // ocean and water volumes
const bool hasWater = level > WATER_LEVEL_UNKNOWN;
const float depth = hasWater ? level - position.z : 0.0f;            // above 0 = that deep under water

const float ocean = gEnv->p3DEngine->GetWaterLevel();                // the ocean only, fastest
```

- No water gives WATER_LEVEL_UNKNOWN, a huge negative number. Without the check something "stands 1000000 m above the water".
- Swimming: feet under water isn't enough. Compare with the chest, 1.3 m higher.
- Ask a few times a second for things that only need it roughly.
- For physical bodies the engine already knows: `pe_status_dynamics::submergedFraction`, see cryengine/physics/ReadSpeed.
