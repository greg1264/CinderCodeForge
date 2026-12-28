# 5.11 Engine change: Batch animation import: Engine change: Batch animation import: in detail
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: Sandbox's Import Animation window takes one FBX at a time.
status: reference (svfire manual v48)
---
## 5.11 Engine change: Batch animation import: in detail
Sandbox's Import Animation window takes one FBX at a time. The Asset Browser's FBX import takes more, but from a Mixamo file it also makes a skeleton, a mesh and a material unless each is unticked, every time. Batch import runs the Asset Browser's own FBX importer on many files with only Animation ticked, names each clip the way the Animation Sets look for it, puts them in one folder, and adds that folder to one skeleton's .chrparams. No Blender or other DCC tool is needed.
