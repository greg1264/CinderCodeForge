# Physics: raycasts (with a skip list) and impulses
tags: physics, raycast, ray cast, raycastworldintersection, rayworldintersection, ray_hit, hit, line of sight, ground height, impulse, pe_action_impulse, push, force, ipphysicalentity, iphysicalentity, skip list, ent_all, ent_static, ent_terrain
about: Cast a ray that ignores your own entity, and push physical objects.
status: built and working in svfire (Components/Turret.cpp + MudZone.cpp (svfire, built and working), trimmed)
---
- gEnv->pPhysicalWorld->RayWorldIntersection(from, DIRECTION * LENGTH, objectTypes, flags, &hit, 1, skipList, skipCount). The 2nd argument is a vector (direction times length), NOT an end point.
- Returns the number of hits; hit.pt = point, hit.n = normal, hit.dist, hit.pCollider = what was hit.
- Pass your own entity's physics (and its parts/vehicle) in the skip list, or the ray hits yourself.
- Object types: ent_all, or ent_terrain | ent_static for "only the world" (line of sight).
- Impulse: pe_action_impulse push; push.impulse = direction * (speedChange * mass); pPhysics->Action(&push); (needs a physicalized rigid entity).

```cpp
#include <CryPhysics/physinterface.h>

Vec3 CTurretComponent::CastAimRay(const Vec3& from, const Vec3& direction, float length) const
{
    if (gEnv == nullptr || gEnv->pPhysicalWorld == nullptr)
    {
        return from + direction * length;
    }
    IPhysicalEntity* skipList[8];
    const int32 skipCount = BuildSkipList(skipList, 8, nullptr);
    // Same query the weapons use, so the shot hits what the aim found.
    ray_hit hit;
    const int32 hitCount = gEnv->pPhysicalWorld->RayWorldIntersection(
        from, direction * length, ent_all,
        rwi_stop_at_pierceable | rwi_colltype_any(geom_colltype_ray | geom_colltype0 | geom_colltype_player),
        &hit, 1, skipCount > 0 ? skipList : nullptr, skipCount);
    return hitCount > 0 ? hit.pt : from + direction * length;
}

int32 CTurretComponent::BuildSkipList(IPhysicalEntity** skipList, int32 maxEntries, IEntity* pAlso) const
{
    int32 count = 0;
    auto add = [&](IEntity* pEntity)
    {
        if (pEntity == nullptr || count >= maxEntries)
        {
            return;
        }
        if (IPhysicalEntity* pPhysics = pEntity->GetPhysics())
        {
            for (int32 i = 0; i < count; ++i)
            {
                if (skipList[i] == pPhysics)
                {
                    return;
                }
            }
            skipList[count++] = pPhysics;
        }
    };

    add(m_pEntity);
    add(TurretDetail::GetEntity(m_gunnerId));
    add(pAlso);
    // The vehicle it rides on and the other things riding on it.
    if (IEntity* pRoot = TurretDetail::GetEntity(GetMountRootId()))
    {
        add(pRoot);
        for (int32 i = 0, n = pRoot->GetChildCount(); i < n; ++i)
        {
            add(pRoot->GetChild(i));
        }
    }
    return count;
}

// impulse (MudZone.cpp)
if (IPhysicalEntity* pPhysics = m_pEntity->GetPhysics())
{
    pe_action_impulse push;
    push.impulse = -forward * (forwardSpeed * fraction * mass);
    pPhysics->Action(&push);
}
```
