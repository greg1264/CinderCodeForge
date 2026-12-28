# 2.7 The Atlas Editor: Where new art goes, Tidying up
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: - Into free space: never over a sprite, and never over art that no sprite names yet.
status: reference (svfire manual v48)
---
### Where new art goes
- Into free space: never over a sprite, and never over art that no sprite names yet.
- **Gap (pixels)**, default 2, keeps empty pixels around each new sprite, so stretching never picks up a neighbour's edge.
- Image full? It asks once, then grows to the next size. Sprites keep their place.
- A name already in the atlas asks: **Replace** (the name moves to the new art, so layouts using it get the new look) or **Keep both** (the new one gets _2).


### Tidying up

| Command | What it does |
| --- | --- |
| Repack all sprites... | Moves every sprite into a fresh image, packed tight, with the gap you pick and an optional power-of-two size. Names, margins and sizes stay, so layouts keep working. Art no sprite covers is dropped. Sprites that share pixels move together. |
| Grow the image... | A bigger image. Every sprite keeps its place. |
| Delete sprite and erase its art | Removes the sprite and clears its pixels, so the space is free again. If another sprite uses the same pixels, only the name goes. |
| Delete sprite (under the list) | Only the name and rectangle. The art stays in the image. |
