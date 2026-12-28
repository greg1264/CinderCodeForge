# 3.26 Every setting from code: Timed Particle and Simple Audio
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Timed Particle changes count from the next Play Particle; copies already playing keep theirs.
status: reference (svfire manual v48)
---
### Timed Particle and Simple Audio
Timed Particle changes count from the next Play Particle; copies already playing keep theirs. Sounds File is used by the next play; Start Sound only when gameplay starts. **CTimedParticleComponent,** **CSimpleAudioComponent** in **Components/TimedParticle.h, SimpleAudio.h**.

```cpp
pFlash->SetEffect("particles/rifle_flash.pfx");   // your effect
pFlash->SetOffset(Vec3(0, 1.2f, 0.05f));
pFlash->PlayParticle();
```

| Setting | Set | Get |
| --- | --- | --- |
| Effect | `SetEffect(const char*)` | `GetEffect()` |
| Duration | `SetDuration(float)` | `GetDuration()` |
| Offset | `SetOffset(Vec3)` | `GetOffset()` |
| Follow Entity | `SetFollowEntity(bool)` | `GetFollowEntity()` |
| Sounds File | `SetSoundsFile(text)` | `GetSoundsFile()` |
| Start Sound | `SetStartSound(text)` | `GetStartSound()` |
