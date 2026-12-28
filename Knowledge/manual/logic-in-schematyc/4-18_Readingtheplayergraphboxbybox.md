# 4.18 Reading the player graph, box by box
tags: reading, the, player, graph, box, logic-in-schematyc, svfire, manual, cryengine
about: A map of svfire's player graph: each comment box does one job, in the order a key press travels. Section 1 has the detail of each piece.
status: reference (svfire manual v48)
---

# 4.18 Reading the player graph, box by box
A map of svfire's player graph: each comment box does one job, in the order a key press travels. Section 1 has the detail of each piece.

> **Quick start**
> 1. Open the player's Schematyc class (mplayer). Each comment box is one job.
> 2. ConstructionGraph: a chain of Register nodes, one per key (chapter 1.2).
> 3. On Action Pressed and On Action Released: Switch [String] on Action Name sets one variable per key and tells the Move Direction Queue (1.3, 1.4).
> 4. Direction Changed sets moveDIR. The weapon's name picks the Animation Set, and moveDIR picks the clip (1.6).
> 5. Attacks and jumps go out as the player action signal. Gates and delays time them (4.5).


> **Tip**
> Name each comment box after its job, the way svfire does: action for movment, fires oneshot animations. You can read the graph a month later, and so can anyone you share it with.


> **Common Mistake**
> Changing one switch and not its mirror. A case added to On Action Pressed needs its twin in On Action Released, or its variable stays true and the player keeps walking.


### It works if…

**It works if…**
- You can say what each box does in one line.
- Every Pressed case has a Released case.
- The Log in action for movment prints each action once per press.

*Every setting and node is on the next pages: "4.18 Reading the player graph, box by box: in detail".*

## 4.18 Reading the player graph, box by box: in detail
The player's graph looks big, but it is a row of small boxes. This chapter follows one key press through them. Each box's nodes are explained in the chapter named in the table; here is how they connect.

| Box | Job | Chapter |
| --- | --- | --- |
| ConstructionGraph | Registers every key once, when the entity is made. | 1.2 |
| action for movment | A key went down: log it, store it, sort it. | 1.3, 1.4 |
| splits which string is sent | One variable per movement key; weapon keys become weaponaction. | 1.3 |
| On Action Released | The mirror: the same switch, set false. | 1.3 |
| move direction from que | Direction Changed sets moveDIR, every frame while the gate is open. | 1.4 |
| chooses which animation set | Weapon picks the set, moveDIR picks the clip. | 1.6 |
| fires oneshot animations | Attacks play once, never on top of each other. | 1.6 |
| delays and gates | Jump and sword wait for their animation. | 4.5 |


### 1. Registering the keys
The construction graph runs once when the entity is made. Only nodes in the chain run, so a Register node standing on its own never registers its key. The pad nodes from chapter 1.18 go into the same chain.

### 2. A key goes down
**Default** fires for every name the switch does not list. Here that is every movement key, so a new movement key needs no new case: it goes straight to the Move Direction Queue. attack1, use and jump go out with **Send Signal By Name**, carrying the action in Text, and come back as the player action signal (box 6).

### 3. One variable per key
One variable per key is what lets W and A work together: both are true, and the movement adds the two directions (chapter 1.3).

### 4. The key comes up

### 5. From direction to animation
This is the whole animation choice: the weapon decides the set and the direction decides the clip. A new weapon is one more case and one more Animation Set (chapter 1.6).

### 6. Attacks play once
While a one-shot plays the Gate is closed, so a second click does not restart the swing halfway.

### 7. Delays and gates
The other half, delays for jump and sword, is figure 4.5 in chapter 4.5: attack1 with the sword starts Input Delay, and jump starts its own delay before the velocity is added.

