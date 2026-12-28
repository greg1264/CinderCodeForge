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
