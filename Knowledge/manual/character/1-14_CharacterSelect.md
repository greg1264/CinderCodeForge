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

## 1.14 Character Select: in detail
Character Select swaps mplayer's body. It gives the **Animated Mesh** a
new File and reloads it, the same way editing File in the Properties panel does. The entity, its components and its graphs stay as they are, so one set of graphs serves every character.
Each character's clips live in a folder of their own. The Animation Sets (chapter 1.6) find clips by folder and name, so to the animation side a new character is just a new folder.
Figure 1.23. Character Select on mplayer. Character 1 is the original, elvin; Character 2 is demon. From / To are empty here because the graph moves the folders.

### Each character slot

| Property | What it does |
| --- | --- |
| Name | What the nodes pick it by, such as demon. Letter case does not matter. A slot is only used when it has both a Name and a Character File. There are eight. |
| Character File | The character's .cdf. Each .cdf needs the joints the weapons attach to. |
| Material | Optional override. Empty uses the material in the .cdf, not the old body's. |
| Animation Folder From / To | When this character is applied, From is replaced by To in every Animation Set's own folder and in the Animated Mesh's Default Animation: From elvin, To demon. Empty: Character Select leaves the folders to the graph, and only puts back folders it swapped for the character before. |
| Health, Mana, Stamina | Starting numbers, sent with Character Changed for a new game. Nothing else reads them. |


### The other properties

| Property | What it does |
| --- | --- |
| Start Character | Worn when a game starts with nothing saved. Empty: the Animated Mesh's own File. |
| Save Token | GameToken that gets the Name on every apply. Default player_character. Empty: nothing is written. |
| Load Saved At Start | If Save Token holds a Name when the game starts, that character is worn. |


### Sets and folders: two different choices
An Animation Set is one weapon's clips: pistol, sword, orb, bow. Use Animation Set picks the set when the weapon changes. Each set's **Animation Folder** says which character's clips it plays, so a character change moves every set's folder:

| Set | elvin | demon |
| --- | --- | --- |
| pistol | objects/Characters/elvin/pistol | objects/Characters/demon/pistol |
| sword | objects/Characters/elvin/sword | objects/Characters/demon/sword |
| orb | objects/Characters/elvin/orb | objects/Characters/demon/orb |
| bow | objects/Characters/elvin/bow | objects/Characters/demon/bow |
| Changing weapon moves between rows; changing character moves between columns. The folders stay put until the next character change, so nothing about them runs every frame. |  |  |


### Each character's own folder
Each character gets a folder under objects/Characters, with one folder per weapon inside it, named like the original's. The clips keep the original's names, **<group>_<action>.caf**, so pistol_idle.caf is the pistol idle for every character. Only the character part of the path differs, which is all From / To and Set Character Folder change.
Mixamo names its clips differently. Batch import's **Clip name** column (chapter 5.11) gives them these names as they are imported; CryMetaGen's **Rename animations** tab (chapter 5.10) renames clips already in a folder. Use an underscore: pistol idle.caf is a different file.
Each character's .chrparams has to list its own folders, and the weapon folders must have the same names: a demon folder called magic where elvin has orb is not found. A clip that is not in the character's animation list does not play, and the Animation Queue says which file it looked for.

### Picking it on the New Game menu
The stats page of the New Game menu has a button per character. Its signal reaches mplayer, and **Characters::Apply Player Character** takes the signal's Text as Name. Apply Player Character works from any graph; with Entity empty it finds the Local Player (chapter 1.1).
The name has to match a slot's Name, apart from letter case. When it does not, the console says so, naming the player as he is called now: **[Character Select] 'hh' has no character named 'enemy'**. hh is mplayer, renamed by the New Game menu.

### Moving the sets to the character
Three ways. Pick one per project.

| Way | Set up | What it does |
| --- | --- | --- |
| On the slot | Animation Folder From elvin, To demon. No nodes. | At the end of each swap, every set and the Default Animation. A character with empty From / To puts the own folders back. |
| Graph: one node per character | **Animations::Set Character Folder**, Character Folder objects/Characters/demon, Entity empty. | Every set keeps the last part of its own folder: .../elvin/pistol becomes .../demon/pistol. |
| Graph: one set at a time | **Animations::Set Animation Folder**, Set Name pistol, Folder objects/Characters/demon/pistol. | Only the set whose Set Names include pistol. One node per set. |

Run the graph nodes once, where the character is chosen: after Apply
Player Character, or on Character Changed, and again when a saved game loads. Leave **Entity** empty for the player; Apply Player Character's Found is a yes or no, not an entity.
With From / To empty, Character Select leaves these folders alone, even when a weapon in hand makes the swap finish a few frames after the graph ran.

### Nodes on Character Select

| Node | What it does |
| --- | --- |
| Apply Character | Swaps to the slot with this Name and writes the Name to Save Token. Found is false for an unknown Name. |
| Apply Character Index | The same, by slot number 1 to 8. |
| Step Character | Step 1 applies the next filled slot, -1 the one before; wraps around. Made for arrows on a select screen. Index is the slot applied. |
| Apply Saved Character | Applies the character named in Save Token, for example right after Load Persistent Tokens. |
| Get Character | The character chosen last: Index (0 when none), Name, Health, Mana, Stamina. |
| Get Character Count | Slots with both a Name and a Character File. |


### From any graph, and on each Animation Set

| Node | What it does |
| --- | --- |
| Characters::Apply Player Character | Apply Character on the entity's Character Select. Entity empty: the Local Player. |
| Game Tokens::Set String, token player_character | Chooses the character before the level loads, from a menu level with no player. Character Select wears it at start. |
| Animations::Set Character Folder | Every Animation Set on Entity (empty: the player) uses Character Folder plus the last part of its own folder. Found is false when there are no sets. |
| Animations::Set Animation Folder | The set(s) whose Set Names include Set Name use Folder. Set Name is a set (pistol), not a character. |
| Animations::Get Animation Folder | The folder the set named Set Name is using now. |
| Set / Get Animation Folder on an Animation Set | The same for one set, from that set's own node. Its title starts with the set's component name: Animation Set pistol::Set Animation Folder. Esc puts the Properties value back. |


### Signal into mplayer's graph

| Signal | Carries, or when |
| --- | --- |
| Character Changed | The new body is in. Name, Index, Health, Mana, Stamina. It also comes at every game start that wears a character, loaded games included, so use the stats only on a new game. |


### What a swap does
• A weapon in hand is hidden, let go of, and put back on the same joint of the new body about a third of a
second later. Its graph gets no Weapon Detached or Weapon Attached. • The Animation Queue carries on with the same movement on the new body. An action cut off by the swap sends Action Finished with Reached End false, so attack gates still open. • A Character File that does not load leaves the old body on, with a warning, rather than an invisible player. • Esc puts the Animated Mesh's own File back, and each Animation Set its own folder, so nothing from play is saved into the level. • With From / To empty, the swap does not touch the folders, so folders set by the graph stay. A slot with From / To always wins, at the end of the swap.

### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| has no character named 'enemy' | No slot has that Name and a Character File. Name the slot after what the menu sends. |
| No clips play, and he does not move | The folder is set in IPlayerMovement, every frame: move it to where the character is chosen. Or a Switch on the character name has Default unwired, which stops the chain for every other name. |
| none of these are in the character's animation list | The clip is missing from the character's folder, its name differs (a space for the underscore, magic for orb), or its .chrparams does not list that folder. |
| The new body looks in the old character's folders, such as .../elvin/pistol | Nothing moved the folders: From / To are empty and no Set Character Folder ran. The Default Animation error naming the old folder shows the same. |
| has no Animation Set with 'demon' in its Set Names | Set Animation Folder got the character's name. Give it the set's name (pistol), or use Set Character Folder. |
| could not load ... keeping the old body | The Character File path is wrong. |
| weapon(s) could not go back on the new body | The new .cdf lacks the joint the weapon attaches to. |
| A loaded game has the right body but the old clips | The folder nodes only run on a new game. Run them when a save loads as well. |


