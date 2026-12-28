# 1.9 Sound: Good to know
tags: sound, character, svfire, manual, cryengine
about: • In Sandbox, a sounds file saved while the game runs is picked up within a second.
status: reference (svfire manual v48)
---
### Good to know
• In Sandbox, a sounds file saved while the game runs is picked up within a second. There is no need to
leave game mode to hear a change. • Entering or leaving game mode, and unloading a level, stop every sound. • Up to 128 sounds play at once. Past that, the oldest sound that is not looping is cut. Max Copies in the sounds file sets a lower limit for one sound, such as 4 for a fast gun. • WAV, OGG, MP3 and FLAC all play. Paths are asset paths, so sounds inside .pak files work too. • A name that is not in any sounds file gives one warning, [Audio] no sound named ..., and is then quiet, so a graph calling it every frame does not flood the console. • Sounds that are not streamed are loaded when gameplay starts, so the first shot does not hitch. Tick Stream for long music.
