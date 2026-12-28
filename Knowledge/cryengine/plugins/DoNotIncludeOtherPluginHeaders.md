# Do not include another editor plugin's headers
tags: editor plugin, include, imageload, cross plugin, dll export, link error, dds converter
about: LoadDds / WritePng live inside EditorSimpleUI and are not exported. Another plugin cannot #include them.
status: reference
---
**Problem**
```cpp
#include "Core/ImageLoad.h"          // from EditorSimpleUI
if (!SimpleUITool::LoadDds(...))    // will not link
```
`LoadDds`, `WritePng`, and `WriteTiff` are compiled into the EditorSimpleUI DLL. They are not marked `DLL_EXPORT`. A second plugin that includes the header will fail to link (unresolved external).

**Fix (pick one)**

0. **Just converting files? Use texconv.exe** (the default for EditorSimple* converter plugins): run `<engine>/Tools/texconv/texconv.exe` with QProcess. No DDS code needed at all.

Only if you need the pixels in memory:

1. **Copy the sources into your plugin** (simplest way to get pixels)
   - Copy `EditorSimpleUI/Core/ImageLoad.h` and `ImageLoad.cpp` into your plugin folder.
   - Remove the `#include "UiModel.h"` line from the copied `.cpp` (it is not needed for DDS).
   - Add both files to your `CMakeLists.txt` `add_sources`.
   - Include them as `"ImageLoad.h"` (local).

2. **Stay inside EditorSimpleUI**
   - Add the converter pane to the existing EditorSimpleUI plugin instead of making a new DLL.

**Do not**
- Add a link dependency from one editor plugin to another just to call `LoadDds`.
- Invent a DDS decoder. Use texconv, or the copied `ImageLoad.cpp` (uncompressed, BC1–BC5) when you need pixels in memory.

**Also**
`WritePng` / `WriteTiff` return a `QString` (empty = success, otherwise the error). Log that return value; do not ignore it.
