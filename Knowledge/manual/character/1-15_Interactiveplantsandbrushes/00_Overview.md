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
