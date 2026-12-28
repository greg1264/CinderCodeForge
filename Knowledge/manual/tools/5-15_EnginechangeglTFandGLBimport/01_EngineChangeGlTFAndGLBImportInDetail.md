# 5.15 Engine change: glTF and GLB import: Engine change: glTF and GLB import: in detail
tags: engine, change, gltf, and, glb, import, tools, svfire, manual, cryengine
about: CRYENGINE 5.7 only reads FBX.
status: reference (svfire manual v48)
---
## 5.15 Engine change: glTF and GLB import: in detail
CRYENGINE 5.7 only reads FBX. The batch importers now turn each .glb or .gltf into a temporary FBX with the FBX SDK the editor already has, then run the normal FBX import on it: same materials, same .cgf / .skin /.caf as an FBX would give.
