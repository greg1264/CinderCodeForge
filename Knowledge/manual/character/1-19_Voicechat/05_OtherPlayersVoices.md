# 1.19 Voice chat: Other players' voices
tags: voice, chat, character, svfire, manual, cryengine
about: All voices play through the Simple Audio group Voice, so Audio::Set Group Volume with Voice turns every voice up or down.
status: reference (svfire manual v48)
---
### Other players' voices

| Node and pins | What it does |
| --- | --- |
| **Set Speaker Entity** ['m', 'In: Speaker Id, Entity. Out: Done'] | That player's voice plays in 3D at the entity, e.g. their character. No entity: flat 2D. |
| **Set Speaker Volume** ['m', 'In: Speaker Id, Volume'] | One player's volume; 1 = normal. |
| **Set Speaker Muted** ['m', 'In: Speaker Id, Muted'] | Mutes or unmutes one player. |


| Node and pins | What it does |
| --- | --- |
| **Is Speaker Talking** ['m', 'In: Speaker Id. Out: Talking'] | True while that player's voice is arriving. For a talking icon. |

All voices play through the Simple Audio group **Voice**, so Audio::Set Group Volume with Voice turns every voice up or down. The mic and all speakers are cleared when game mode ends or the level unloads.
