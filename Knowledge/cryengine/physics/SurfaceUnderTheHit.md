# What material did it hit? Footsteps and impacts
tags: surface, material, footstep, surface type, sound, wood, metal, impact effect, surface_idx
about: From a ray hit to the surface name, for sounds and effects.
status: names checked against the CRYENGINE 5.7 headers (I3DEngine.h, IMaterial.h); written for this note, not run in a game
---
```cpp
ISurfaceTypeManager* pSurfaces = gEnv->p3DEngine->GetMaterialManager()->GetSurfaceTypeManager();
if (ISurfaceType* pSurface = pSurfaces->GetSurfaceType(hit.surface_idx))
{
	const char* szName = pSurface->GetName();         // "mat_metal", "mat_grass" ...
	if (strcmp(szName, "mat_metal") == 0) PlayClang();
}
```

- The name comes from the material's Surface Type in the Material Editor. "mat_default" means nobody set it.
- For a footstep cast a short ray down (0.3 m) at the moment of the step, and skip the character itself.
- On terrain it is the surface type of the painted layer.
- Compare names with a table (name, sound, effect), not with a row of ifs. Give unknown names a default sound.
