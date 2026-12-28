# 2.7 The Atlas Editor: Which image it packs onto, Saving packed art
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: Packing works on the game texture: the .dds in Game texture.
status: reference (svfire manual v48)
---
### Which image it packs onto
Packing works on the game texture: the .dds in **Game texture**. If the picture shown (a .png or .tif) is not the same as that .dds, the first pack asks: **The game texture** or **The image shown**. Save writes the result into the .dds either way.

### Saving packed art
- Save writes the .dds first (B8G8R8A8, one mip: real alpha, no compression blur), then the XML. If the .dds can't be written, the XML is left as it was too.
- **Save also updates .tif/.png copies** (on): a .tif or .png with the texture's name next to the .dds is rewritten too; the old file is kept as .bak.
- Unsaved packed pixels survive closing the pane: the tab brings them back next time.
- Restart Sandbox to see the new pixels in game.


> **Common Mistake**
> Packing onto an old .png while the game reads a newer .dds. Answer **The game texture** unless you know the picture shown is the newer one.
