# 1.8 Abilities and stamina: Stamina
tags: abilities, and, stamina, character, svfire, manual, cryengine
about: Stamina is a plain variable the graph raises and lowers, pushed into HUD slot 2 on the way out (chapter 2.4).
status: reference (svfire manual v48)
---
### Stamina
Stamina is a plain variable the graph raises and lowers, pushed into HUD slot 2 on the way out (chapter 2.4). Running drains it and standing still refills it, and the two directions are kept apart by a pair of **Signal Gate** components rather than by branching the same wire twice.
A **Signal Gate** takes an explicit true or false on its **Signal Gate Input** and relays it to a separate **Signal Gate** **Out** receiver. Giving each gate its own name on the entity, **stamgate** here, is what keeps the two halves of a graph like this readable.
Health works the other way round: it is changed from elsewhere, and arrives through a signal by name rather than a variable read. Section 4 covers that.
