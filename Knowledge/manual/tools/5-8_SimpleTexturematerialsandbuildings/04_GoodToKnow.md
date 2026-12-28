# 5.8 Simple Texture: materials and buildings: Good to know
tags: simple, texture, materials, and, buildings, tools, svfire, manual, cryengine
about: • Noise textures come out exactly as the exe made them.
status: reference (svfire manual v48)
---
### Good to know
• Noise textures come out exactly as the exe made them. Photo textures can differ very slightly, because the
pane resizes photos with its own bicubic filter. • The .tif files are written with LZW compression, as RGB, or RGBA when there is an alpha. Colour is never premultiplied by the alpha. • The first time, check that Sandbox turns the new .tif files into .dds: look at the texture in the Asset Browser, and for errors in the console. • The texts say Simple Texture where the exe said CryTexGen. Everything else, including the checker's wording, is the same.
Simple Texture is a Sandbox plugin in the engine source (Code/Sandbox/Plugins/EditorSimpleTexture). Rebuild it with the engine solution, not the Code project (chapter 3.13).
