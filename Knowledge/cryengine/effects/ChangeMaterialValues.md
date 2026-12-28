# Glow, colour and opacity while the game runs
tags: material parameter, setgetmaterialparamfloat, glow, emissive, opacity, diffuse, tint, setgetmaterialparamvec3, blink
about: Change one value of a material, on a copy that belongs to this entity.
status: names checked against the CRYENGINE 5.7 headers (IMaterial.h); written for this note, not run in a game
---
```cpp
IMaterial* pMaterial = m_pOwnCopy;                     // made with CloneMaterial, see below

float opacity = 0.4f;
pMaterial->SetGetMaterialParamFloat("opacity", opacity, false);     // false = write, true = read
Vec3 color(1.0f, 0.2f, 0.1f);
pMaterial->SetGetMaterialParamVec3("diffuse", color, false);
float glow = 5.0f;
pMaterial->SetGetMaterialParamFloat("emissive_intensity", glow, false);
```

- The value goes in as a variable, because the same function also reads. A plain number doesn't compile.
- It returns false when the name isn't known (also after a typo). Look at the result while developing.
- Without an own copy every entity with this material changes: cryengine/effects/OwnMaterialCopy.
- A material with sub materials has no values of its own: use `pMaterial->GetSubMtl(i)`.
- Opacity does nothing as long as the material was saved fully opaque. Set it to 99 in the Material Editor so the engine treats it as transparent.
