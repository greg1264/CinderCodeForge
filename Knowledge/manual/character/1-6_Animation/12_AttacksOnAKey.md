# 1.6 Animation: Attacks on a key
tags: animation, character, svfire, manual, cryengine
about: Name the action after the clip.
status: reference (svfire manual v48)
---
### Attacks on a key
Name the action after the clip. With the mouse 1 action named **attack1**, send On Action Pressed's Action Name into Play From Set, and the active set plays sword_attack1.caf or pistol_attack1.caf. attack1 is in One Shot Names, so it plays once on the Action Layer while the legs keep walking. Any key named after a clip works through that same node: attack2, reload, block, jump.

| When | What happens |
| --- | --- |
| A key with no clip, such as a menu key | Found is false and the log gets one warning for that name. Nothing breaks. Feed Play From Set from a Switch case instead to keep the log quiet. |
| Mouse 1 again during a swing | The swing is queued behind the current one, up to Max Waiting (4). Put Is Action Playing in front as a gate to ignore clicks mid-swing. |
