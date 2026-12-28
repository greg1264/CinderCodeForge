# 3.15 Sound and abilities from code: Playing sounds from a component
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: The function is PlayNamedSound, not PlaySound: windows.h turns PlaySound into PlaySoundA, and the build fails with an error that has nothing to do with sound.
status: reference (svfire manual v48)
---
### Playing sounds from a component

```cpp
#include "Components/SimpleAudio.h"
```

```cpp
CSimpleAudioComponent* m_pAudio = nullptr;
```

```cpp
// on EEvent::GameplayStarted, as in chapter 3.14
m_pAudio = m_pEntity->GetComponent<CSimpleAudioComponent>();
```

```cpp
if (m_pAudio)
{
    m_pAudio->PlayNamedSound("shot");                  // Play Sound
    m_pAudio->PlaySoundAtPosition("impact", hitPos);   // stays at hitPos
    if (m_pAudio->IsSoundPlaying("engine"))
        m_pAudio->StopNamedSound("engine");            // fades if Fade Out is set
    m_pAudio->StopAllSounds();
}
```
The function is PlayNamedSound, not PlaySound: windows.h turns PlaySound into PlaySoundA, and the build fails with an error that has nothing to do with sound. The node is still called Play Sound. Each call returns the node's output: Played, Stopped or Playing.
