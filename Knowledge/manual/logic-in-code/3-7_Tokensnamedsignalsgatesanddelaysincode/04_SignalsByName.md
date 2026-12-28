# 3.7 Tokens, named signals, gates and delays in code: Signals by name
tags: tokens, named, signals, gates, and, delays, code, logic-in-code, svfire, manual, cryengine
about: The sender is one function, and its signature is the node you see in a graph: Three pieces of its implementation are the interesting part, and all are patterns 
status: reference (svfire manual v48)
---
### Signals by name
The sender is one function, and its signature is the node you see in a graph:

```cpp
bool SendSignalByName(const Schematyc::CSharedString& name,
                      const Schematyc::CSharedString& type,
                      int32 integer, float number,
                      const Schematyc::CSharedString& text,
                      const Schematyc::CSharedString& text2,
                      const Schematyc::CSharedString& text3,
                      const Schematyc::CSharedString& text4,
                      const Schematyc::ExplicitEntityId& entity,
                      bool flag, const Vec3& vector);
```
Three pieces of its implementation are the interesting part, and all are patterns worth reusing:
• **The names are resolved first.** Name may list several, comma separated; case, spaces and underscores
are ignored. A name that is not in the list warns once and reaches only Any Signal By Name. • **Entity ids are collected before anything is delivered.** A graph reacting to the signal may spawn or remove entities, and that must not happen underneath the entity iterator. The loop gathers ids first, then re-looks-up each one and skips anything that has become garbage in the meantime. • **One chain of sends is counted.** Delivery is immediate, so a graph answering a signal by sending it again would recurse without end. Past 1000 the rest are dropped and a single warning names the last name, which is far easier to diagnose than a freeze.
The function sits in the NamedSignalsDetail namespace in NamedSignals.cpp with no declaration in a header. Chapter 3.14 shows the small header that lets a component call it.
Receiving is the asymmetric half. Signals by name are delivered into Schematyc objects with ProcessSignal, so a graph can receive one and a C++ component cannot. When both ends are code, call the other component directly, or publish a free function the way the menu publishes IsHUDSuppressed (chapter 3.11). Signals by name are for reaching graphs.
