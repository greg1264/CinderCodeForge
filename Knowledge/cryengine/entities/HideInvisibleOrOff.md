# Hide, invisible, or physics off
tags: hide, invisible, visible, disable, show, enablephysics, turn off, hidden
about: Three ways to switch an entity off and what each one leaves running.
status: names checked against the CRYENGINE 5.7 headers (IEntity.h); written for this note, not run in a game
---
| Call | Picture | Collision | Updates |
|---|---|---|---|
| `Hide(true)` | gone | gone | may stop, don't count on them |
| `Invisible(true)` | gone | stays | go on |
| `EnablePhysics(false)` | stays | gone | go on |

```cpp
m_pEntity->Hide(true);
if (m_pEntity->IsHidden()) m_pEntity->Hide(false);
```

What goes wrong:
- A pickup that hides itself and comes back after 10 seconds: hiding switches off part of the update logic. Use Invisible(true) + EnablePhysics(false), where the entity keeps being updated, or let another entity do the waiting.
- Hiding a pickup during play and leaving game mode: show it again on Reset, or it is gone in the editor too.
- To hide one mesh only, clear ENTITY_SLOT_RENDER on its slot: cryengine/entities/SlotsExplained.
