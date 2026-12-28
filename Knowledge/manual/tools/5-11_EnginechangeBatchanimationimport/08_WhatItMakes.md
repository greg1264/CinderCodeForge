# 5.11 Engine change: Batch animation import: What it makes
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: Two folders on one skeleton must not hold clips with the same name: the second is skipped, with Duplicate animation reference in the console.
status: reference (svfire manual v48)
---
### What it makes

| File | What it is |
| --- | --- |
| <Clip name>.caf | The clip, with the name typed in the Clip name column. |
| .caf.cryasset and the .fbx | The metadata the Asset Browser needs, and a copy of the source FBX under the clip's name. |
| <skeleton>.chrparams | The folder is added to its AnimationList, below, and the .chrparams is listed in the skeleton's asset. The old file is kept as .chrparams.bak. A folder it already lists is left alone. |


```cpp
<AnimationList>
  ...
  <Animation name="#filepath" path="objects/Characters/demon/pistol"/>
  <Animation name="*" path="*/*.caf"/>
</AnimationList>
```
Two folders on one skeleton must not hold clips with the same name: the second is skipped, with Duplicate animation reference in the console. Keep each weapon's clips in its own folder only. If the new clips do not show on the character yet, reopen the level.
