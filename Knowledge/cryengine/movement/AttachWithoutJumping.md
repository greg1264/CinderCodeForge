# Attach an entity to another without it jumping
tags: attach, attachchild, detach, detachthis, parent, keep transformation, vehicle, passenger, ride, stick
about: Parent something so it stays where it is and rides along, and let it go at the right place.
status: from the user's own working code (Components/PlaneDriver.cpp, Components/BoatDriver.cpp, Components/PlayerAbilities.cpp)
---
```cpp
m_pEntity->AttachChild(pPassenger, SChildAttachParams(IEntity::ATTACHMENT_KEEP_TRANSFORMATION));
```

Without ATTACHMENT_KEEP_TRANSFORMATION the child's **world** position becomes its **offset** from the parent: the player ended up at about twice the vehicle's position, high in the sky. The minimap, AI sight, distances and saving were all wrong.

Letting go, at the place where it really is:

```cpp
const Matrix34 worldTM = pPassenger->GetWorldTM();   // before detaching
pPassenger->DetachThis();
pPassenger->SetWorldTM(worldTM);
```

- A character that rides hidden: EnablePhysics(false) and Hide(true) before attaching, the other way round after detaching.
- Check that the entity you stick to is still there and not IsGarbage().
- The parent can be removed while your entity hangs on it: keep the id, check it, and clean up yourself.
