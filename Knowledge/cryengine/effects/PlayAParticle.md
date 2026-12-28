# Play a particle effect and clean it up
tags: particle, effect, emitter, loadparticleemitter, findeffect, explosion, smoke, spawn effect, isalive
about: An effect on a small entity of its own, removed when it is finished.
status: from the user's own working code (Components/TimedParticle.cpp, Components/PlayerAbilities.cpp)
---
```cpp
IParticleEffect* pEffect = gEnv->pParticleManager->FindEffect(m_effect.value.c_str(), "My Component");
if (pEffect == nullptr) { /* warn once */ return false; }

SEntitySpawnParams spawnParams;
spawnParams.pClass = gEnv->pEntitySystem->GetClassRegistry()->GetDefaultClass();
spawnParams.sName = "TimedParticleEffect";
spawnParams.vPosition = m_pEntity->GetWorldTM().TransformPoint(m_offset);
spawnParams.qRotation = m_pEntity->GetWorldRotation();
spawnParams.nFlags = ENTITY_FLAG_CLIENT_ONLY | ENTITY_FLAG_NO_SAVE;
IEntity* pEffectEntity = gEnv->pEntitySystem->SpawnEntity(spawnParams);
const int slot = pEffectEntity->LoadParticleEmitter(-1, pEffect);
```

Remove it when it is done (in Update):

```cpp
IParticleEmitter* pEmitter = pEffectEntity != nullptr ? pEffectEntity->GetParticleEmitter(slot) : nullptr;
const bool finished = pEmitter == nullptr || (age > 0.25f && !pEmitter->IsAlive());   // it needs a frame to start
if (finished || (duration > 0.0f && age >= duration)) gEnv->pEntitySystem->RemoveEntity(effectId);
```

- Call FindEffect once in Initialize: loading it on the first shot gives a hitch and "Particle asset runtime access".
- An endless effect never finishes: give it a maximum time.
- To follow something: AttachChild with ATTACHMENT_KEEP_TRANSFORMATION.
- Along a surface: Quat::CreateRotationV0V1(Vec3(0, 0, 1), hit.n).
- Property type: Schematyc::ParticleEffectName.
