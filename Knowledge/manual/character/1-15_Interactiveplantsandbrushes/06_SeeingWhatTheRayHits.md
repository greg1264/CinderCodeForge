# 1.15 Interactive plants and brushes: Seeing what the ray hits
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: Tick Debug Draw on the Screen Raycast.
status: reference (svfire manual v48)
---
### Seeing what the ray hits
Tick **Debug Draw** on the Screen Raycast. Every cast then writes one line to the console:

| Console line | Means |
| --- | --- |
| vegetation '…' (interactive) -> veg_…_19 (id …) | An interactive plant, and the stand-in that went out on the signal. |
| brush '…a_aspen_a_group.cgf' (not listed) | A brush whose model is in no Interactive Models slot. A World Hit. |
| vegetation '…' (not listed) -> <no stand-in> | A plant the ray hit, such as a tree trunk, that is not Pickable or listed. |
| no hit within 5.0 m | Nothing within Max Distance. |

When a Type case never fires, put a **Log** on the Switch's **Default**
output and wire the same Type into its Text. The log shows exactly what the Switch compared, so the case can be copied from it.
Figure 1.31. A Log on the Default output with Type wired in: mv_garden_sorrel, with a v.
