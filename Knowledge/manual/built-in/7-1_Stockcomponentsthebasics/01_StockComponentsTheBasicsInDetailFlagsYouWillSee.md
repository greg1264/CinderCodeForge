# 7.1 Stock components: the basics: Stock components: the basics: in detail, Flags you will see
tags: stock, components, the, basics, built-in, svfire, manual, cryengine
about: The engine's components are ordinary entity components, the same kind as svfire's (chapter 3.3).
status: reference (svfire manual v48)
---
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
