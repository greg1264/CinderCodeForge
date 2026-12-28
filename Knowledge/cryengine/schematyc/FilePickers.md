# Properties with a file browser
tags: file property, asset picker, browse, geomfilename, texturefilename, materialfilename, particle picker, entity class picker, resource, property, mesh, file browser
about: Use the engine's resource types so Sandbox shows a browse button.
status: names checked against the CRYENGINE 5.7 headers (ResourceTypes.h); written for this note, not run in a game
---
```cpp
#include <CrySchematyc/ResourceTypes.h>

Schematyc::GeomFileName m_mesh;
Schematyc::ParticleEffectName m_effect;
Schematyc::EntityClassName m_projectileClass;

desc.AddMember(&CGunComponent::m_mesh, 'mesh', "Mesh", "Mesh", "Model of the gun", "");
desc.AddMember(&CGunComponent::m_effect, 'effe', "Effect", "Muzzle Effect", "Played on every shot", "");
desc.AddMember(&CGunComponent::m_projectileClass, 'proj', "Projectile", "Projectile Class", "Spawned on every shot", "");

if (!m_mesh.value.empty()) m_pEntity->LoadGeometry(GetOrMakeEntitySlotId(), m_mesh.value.c_str());
```

| Type | Picks |
|---|---|
| GeomFileName | .cgf |
| CharacterFileName | .cdf, .chr |
| AnyModelFileName | any model |
| MaterialFileName | .mtl |
| TextureFileName | texture |
| ParticleEffectName | effect |
| EntityClassName | entity class |
| ActionMapName, SurfaceTypeName, AudioTriggerName | names from those lists |

- The text is in `.value`, a normal string.
- A CSharedString works too, but the designer types the path by hand and gets it wrong.
