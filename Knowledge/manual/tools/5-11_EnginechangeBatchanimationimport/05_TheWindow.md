# 5.11 Engine change: Batch animation import: The window
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: The window: Control, File list: FBX file, Clip name, Save clips to, Skeleton, Skin from, Skip Mixamo's empty "Take 001" clip, Clip name exactly as typed
status: reference (svfire manual v48)
---
### The window

| Control | What it does |
| --- | --- |
| File list: FBX file, Clip name | One row per file. Clip name starts as the FBX's own name; double-click it to type the name the clip should have. Add FBX files... takes many at once; Remove selected and Clear tidy the list. |
| Save clips to | The asset folder every clip goes into, for example objects/Characters/demon/pistol. It must be inside the project's Assets folder. |
| Skeleton | Optional. The .chr whose .chrparams should list the folder. Left empty, no .chrparams is touched. |
| Skin from | Optional. A character FBX whose skin files without one borrow: for a Mixamo pack, the pack's own character. |
| Skip Mixamo's empty "Take 001" clip | On at first. A Mixamo file with a skin has an empty Take 001 next to its real take. It is skipped only when the file has another take. |
| Clip name exactly as typed | On at first: the clip is called the Clip name, pistol_idle.caf. Off: Mixamo's take is added, pistol_idle_mixamo_com.caf. |
| In place | Off at first. Holds the hips where they start, below. |
| Replace clips that already exist | Off at first: a clip whose name is taken is left as it is. On: it is imported again over the old one. |
| Import, Close | Import runs the files in turn, with a Stop button, then shows a summary. The console logs it under [Batch Animation Import]. |
