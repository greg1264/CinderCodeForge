# 5.21 Engine change: GPU grass: Limits (v1)
tags: engine, change, gpu, grass, tools, svfire, manual, cryengine
about: - DX11 only. - No grass shadows, no bending when walked through (wind works), no terrain colour blending.
status: reference (svfire manual v48)
---
### Limits (v1)
- DX11 only.
- No grass shadows, no bending when walked through (wind works), no terrain colour blending.
- GPU grass has no physics and isn't Pickable. Trees are unchanged.
- At most 32 grass types; LODs past LOD3 use LOD3.
- A layer sector built or dropped re-uploads that grass type: flying fast may hitch.
