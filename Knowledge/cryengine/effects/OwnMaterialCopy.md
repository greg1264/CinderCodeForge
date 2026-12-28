# Change the material of one entity only
tags: material, clone, clonematerial, setslotmaterial, imaterial, texture, colour, shared, all change, sub material
about: Materials are shared. Copy it first, or every object with that material changes.
status: from the user's own working code (Components/ScreenKiosk.cpp)
---
```cpp
IMaterialManager* pManager = gEnv->p3DEngine->GetMaterialManager();
IMaterial* pBase = m_pEntity->GetSlotMaterial(slot);
if (pBase == nullptr) pBase = m_pEntity->GetMaterial();

m_pSlotMaterialBefore = m_pEntity->GetSlotMaterial(slot);      // to put back
m_pMyMaterial = pManager->CloneMaterial(pBase);                // _smart_ptr<IMaterial> members
m_pEntity->SetSlotMaterial(slot, m_pMyMaterial);
```

- Put the old one back when play ends: `SetSlotMaterial(slot, m_pSlotMaterialBefore)`.
- When the mesh is loaded again the slot has a new material: compare on every use and copy again.
- Sub-materials: GetSubMtlCount(), GetSubMtl(index). Check the index.
- Load one from a file: pManager->LoadMaterial(szPath, false). It is nullptr when it doesn't exist.
