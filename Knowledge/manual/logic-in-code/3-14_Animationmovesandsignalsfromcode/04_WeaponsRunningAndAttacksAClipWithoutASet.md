# 3.14 Animation, moves and signals from code: Weapons, running and attacks, A clip without a set
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: The node outputs are the return values.
status: reference (svfire manual v48)
---
### Weapons, running and attacks

```cpp
if (!m_pAnim->UseAnimationSet("sword"))       // weapon changed
    CryLog("no Animation Set answers to sword");
```

```cpp
m_pAnim->SetRunning(m_runHeld);               // run clips and run speeds
```

```cpp
if (!m_pAnim->IsActionPlaying())              // ignore clicks mid-swing
    m_pAnim->PlayFromSet("attack1");          // One Shot Name: plays once
```
The node outputs are the return values. Found on Use Animation Set and Play From Set is the bool they return, and Is Action Playing is its own call.

### A clip without a set
Play Base Animation and Queue Action Animation take the same file path the animation picker gives:

```cpp
Schematyc::AnyLowLevelAnimationName clip;
clip.value = "objects/Characters/geeos/pistol/pistol_idle.caf";
```

```cpp
//                    file  looped  blend  speed   (0 = the defaults)
m_pAnim->PlayBaseAnimation(clip, true,   0.0f,  1.0f);
m_pAnim->QueueActionAnimation(clip,      0.0f,  1.0f);
m_pAnim->ClearActionQueue();
```
