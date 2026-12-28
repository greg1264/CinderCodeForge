# 3.18 Hearing signals by name in code: Rules it keeps
tags: hearing, signals, name, code, logic-in-code, svfire, manual, cryengine
about: • A broadcast reaches every listener, so check it is meant for you first: the target, or the Entity pin, as the Door does.
status: reference (svfire manual v48)
---
### Rules it keeps
• A broadcast reaches every listener, so check it is meant for you first: the target, or the Entity pin, as the
Door does. A hundred doors then cost a hundred quick checks per press. • Nothing goes into the component's own graph from inside the callback. Door Raycast, Door Opening and the rest are queued and sent in the next Update (chapter 3.12).
• Listeners added or removed during a send are safe: the list is copied first, and one removed along the way
is skipped. • Named Signal Receiver channels (Send Named Signal) are a different path and do not reach listeners.
