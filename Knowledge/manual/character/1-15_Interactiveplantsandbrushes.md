# 1.15 Interactive plants and brushes
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: Use a plant or a brush like a door: it reaches the raycast with an Entity Id and a Type.
status: reference (svfire manual v48)
---

# 1.15 Interactive plants and brushes
Use a plant or a brush like a door: it reaches the raycast with an Entity Id and a Type.

> **Quick start**
> 1. Plant: in the **Vegetation Editor**, select it and tick **Pickable**.
> 2. Brush: add **Interactive Models** to one entity in the level. Put the model name in **Models 1** and a name of your own in **Types 1**.
> 3. In the graph that hears the raycast: **Switch** on **Text 2** for **use**, then **Switch** on **Type**, one case per pickup.
> 4. In each case: the pickup itself, such as **Add Int** healthpotions, then **Remove Interactive Object** with the signal's **Entity**.
> 5. To see what the ray hits, tick **Debug Draw** on the Screen Raycast and watch the console.


> **Tip**
> Give pickups names of your own in Interactive Models: Models **mv_garden_sorrel**, Types **sorrel**. Graphs then switch on names you chose, and one name can cover several models.


> **Common Mistake**
> Typing the model name from memory. **mv_garden_sorrel** reads as my_garden_sorrel in the console font, and a case spelt that way never fires. Log the Type once and copy it.


### It works if…

**It works if…**
- With Debug Draw on, aiming at the plant prints **(interactive)** and a stand-in name such as veg_mv_garden_sorrel_1.
- Use fires your Type case, and the plant disappears.
- Leaving game mode puts every picked plant and brush back.

*Every setting and node is on the next pages: "1.15 Interactive plants and brushes: in detail".*

## 1.15 Interactive plants and brushes: in detail
Vegetation and brushes are not entities. The engine keeps them as render nodes: cheap enough for thousands, but with no Entity Id, no Entity Type and no graph. When the Screen Raycast hits one that counts as interactive, it gives it a **stand-in**: a small entity at the same spot, with no model and no physics, carrying an Entity Type. From then on the hit is an ordinary entity hit, and every node that takes an Entity works on it.

### What counts as interactive

| Hit | Interactive when | Type it arrives with |
| --- | --- | --- |
| A plant, not listed | **Pickable** is ticked in the Vegetation Editor. | Its model file name, such as mv_garden_sorrel. |
| A plant, listed | Pickable is ticked and its model is in Interactive Models. | The Types you set for it. |
| A brush | Its model is in Interactive Models. | The Types you set for it. |
| Anything else | Never: terrain, brushes not listed, plants without Pickable. | None. A plain World Hit, as before. |
|  | **Pickable** is in the Vegetation Editor, on each object of a category. It belongs to the whole group: every copy of mushroom_d painted in the level shares it, including the ones CryLevelGen paints from layers. |  |
|  | Small plants usually have no physics, so a ray passes straight through them. The source-built engine gives each Pickable plant without a solid proxy an invisible box that only rays hit (chapter 3.23). The player still walks through it. |  |
|  | Figure 1.27. The Vegetation Editor with mushroom_d selected and Pickable ticked. |  |


### Interactive Models
One component, on one entity in the level. svfire keeps it on an
entity class of its own, interactivemodel. It has eight slots. Each pairs **Models**, model file names without folder or .cgf, comma separated, with **Types**, the names their stand-ins get.
Neither is case sensitive. A slot whose Types is empty is skipped. For more than eight, put a second Interactive Models on another entity: all of them are checked.
A brush needs a slot to be interactive at all. A Pickable plant only needs one to get a name other than its model name. It is under Logic Utilities in Add Component.
Figure 1.28. Interactive Models on the interactivemodel entity: the aspen tree brush reaches the raycast as tree.

### What the raycast signal carries
Raycast From Screen with Text 2 filled in sends the raycast signal as before. For an interactive plant or brush its pins are:

| Pin | For an interactive plant or brush |
| --- | --- |
| Entity | Its stand-in, named veg_ or brush_, the model name and a number, such as veg_mv_garden_sorrel_1. The same plant gives the same stand-in every time. |
| Type | The stand-in's Entity Type: the Types from Interactive Models, or else the model name. |
| Text | The stand-in's name. |
| Text 2 | The key, such as use, as before. |
| Integer | The vegetation group number; -1 for a brush. Every other hit now sends -1. |
| Text 3 | The full model path, such as objects/natural/ground/mv_plants/mv_garden_sorrel.cgf. |
| Number, Bool, Vector | Distance, Hit and the hit position, as before. |
| On the cast node, **Entity Id** is the stand-in and **World Hit** is false. A plant that is not interactive still reports its model name on **Entity Name**, with World Hit true. |  |


### The pickup graph
svfire's interactivemodel entity hears the use key with the Raycast signal by name (chapter 4.4). Its first Switch takes Text 2 and lets only use through. The second takes Type, with one case per pickup. In each case: • **Add Int**, or whatever the pickup does, first. • **Interactive Objects::Remove Interactive Object** with the signal's Entity. It hides the plant or brush, takes
its physics away and deletes the stand-in. Removed is false when the Entity is not a stand-in. • **Types::Is Entity Type** works on a stand-in like on any entity. Use it before Remove, which deletes the stand-in. Remove can also come before the Type Switch, because the Type is already on the signal. Then, though, use takes away any interactive object, even one with no case.

### Seeing what the ray hits
Tick **Debug Draw** on the Screen Raycast. Every cast then writes one line to the console:

| Console line | Means |
| --- | --- |
| vegetation '…' (interactive) -> veg_…_19 (id …) | An interactive plant, and the stand-in that went out on the signal. |
| brush '…a_aspen_a_group.cgf' (not listed) | A brush whose model is in no Interactive Models slot. A World Hit. |
| vegetation '…' (not listed) -> <no stand-in> | A plant the ray hit, such as a tree trunk, that is not Pickable or listed. |
| no hit within 5.0 m | Nothing within Max Distance. |

When a Type case never fires, put a **Log** on the Switch's **Default**
output and wire the same Type into its Text. The log shows exactly what the Switch compared, so the case can be copied from it.
Figure 1.31. A Log on the Default output with Type wired in: mv_garden_sorrel, with a v.

### Limits
• Removal lasts one play session. Leaving game mode shows removed objects again, and saves do not keep
them yet. • The engine rebuilds painted-layer vegetation, such as CryLevelGen's, as the player moves. Removed plants are hidden again within half a second, and a ray that reaches one first passes through it. • A stand-in cannot move or animate the mesh. Doors, lids and levers stay real entities (chapter 1.13). • Small plants need the source-built engine (chapter 3.23). On a stock engine a plant without physics is never hit. • Every ray that asks for ray collision now stops on Pickable plants: weapon aim, shots and In Range's Line Of Sight too.

