# 7.1 Stock components: the basics
tags: stock, components, the, basics, built-in, svfire, manual, cryengine
about: What every engine component has in common, and how to reach one from a graph or from C++.
status: reference (svfire manual v48)
---

# 7.1 Stock components: the basics
What every engine component has in common, and how to reach one from a graph or from C++.

> **Quick start**
> 1. Add it to the entity class in the Schematyc editor's Script Browser, or with Add Component in Sandbox. They are sorted into folders: Geometry, Physics, Cameras, Lights, Effects, Audio, Input and the rest.
> 2. Set its properties in the Properties panel. They are saved with the class.
> 3. Its nodes are under its name in Add Node, and its signals under its name in the signal list.
> 4. From C++: #include <DefaultComponents/*folder*/*Name*Component.h>, then GetComponent<Cry::DefaultComponents::C*Name*Component>().
> 5. Chapters 7.2 to 7.7 list every stock component with its properties, nodes, signals and C++ calls.


> **Tip**
> Physics owners do not mix. Rigidbody, Character Controller, Vehicle Physics, the physics Area, Ragdoll, Cloth and PhysParticle each refuse some of the others on the same entity; each heading in 7.3 and 7.4 says which.


> **Common Mistake**
> Looking for Input, Area or an audio helper in Sandbox's Add Component button. Components flagged HideFromInspector are not listed there; add them in the Schematyc editor.


### It works if…

**It works if…**
- The component shows in the class's Components list, and its nodes under its name in Add Node.
- GetComponent from C++ gives a pointer, not nullptr.

*Every setting and node is on the next pages: "7.1 Stock components: the basics: in detail".*

## 7.1 Stock components: the basics: in detail
The engine's components are ordinary entity components, the same kind as svfire's (chapter 3.3). Most live in the CryDefaultEntities plugin, under Code\CryPlugins\CryDefaultEntities\Module\DefaultComponents; Sensor Volume is in the CrySensorSystem plugin, and the Entity component in the engine's CryEntitySystem.

### Flags you will see

| Flag | What it means for you |
| --- | --- |
| Singleton | Only one per entity. Rigidbody, Character Controller and the other physics owners are singletons. |
| Socket, Attach | Can be added more than once and renamed, and attached to another component's position. |
| Transform | Has its own position, rotation and scale offset under the entity. |
| HideFromInspector | Not offered by Sandbox's Add Component button. Add it in the Schematyc editor or from C++. |
| ClientOnly | Only created on clients, not on a dedicated server: cameras, lights, effects, audio. |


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

### Where each kind of thing lives

| What | Source folder | Chapter |
| --- | --- | --- |
| Stock components | Code\CryPlugins\CryDefaultEntities\Module\DefaultComponents | 7.2 to 7.6 |
| Sensor Volume | Code\CryPlugins\CrySensorSystem\Module | 7.7 |
| Entity nodes, the timer action | Code\CryEngine\CryEntitySystem\Schematyc | 7.7 |
| Graph nodes: Branch, Switch, Sequence and the rest | Code\CryEngine\CrySchematyc\Core\Impl\Script\Graph\Nodes | 7.8, 7.9 |


| What | Source folder | Chapter |
| --- | --- | --- |
| Standard functions: math, text, Bool, Log | Code\CryEngine\CrySchematyc\Core\Impl\CoreEnv | 7.10 |
| C# scripting: CryMonoBridge | Code\CryManaged\CryMonoBridge, with the C# side in Code\CryManaged\CESharp | 7.11 |


