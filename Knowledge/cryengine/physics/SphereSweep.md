# A thick ray: push a sphere through the world
tags: sphere cast, sweep, thick ray, primitiveworldintersection, capsule, radius, melee, camera collision, overlap
about: Test a sphere along a path, for melee, cameras and "would it fit".
status: names checked against the CRYENGINE 5.7 headers (physinterface.h); written for this note, not run in a game
---
```cpp
primitives::sphere ball;
ball.center = start;
ball.r = 0.25f;

IPhysicalEntity* pSelf = m_pEntity->GetPhysics();
IPhysicalWorld::SPWIParams sweep;
sweep.itype = primitives::sphere::type;
sweep.pprim = &ball;
sweep.sweepDir = direction * distance;                 // direction AND length; zero = test one place
sweep.entTypes = ent_static | ent_terrain | ent_rigid | ent_sleeping_rigid;
geom_contact* pContact = nullptr;
sweep.ppcontact = &pContact;
sweep.pSkipEnts = &pSelf;
sweep.nSkipEnts = pSelf != nullptr ? 1 : 0;

const float hitDistance = gEnv->pPhysicalWorld->PrimitiveWorldIntersection(sweep);
if (hitDistance > 0.0f) { }                            // free path = distance until the sphere touches
```

- 0 means nothing was hit. With a sweep the result is a distance, without one (sweepDir zero) the number of contacts.
- A sphere that already touches something at the start behaves differently from a clean sweep. Start a bit back.
- Don't set `lockContacts` or `pip` until you know what they do: the defaults are right.
- Living characters are ent_living; add it for melee.
