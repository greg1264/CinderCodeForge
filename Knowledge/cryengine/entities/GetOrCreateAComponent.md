# Use another component on the same entity
tags: getcomponent, getorcreatecomponent, dependency, other component, camera component, null, order, add component
about: Find or add a component, and why Initialize is too early to trust it.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
#include <DefaultComponents/Cameras/CameraComponent.h>

m_pCamera = m_pEntity->GetOrCreateComponent<Cry::DefaultComponents::CCameraComponent>();

if (CTeamComponent* pTeam = pOther->GetComponent<CTeamComponent>()) pTeam->SetTeam(m_team);
```

- GetOrCreateComponent makes your component safe to add before or after the other one.
- GetComponent in Initialize can be null although it is on the entity: components are created one after another. Look it up again when you need it, or at Begin.
- Don't keep a pointer to a component on **another** entity. Keep the EntityId and ask again.
- Several of the same kind: `DynArray<IEntityComponent*> all; pEntity->GetComponents(all);`
- The class needs ReflectType with a GUID, or the template doesn't compile.
