# DDS loading and writing (EditorSimpleUI)
tags: dds, load dds, decode dds, write dds, diffuse, specular, image load, qimage, editor simple ui
about: DDS in editor tools: converting files = texconv.exe; LoadDds only for pixels inside EditorSimpleUI itself.
status: reference (from ECode/Sandbox/Plugins/EditorSimpleUI, matches the app's editor plugin rules)
---
**Which one to use**
- **A tool that converts .dds files** (DDS to TIF/PNG/TGA, batch conversion, a new EditorSimple* plugin): use `texconv.exe` from `<engine>/Tools/texconv/` through the plugin's QProcess queue. Never decode DDS yourself. This is the default.
  `texconv.exe -ft tif -y -o "<folder>" "<file.dds>"`  (`-ft png` / `-ft tga` for other formats)
- **Diffuse + specular from one .dds** (colour to `_diff.dds`, alpha as grey to `_spec.dds`): also texconv, two runs per file with
  `-swizzle rgb1 -sx _diff` and `-swizzle aaa1 -sx _spec` (no `-f`, so the source's format is kept). The Editor plugins guide
  topic "Diffuse + specular from one .dds" has the queue code. No DDS decoding or writing code is needed.
- **Code inside EditorSimpleUI that needs the pixels in memory** (a preview, splitting channels): use its own `LoadDds` below. Another plugin cannot call it (see "Do not include another editor plugin's headers").

**Split mips (`name.dds.1`, `.dds.2` ...)**: most CRYENGINE textures have them. With texconv, still convert, but log a WARNING that the result will be low resolution. Do not skip the file.

EditorSimpleUI's own helpers:

**Read**
```cpp
#include "Core/ImageLoad.h"   // EditorSimpleUI

QImage img;
QString err;
QByteArray bytes = /* file contents */;
if (!SimpleUITool::LoadDds(bytes, img, err))
{
    // err is set
}

// or from a path via the general loader (PNG/JPG/TGA/TIF/DDS)
if (!SimpleUITool::LoadImageStraight(path, img, err)) { /* ... */ }

// header only
SimpleUITool::SDdsInfo info;
if (SimpleUITool::ReadDdsInfo(path, info, err))
{
    // info.width, info.height, info.format, info.compressed, info.alpha
}
```

**Formats LoadDds supports**
- Uncompressed 8-bit RGBA / BGRA / BGRX, R8, A8
- BC1 (DXT1), BC2 (DXT3), BC3 (DXT5), BC4, BC5
- Plain or DX10 header
- Top mip only
- BC6H / BC7 are reported, not decoded (use texconv for those)
- Only the top mip in the `.dds` file itself; split mips in `.dds.1` are not read (low resolution)

**Write**
- `WritePng(path, image)` — PNG with alpha
- `WriteTiff(path, image)` — RGBA 8-bit TIFF
- DDS writer (B8G8R8A8, one mip) is `WriteDds` in `MapImage.h`

**Splitting a DDS into diffuse + specular (typical packed map)**
1. Load with `LoadDds` or `LoadImageStraight` → `QImage` Format_ARGB32.
2. Diffuse = RGB, alpha forced to 255.
3. Specular = alpha channel (or luminance) written as greyscale RGB, alpha 255.
4. Write both with `WritePng` / `WriteTiff`, or `WriteDds` if a DDS is required.

Do not invent a BC decoder. Converting files: texconv. Pixels inside EditorSimpleUI: `LoadDds`.
