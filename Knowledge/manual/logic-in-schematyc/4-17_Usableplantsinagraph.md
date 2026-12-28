# 4.17 Usable plants in a graph
tags: usable, plants, graph, logic-in-schematyc, svfire, manual, cryengine
about: svfire's pickup graph: use on a plant takes it away and adds to an inventory token.
status: reference (svfire manual v48)
---

# 4.17 Usable plants in a graph
svfire's pickup graph: use on a plant takes it away and adds to an inventory token.

> **Quick start**
> 1. The graph goes on the entity with **Interactive Models** (svfire's **interactivemodel**), not on mplayer.
> 2. **Raycast Signal**, then a **Switch [String]** on **Text 2** with a **use** case.
> 3. **Remove Interactive Object** with the signal's **Entity**, then a **Branch** on **Removed**.
> 4. True: a **Switch [String]** on **Type**, one case per pickup, such as **healing**.
> 5. In the case: **Add Int**, with the token name and amount typed into the node.


> **Tip**
> The **Log** between the Branch and the Type Switch prints the Type of every plant taken. Copy new case names from it (chapter 1.15).


> **Common Mistake**
> Looking for this graph on mplayer. playerinteractions there only has the car and door cases. Plants are picked up in the interactivemodel entity's own graph.


### It works if…

**It works if…**
- Use on the plant makes it disappear.
- The console shows one Log line per plant, with its Type.
- The inventory token goes up by the amount on every pickup.

*Every setting and node is on the next pages: "4.17 Usable plants in a graph: in detail".*

## 4.17 Usable plants in a graph: in detail
One comment box on the interactivemodel entity, raycast text2 action, type add inventory token. It hears the same raycast signal as playerinteractions (chapter 4.14), so one use press reaches both graphs, and each keeps only what is its own.

| Nodes | What they do |
| --- | --- |
| Raycast Signal | Every cast with Text 2 filled in. Type is the plant's Types from Interactive Models, or its model name when no slot lists it (chapter 1.15). |
| Switch [String] on Text 2 | use goes on. Every other key stops here. |
| Remove Interactive Object | Takes the signal's Entity: hides the plant or brush, removes its physics and deletes the stand-in. Removed is false for anything else, such as a door. |
| Branch on Removed | True goes on, so a car or a door never reaches the Type Switch. |
| Log | Text is Type: one line per plant taken. It sits in the chain, so the Type Switch runs from its Out. |
| Switch [String] on Type | healing goes on to Add Int. mv_garden_sorrel is the name an unlisted Pickable sorrel arrives with. That case is left empty here. |
| Add Int | Adds Amount to the token in Token Name. Both are typed into the node, so they do not show in the figure. |


### Remove first, then Type
Chapter 1.15 puts the pickup first and Remove after it. This graph turns that round: Removed true is the proof that a plant really was hit, so nothing is added for a door or a car in the same ray.
The cost: use takes any interactive plant or brush, even one with no case. An unlisted sorrel, for example, arrives as mv_garden_sorrel, disappears, and gives nothing.
A new pickup, such as a mana plant: put its model in a free Interactive Models slot with Types mana, add a mana case to the Type Switch, and wire it to its own Add Int. Nothing else changes.

### When the graph does nothing

| Symptom | Cause and fix |
| --- | --- |
| Nothing at all on use | Text 2 is not wired into the first Switch, or the case is not spelled use. |
| The plant stays, no Log line | Removed was false: the ray hit something that is not a stand-in. Debug Draw on the Screen Raycast says (not listed): tick Pickable or list the model (chapter 1.15). |
| The plant goes, nothing is added | No case matches the Type. Copy it from the Log line into the Switch. |
| The token stays the same | Add Int's Token Name is spelled differently from the token, or Amount is 0. |


