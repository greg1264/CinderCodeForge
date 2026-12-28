# 3.18 Hearing signals by name in code: Hearing signals by name in code: in detail
tags: hearing, signals, name, code, logic-in-code, svfire, manual, cryengine
about: Signals by name (chapter 4.4) are delivered with ProcessSignal, so they reach graphs only.
status: reference (svfire manual v48)
---
## 3.18 Hearing signals by name in code: in detail
Signals by name (chapter 4.4) are delivered with ProcessSignal, so they reach graphs only. A C++ component that wants to hear them registers a listener instead. Every Send Signal By Name, ... To Type and ... To Entity calls each listener once per name, after the graphs have had it.

| In NamedSignals.h | What it does |
| --- | --- |
| INamedSignalListener | Derive from it and write OnSignalByName(name, payload, target). |
| NamedSignals::AddListener / RemoveListener | Start and stop hearing. Adding twice is ignored. |
| NamedSignals::NameInList(list, name) | True when name is one of the comma-separated names in list. Case, spaces and underscores ignored, as the send nodes do. |
| NamedSignals::SendSignalByName(names, payload) | Send Signal By Name from code: graphs and listeners both hear it. |
| **payload** carries every value pin: m_type, m_integer, m_number, m_text to m_text4, m_entity, m_bool and m_vector. **target** is the To Entity target, or INVALID_ENTITYID when it went to everyone or to a Type. |  |
