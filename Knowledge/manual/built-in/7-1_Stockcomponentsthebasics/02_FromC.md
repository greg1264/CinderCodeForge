# 7.1 Stock components: the basics: From C++
tags: stock, components, the, basics, built-in, svfire, manual, cryengine
about: • Every node of a stock component is a public function on its class: the table under each component shows the declaration, with any default values.
status: reference (svfire manual v48)
---
### From C++

```cpp
#include <DefaultComponents/Physics/RigidBodyComponent.h>
#include <DefaultComponents/Audio/TriggerComponent.h>
```

```cpp
auto* pBody = m_pEntity->GetComponent<Cry::DefaultComponents::CRigidBodyComponent>();
if (pBody)
    pBody->ApplyImpulse(Vec3(0.0f, 0.0f, 500.0f));      // the ApplyImpulse node
```

```cpp
// the audio components are one namespace deeper
auto* pSound = m_pEntity->GetOrCreateComponent<Cry::Audio::DefaultComponents::CTriggerComponent>();
```
• Every node of a stock component is a public function on its class: the table under each component shows
the declaration, with any default values. Pins become parameters in the node's order, as in chapter 3.21. • Signals go to the entity's graph only, as svfire's do. In C++ poll the matching Is or Get function instead. • Several stock node and pin names are written without spaces, such as ApplyImpulse or part id. That is how the engine names them; the tables use the same names so they match Add Node.
