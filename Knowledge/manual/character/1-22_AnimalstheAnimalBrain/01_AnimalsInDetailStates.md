# 1.22 Animals: the Animal Brain: Animals: in detail, States
tags: animals, the, animal, brain, character, svfire, manual, cryengine
about: Animal Brain is its own component, apart from Basic AI Brain.
status: reference (svfire manual v48)
---
## 1.22 Animals: in detail
Animal Brain is its own component, apart from Basic AI Brain. It looks around a few times a second (Think Interval), picks a **state**, and drives the Navigator and Action Controller the same way the AI brain does. Animations play through the Animation Queue.

### States

| State | What it is doing |
| --- | --- |
| Idle, Graze, Rest | Calm pauses between walks. Graze Chance and Rest Chance pick which. |
| Wander | Walking to a random spot within Wander Radius of home, or of its herd. |
| Alert | A threat is in sight but not close: it stands and watches it. |
| Flee | Running from a threat, zigzagging, until Safe Distance. |
| Chase, Attack | Charging a threat (Defend) or prey (Predator), and biting. |
| Eat | A predator eating its kill (Eat Time), then Rest. |
| Dead | Plays Death once and stays down. Revive Animal brings it back. |
