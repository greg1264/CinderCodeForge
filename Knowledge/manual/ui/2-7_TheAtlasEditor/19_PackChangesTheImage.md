# 2.7 The Atlas Editor: Pack (changes the image)
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: Pack (changes the image): Button, **Add image files…**, **Copy from atlas…**, **Repack…**, **Grow image…**, **Check (F7)**, **Delete sprite + art**
status: reference (svfire manual v48)
---
### Pack (changes the image)

| Button | What it does |
| --- | --- |
| **Add image files…** | Puts pictures into free space in the atlas as new sprites. |
| **Copy from atlas…** | Copies sprites (art and margins) from another atlas. |
| **Repack…** | Packs every sprite again. The only tool that moves sprites already placed. |
| **Grow image…** | Makes the atlas picture bigger, sprites stay where they are. |
| **Check (F7)** | The atlas check (chapter 2.17 shows one). |
| **Delete sprite + art** | Removes the name and erases its pixels. Refuses when another sprite overlaps. |


| Setting | What it does |
| --- | --- |
| **Art alpha >** | Pixels more opaque than this count as art for Find sprites and Trim. |
| **Gap (pixels)** | Space left between packed sprites. |


> **Tip**
> New art goes into free space. When the atlas is full the image grows (after asking). Save also writes the game's .dds when the Pack tools changed the pixels.


> **Common mistake**
> **Delete sprite** only removes the name: the art stays, because sprites can share pixels. Use **Delete sprite + art** to clear the space.
