# 3.15 Sound and abilities from code: The global Audio functions
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: The functions behind the Audio nodes are in the SimpleAudio namespace in SimpleAudio.cpp, which has no header for them.
status: reference (svfire manual v48)
---
### The global Audio functions
The functions behind the Audio nodes are in the SimpleAudio namespace in SimpleAudio.cpp, which has no header for them. They are not static, so a small header next to it is all a component needs, the same as for the signals by name in chapter 3.14:

```cpp
// Components/SimpleAudioAPI.h
#pragma once
#include <CrySchematyc/CoreAPI.h>
#include <CryMath/Cry_Math.h>
#include <CrySchematyc/Utils/SharedString.h>
```

```cpp
namespace SimpleAudio
{
bool  GlobalPlaySound2D(const Schematyc::CSharedString& soundName);
bool  GlobalPlaySoundAtPosition(const Schematyc::CSharedString& soundName,
                                const Vec3& position);
int32 GlobalStopSound(const Schematyc::CSharedString& soundName);
bool  GlobalSetGroupVolume(const Schematyc::CSharedString& groupName,
                           float volume);
void  GlobalSetMasterVolume(float volume);
}
```

```cpp
#include "Components/SimpleAudioAPI.h"
```

```cpp
SimpleAudio::GlobalPlaySound2D("click");               // a menu button
SimpleAudio::GlobalSetGroupVolume("Music", 0.5f);      // from options
```
