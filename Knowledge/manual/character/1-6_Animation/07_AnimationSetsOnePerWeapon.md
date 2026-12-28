# 1.6 Animation: Animation Sets: one per weapon
tags: animation, character, svfire, manual, cryengine
about: Play Base Animation needs a node for every clip, and with four weapons that is a node for every weapon in every direction.
status: reference (svfire manual v48)
---
### Animation Sets: one per weapon
Play Base Animation needs a node for every clip, and with four weapons that is a node for every weapon in every direction. An **Animation Set** holds one weapon's clips as properties instead, and Animation Queue's **Play From Set** plays them by name. One Play From Set node then covers every direction of every weapon.
Figure 1.11a. Two Animation Sets on mplayer, renamed Animation Set pistol and Animation Set sword, with the pistol set's
