# 1.14 Character Select
tags: character, select, svfire, manual, cryengine
about: One player entity that can be different characters, picked on the New Game menu.
status: reference (svfire manual v48)
---
# 1.14 Character Select
One player entity that can be different characters, picked on the New Game menu.

> **Quick start**
> 1. Add **Character Select** to mplayer, next to its **Animated Mesh**.
> 2. One slot per character: **Name** and **Character File** (its .cdf). Character 1 is the original.
> 3. Give every character the same weapon folders and clip names: objects/Characters/demon/pistol/pistol_idle.caf. Batch import's **Clip name** (chapter 5.11) names them.
> 4. On the menu's button signal: **Characters::Apply Player Character**, with the slot's Name.
> 5. Move the Animation Sets to that character's folders: **Animation Folder From / To** on the slot (elvin, demon), or **Animations::Set Character Folder** in the graph.


> **Tip**
> Name the slots after what the menu buttons send, such as demon. The button's text then goes straight into Apply Player Character's Name.


> **Common Mistake**
> Typing the character into Set Animation Folder's **Set Name**. Set Name is the weapon's set, such as pistol; the character goes in the folder. And set folders once, where the character is chosen, never in IPlayerMovement, which runs every frame.


### It works if…

**It works if…**
- Picking Demon swaps the body, and his own clips play.
- A loaded game comes back as the same character.
- After Esc, the Animated Mesh shows its own File again.

*Every setting and node is on the next pages: "1.14 Character Select: in detail".*
