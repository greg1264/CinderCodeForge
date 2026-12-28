# 4.6 One signal, one Switch
tags: one, signal, switch, logic-in-schematyc, svfire, manual, cryengine
about: The pattern almost every graph here uses.
status: reference (svfire manual v48)
---

# 4.6 One signal, one Switch
The pattern almost every graph here uses.

> **Quick start**
> 1. Something arrives carrying a name: Action Name, Button Name, a weapon.
> 2. Wire the name into a **Switch [String]**.
> 3. Add one case per name.
> 4. Each case does one small job.


> **Tip**
> Add a **Default** branch with a **Log** node while building. It shows names that match no case.


> **Common Mistake**
> A case that is one letter off never fires and never says why. Keep the cases in the same order as whatever feeds them.


### It works if…

**It works if…**
- Every name reaches its case. The Default log stays quiet.

*Every setting and node is on the next pages: "4.6 One signal, one Switch: in detail".*

## 4.6 One signal, one Switch: in detail
The same shape turns up in nearly every graph in this project: something arrives carrying a name, a **Switch** **[String]** turns that name into one output per case, and each output does its own small job. It is worth naming, because using it consistently is most of what keeps these graphs readable.

| Where | What comes in | What the outputs do |
| --- | --- | --- |
| Input (chapter 1.3) | Action Name | Set the matching variable. |
| Menus (chapter 2.9) | Button Name | Run that button's job. |
| Weapons (chapter 1.7) | The weapon name | Attach that weapon. |
| Animation (chapter 1.6) | The move state | Play that animation. |

• Add a **Default** branch with a **Log** node while building. A name that reaches no case is silent otherwise, and
a typo in one string is very hard to see on a canvas. • Keep the case list in the same order as whatever feeds it. Matching the order in the input registration or the menu's page makes a missing case obvious. • When one case grows past a few nodes, send a signal from it and start a new graph, rather than letting the switch graph sprawl.

