# 5.9 Simple Particle: Saving, What the pane adds
tags: simple, particle, tools, svfire, manual, cryengine
about: Saving checks the result, writes it to a temporary file, reads it back, then swaps it in and keeps the previous file as .pfxgen.bak.
status: reference (svfire manual v48)
---
### Saving
Saving checks the result, writes it to a temporary file, reads it back, then swaps it in and keeps the previous file as .pfxgen.bak. Read-only files are refused.
A new effect needs a .cryasset file before Sandbox's Asset Browser shows it. Run CryMetaGen on the particles folder after saving (chapter 5.10).

### What the pane adds

| Change | What it means |
| --- | --- |
| Project effects | A drop-down of the open project's .pfx files. |
| Textures | Also looked up in the open project's Assets. Dialogs start there too (particles, textures). |
| Unsaved work | Kept when the pane is closed, and back the next time it opens. |
| Shortcuts | Ctrl+N, O, S, Z and Y belong to the pane while it has the focus. |

Simple Particle is a Sandbox plugin in the engine source (Code/Sandbox/Plugins/EditorSimpleParticle). Rebuild it with the engine solution, not the Code project (chapter 3.13).
