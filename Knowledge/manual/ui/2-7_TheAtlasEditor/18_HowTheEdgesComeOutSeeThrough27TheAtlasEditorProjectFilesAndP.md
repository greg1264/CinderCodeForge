# 2.7 The Atlas Editor: How the edges come out see-through, 2.7 The Atlas Editor: project files and Pack tools
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: Each sprite is rendered twice, on black and on white.
status: reference (svfire manual v48)
---
### How the edges come out see-through
Each sprite is rendered twice, on black and on white. Where both agree, the pixel is solid; the difference gives its alpha. If many pixels disagree (HDR auto exposure, an animated model), the status line warns: try HDR off.

> **Common Mistake**
> Expecting a pose. Characters render in their default pose; there is no animation pose yet.


> **Known Issue**
> With HDR lighting off, an assert about SHDF_ALLOWHDR can pop up. **Ignore** is safe: nothing breaks. A fix is on the list.


## 2.7 The Atlas Editor: project files and Pack tools
Click an atlas in **Project files** to open it. The sprite list on the right shows name, position, size and (9-slice) when the sprite has margins.
