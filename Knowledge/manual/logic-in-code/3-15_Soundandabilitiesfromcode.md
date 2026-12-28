# 3.15 Sound and abilities from code
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: Play sounds and use abilities from C++.
status: reference (svfire manual v48)
---

# 3.15 Sound and abilities from code
Play sounds and use abilities from C++.

> **Quick start**
> 1. Sound: GetComponent **CSimpleAudioComponent**, then **PlayNamedSound("shot")**.
> 2. Global sound calls: add the small **SimpleAudioAPI.h** header from this chapter.
> 3. Abilities live on their own entity: find it with **FindEntityByName("orb")**.
> 4. Or declare **PlayerAbilitiesDetail::FindActive()** and call that.
> 5. Then **UseAbility**, **GetMana**, **AddMana**...


> **Tip**
> The function is PlayNamedSound, not PlaySound: windows.h turns PlaySound into PlaySoundA.


> **Common Mistake**
> GetComponent for Player Abilities on the player returns null. It is on another entity now.


### It works if…

**It works if…**
- The sound plays from your code.
- Mana changes when your code calls AddMana.

*Every setting and node is on the next pages: "3.15 Sound and abilities from code: in detail".*

## 3.15 Sound and abilities from code: in detail
Simple Audio and Player Abilities from chapters 1.8 and 1.9 are C++ classes like the rest, and the functions behind their nodes are public.

| Component | Header | Used for |
| --- | --- | --- |
| Simple Audio | Components/SimpleAudio.h | Playing named sounds from a sounds file. |
| Player Abilities | Components/PlayerAbilities.h | Mana, cooldowns, buffs and raycast spells. |
| miniaudio | ThirdParty/miniaudio/miniaudio.h | The sound library under Simple Audio. Nothing outside SimpleAudio.cpp calls it. |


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

### Hooked into the plugin
Simple Audio needs a tick every frame even when no component is updating, so the plugin drives it (chapter 3.2):

```cpp
bool CGamePlugin::Initialize(SSystemGlobalEnvironment&, const SSystemInitParams&)
{
    ...
    EnableUpdate(EUpdateStep::MainUpdate, true);    // turns on MainUpdate
    return true;
}
```

```cpp
void CGamePlugin::MainUpdate(float frameTime)
{
    SimpleAudio::Update();
}
```

```cpp
// in OnSystemEvent
case ESYSTEM_EVENT_LEVEL_UNLOAD:
    m_players.clear();
    SimpleAudio::StopEverything();
    break;
case ESYSTEM_EVENT_EDITOR_GAME_MODE_CHANGED:      // entering or leaving game mode
    SimpleAudio::StopEverything();
    break;
```

```cpp
// in ~CGamePlugin, after UISprite::UnloadAtlas()
SimpleAudio::Shutdown();
```

| Call | What it does |
| --- | --- |
| SimpleAudio::Update() | Moves the listener to the camera and 3D sounds to their entities, cleans up finished sounds, sends Sound Finished, and in Sandbox re-reads sounds files that were saved. |
| SimpleAudio::StopEverything() | No sound carries over into the next level or out of game mode. |
| SimpleAudio::Shutdown() | Closes the sound device and frees all sound data. Like UISprite::UnloadAtlas(), nothing else would release it on a DLL reload. |

CRYENGINE is Z up and Y forward; miniaudio is Y up and -Z forward. Every position handed to miniaudio goes through ToMa, which turns (x, y, z) into (x, z, -y). It is a plain rotation, so left and right come out the right way round. Doppler is switched off, because entities teleport and cameras snap.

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

### Reaching Player Abilities
Player Abilities is on its own entity (chapter 1.8), so GetComponent on the player returns nullptr. Look it up by the entity's name instead, or let the component find itself the way the Abilities nodes do:

```cpp
#include "Components/PlayerAbilities.h"
```

```cpp
// by name: the abilities entity is called orb in svfire
CPlayerAbilitiesComponent* pAbilities = nullptr;
if (IEntity* pOrb = gEnv->pEntitySystem->FindEntityByName("orb"))
    pAbilities = pOrb->GetComponent<CPlayerAbilitiesComponent>();
```
Every Player Abilities adds itself to a list when it is created and removes itself when it is destroyed. FindActive, in the PlayerAbilitiesDetail namespace, returns the first live one, which is what every Abilities node calls. It is not static either, so it can be declared and used:

```cpp
namespace PlayerAbilitiesDetail { CPlayerAbilitiesComponent* FindActive(); }
```

```cpp
if (CPlayerAbilitiesComponent* p = PlayerAbilitiesDetail::FindActive())
{
    if (p->GetMana() < p->GetMaxMana() * 0.25f)
        p->AddMana(25.0f);                     // a potion; returns New Mana
    p->UseAbility("Armor");                    // false: no mana or cooling
    const bool shielded = p->IsAbilityActive("Armor");
    const float wait   = p->GetAbilityCooldown("Fireball");
}
```
FindActive warns once in the console when no entity has the component, and returns nullptr, so check the pointer every time.

### How Player Abilities keeps out of trouble

| What it does | Why (chapter 3.12) |
| --- | --- |
| A key press is only noted in OnInputEvent. The ability is used in the next Update. | Nothing is done inside an input callback: note it there and act in Update (chapter 3.8). |
| Ability Used, Ability Ended and Not Enough Mana go into a list, and are sent at the start of the next Update. | A graph that answers Ability Used by calling Use Ability again queues for the next frame instead of changing the list while it is being sent. |
| Cast and hit effects each get a small effect entity, removed when the effect ends or after Effect Max Time. | A looping effect still stops, and a hit effect stays where it landed. |
| Effects are looked up when the component starts, not on the first cast. | Avoids the engine's Particle asset runtime access warning and the hitch that goes with it. |
| Entering or leaving game mode refills mana, clears cooldowns and removes effects. | Every test run starts the same. |


### What code cannot do yet

| Graph side | In code |
| --- | --- |
| Sound Finished, Ability Used, Ability Ended, Not Enough Mana | These signals go to the entity's graph with ProcessSignal, so a C++ component never hears them. Poll instead: IsSoundPlaying, and the return value of UseAbility. |
| Changing an ability slot | The slots have no setters. Set them up in the Properties panel; code uses them by name. |
| Abilities nodes on a level with two Player Abilities | FindActive returns the first one found. svfire has one, the player's. |


