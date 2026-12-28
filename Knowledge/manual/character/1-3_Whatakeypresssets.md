# 1.3 What a key press sets
tags: what, key, press, sets, character, svfire, manual, cryengine
about: Turn key presses into variables the rest of the entity can read.
status: reference (svfire manual v48)
---

# 1.3 What a key press sets
Turn key presses into variables the rest of the entity can read.

> **Quick start**
> 1. In **On Action Pressed**, wire **Action Name** into a **Switch [String]**.
> 2. Add a case per action: **walkforward**, **strafeleft** and so on.
> 3. Each case sets its own Bool to true, like **iswalkforward**.
> 4. Build the same switch in **On Action Released**, setting false.
> 5. Weapon keys send **weaponaction**, the run key sends **isrun**.


> **Tip**
> One variable per key is what lets two keys work at once. Forward and strafe left together move the player diagonally.


> **Common Mistake**
> A case missing from the **Released** switch leaves its variable stuck at true, and the player keeps moving. The two switches should mirror each other.


### It works if…

**It works if…**
- Holding W and A moves diagonally.
- Letting go of every key stops the player.

*Every setting and node is on the next pages: "1.3 What a key press sets: in detail".*

## 1.3 What a key press sets: in detail
The press graph does not move anything. It only writes the state of each key into a Boolean variable, so the rest of the entity can ask "is the player holding forward?" at any time. **Action Name** goes into a **Switch** **[String]**, and each output sets its own variable.

| Action | What it writes |
| --- | --- |
| walkforward / walkbackward | iswalkforward / iswalkbackward |
| strafeleft / straferight | isstrafeleft / isstraferight |
| rotateleft / rotateright | rotleft / rotright |
| run | The **isrun** signal, carrying the walk/run speed |
| pistol / sword / orb | The **weaponaction** signal, carrying which weapon (chapter 1.7) |
| use | The **action key** signal, for whatever is in front of the player |

Splitting it this way is what lets two keys work at once. Holding forward and strafe left leaves both variables true, and the movement function adds the two directions together rather than one winning.

