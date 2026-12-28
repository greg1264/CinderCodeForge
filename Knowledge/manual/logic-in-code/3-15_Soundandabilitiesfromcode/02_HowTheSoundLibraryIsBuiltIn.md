# 3.15 Sound and abilities from code: How the sound library is built in
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: miniaudio is a single header, public domain, and needs no DLL.
status: reference (svfire manual v48)
---
### How the sound library is built in
miniaudio is a single header, public domain, and needs no DLL. It is compiled once, in MiniAudioImpl.cpp, together with stb_vorbis for .ogg files. Both are listed under NoUberFile in CMakeLists.txt, so the library's macros never mix with game code:

```cpp
add_sources("NoUberFile"
    PROJECTS Game
    SOURCE_GROUP "Components"
        "Components/SimpleAudio.cpp"
        "Components/SimpleAudio.h"
        "Components/MiniAudioImpl.cpp"
)
```
The project treats warnings as errors, and library code is not ours to fix. Every include of miniaudio.h is wrapped so its warnings are switched off and back on again:

```cpp
#if defined(_MSC_VER)
    #pragma warning(push, 0)
#endif
#include "../ThirdParty/miniaudio/miniaudio.h"
#if defined(_MSC_VER)
    #pragma warning(pop)
#endif
```
miniaudio opens files through CryPak rather than from disk, using a small set of callbacks in SimpleAudio.cpp. That is why sound paths are asset paths, and why sounds inside .pak files work.
