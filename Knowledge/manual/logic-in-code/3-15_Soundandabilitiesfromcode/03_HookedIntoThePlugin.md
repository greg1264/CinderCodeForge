# 3.15 Sound and abilities from code: Hooked into the plugin
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: Simple Audio needs a tick every frame even when no component is updating, so the plugin drives it (chapter 3.2): CRYENGINE is Z up and Y forward; miniaudio is Y
status: reference (svfire manual v48)
---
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
