# Bullet holes and signs on walls
tags: decal, bullet hole, blood, sticker, projection, idecalrendernode, sdecalproperties, sort priority, erts_decal
about: Project a material onto what is there, and clean up.
status: works like CRYENGINE 5.7's own default component (DecalComponent.h); not run in a game
---
```cpp
IDecalRenderNode* pDecal = static_cast<IDecalRenderNode*>(gEnv->p3DEngine->CreateRenderNode(eERType_Decal));
const Quat facing = Quat::CreateRotationV0V1(Vec3(0.0f, 0.0f, 1.0f), hit.n);   // the decal's z = the wall's normal

SDecalProperties properties;
properties.m_projectionType = SDecalProperties::ePlanar;
properties.m_pos = hit.pt;
properties.m_normal = hit.n;
properties.m_pMaterialName = "materials/decals/bullet_hole";      // without .mtl
properties.m_radius = 0.1f;
properties.m_explicitRightUpFront = Matrix33(facing);
properties.m_sortPrio = 16;
properties.m_deferred = true;
properties.m_depth = 0.2f;
pDecal->SetDecalProperties(properties);

gEnv->p3DEngine->DeleteRenderNode(pDecal);                        // when it is no longer needed
```

- Render nodes belong to you. Keep the pointers, delete the oldest one above 100, and all of them on Reset.
- The material must use a decal shader or flag, or nothing shows.
- Flickering between two decals at one place: give them different sort priorities.
- For signs placed by hand use the stock Decal component. It has all of this as properties.
