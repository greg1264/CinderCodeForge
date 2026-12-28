# Spawning and removing entities from a component
tags: spawn, spawn entity, spawnentity, sentityspawnparams, remove entity, removeentity, delete entity, create entity, attach child, attachchild, loadparticleemitter, loadgeometry, entityid, getentity, temporary entity
about: Create helper entities (effects, parts), attach them, and remove them safely.
status: built and working in svfire (Components/TimedParticle.cpp (svfire, built and working), trimmed)
---
- SEntitySpawnParams: pClass = default class, a name, position/rotation, flags ENTITY_FLAG_CLIENT_ONLY | ENTITY_FLAG_NO_SAVE for temporary things (not saved into the level).
- Keep the EntityId, not the IEntity*: look it up again with gEnv->pEntitySystem->GetEntity(id) each time (null = already gone).
- Remove with gEnv->pEntitySystem->RemoveEntity(id).
- Remove what you spawned on Reset and in OnShutDown, never in the destructor.
- Erase from your list while looping: index loop, erase and DON'T ++i.

```cpp
bool CTimedParticleComponent::PlayParticle()
{
    if (m_effect.value.empty() || gEnv == nullptr || gEnv->pParticleManager == nullptr || gEnv->pEntitySystem == nullptr)
    {
        return false;
    }

    IParticleEffect* pEffect = gEnv->pParticleManager->FindEffect(m_effect.value.c_str(), "Timed Particle");
    if (pEffect == nullptr)
    {
        if (!m_warnedMissing)
        {
            m_warnedMissing = true;
            CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
                "[Timed Particle] '%s': particle effect '%s' was not found", m_pEntity->GetName(), m_effect.value.c_str());
        }
        return false;
    }

    // Its own small entity, so a copy that doesn't follow stays where it was
    // played, and this entity's own slots are left alone.
    SEntitySpawnParams spawnParams;
    spawnParams.pClass = gEnv->pEntitySystem->GetClassRegistry()->GetDefaultClass();
    spawnParams.sName = "TimedParticleEffect";
    spawnParams.vPosition = m_pEntity->GetWorldTM().TransformPoint(m_offset);
    spawnParams.qRotation = m_pEntity->GetWorldRotation();
    spawnParams.nFlags = ENTITY_FLAG_CLIENT_ONLY | ENTITY_FLAG_NO_SAVE;

    IEntity* pEffectEntity = gEnv->pEntitySystem->SpawnEntity(spawnParams);
    if (pEffectEntity == nullptr)
    {
        return false;
    }

    const int slot = pEffectEntity->LoadParticleEmitter(-1, pEffect);
    if (slot < 0)
    {
        gEnv->pEntitySystem->RemoveEntity(pEffectEntity->GetId());
        return false;
    }

    if (m_follow)
    {
        m_pEntity->AttachChild(pEffectEntity, SChildAttachParams(IEntity::ATTACHMENT_KEEP_TRANSFORMATION));
    }

    SLiveCopy copy;
    copy.entityId = pEffectEntity->GetId();
    copy.slot = slot;
    copy.duration = max(0.0f, m_duration);
    copy.frameId = gEnv->nMainFrameID;
    m_copies.push_back(copy);
    return true;
}

void CTimedParticleComponent::UpdateCopies(float frameTime)
{
    if (gEnv == nullptr || gEnv->pEntitySystem == nullptr)
    {
        return;
    }

    for (size_t i = 0; i < m_copies.size();)
    {
        SLiveCopy& copy = m_copies[i];
        copy.age += frameTime;

        IEntity* pEffectEntity = gEnv->pEntitySystem->GetEntity(copy.entityId);
        IParticleEmitter* pEmitter = pEffectEntity != nullptr ? pEffectEntity->GetParticleEmitter(copy.slot) : nullptr;

        // The emitter gets a short grace period before it can count as finished,
        // so it is never judged dead before it has had a frame to start.
        const bool finished = pEmitter == nullptr || (copy.age > 0.25f && !pEmitter->IsAlive());
        const bool timeUp = copy.duration > 0.0f && copy.age >= copy.duration;
        if (finished || timeUp)
        {
            if (pEffectEntity != nullptr)
            {
                gEnv->pEntitySystem->RemoveEntity(copy.entityId);
            }
            m_copies.erase(m_copies.begin() + i);
        }
        else
        {
            ++i;
        }
    }
}

void CTimedParticleComponent::RemoveCopies(bool keepThisFrame)
{
    const int thisFrame = gEnv != nullptr ? gEnv->nMainFrameID : -1;
    for (size_t i = 0; i < m_copies.size();)
    {
        const SLiveCopy& copy = m_copies[i];
        if (keepThisFrame && copy.frameId == thisFrame)
        {
            ++i;
            continue;
        }
        if (gEnv != nullptr && gEnv->pEntitySystem != nullptr && gEnv->pEntitySystem->GetEntity(copy.entityId) != nullptr)
        {
            gEnv->pEntitySystem->RemoveEntity(copy.entityId);
        }
        m_copies.erase(m_copies.begin() + i);
    }
}
```
