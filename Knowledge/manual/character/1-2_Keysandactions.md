# 1.2 Keys and actions
tags: keys, and, actions, character, svfire, manual, cryengine
about: Register a key so the graph hears it.
status: reference (svfire manual v48)
---

# 1.2 Keys and actions
Register a key so the graph hears it.

> **Quick start**
> 1. Open the **ConstructionGraph**.
> 2. Add one **Input::RegisterKeyboardAction** per key.
> 3. **Group Name**: **inputbindings**.
> 4. **Name**: the action name your graph will switch on, like **pistol**.
> 5. **Input Id**: the key. Tick the events you need.


> **Tip**
> Movement keys need **Press** and **Release**. A weapon swap only needs **Press**.


> **Common Mistake**
> A key in a different Group Name keeps working while a menu is open. Simple UI Menu only switches **inputbindings** off.


### It works if…

**It works if…**
- **On Action Pressed** arrives with your Name.
- The player stops walking while a menu is open.

*Every setting and node is on the next pages: "1.2 Keys and actions: in detail".*

## 1.2 Keys and actions: in detail
Before any key does anything it has to be registered. The construction graph runs **Input::RegisterKeyboardAction** once per key, and from then on the Input component sends **On Action** **Pressed** and **On Action Released** carrying the action's **Name**.

### The inputs on the node

| Input | What to put in it |
| --- | --- |
| Group Name | The action map the key belongs to, here **inputbindings**. Simple UI Menu switches this same group off while a menu is open (chapter 2.9), which is what stops the player walking around behind the menu. |
| Name | The action name the graph switches on: walkforward, run, pistol, sword, use, orb. |
| Input Id | Which key it is. |
| Receive Press / Release / Hold Events | Which of the three signals this action sends. Movement keys need press and release; a weapon swap only needs press. |

The names in the Script Browser on the left, **SMoveDirection**, **isrun**, **weaponaction** and the rest, are this entity's own signals, and **FMoveWalkForward**, **FMoveStrafeLeft** and the other F-names are its graph functions. Section 4 covers building them.

