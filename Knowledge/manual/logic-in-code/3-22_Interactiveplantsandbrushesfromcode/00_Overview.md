# 3.22 Interactive plants and brushes from code
tags: interactive, plants, and, brushes, from, code, logic-in-code, svfire, manual, cryengine
about: The same pickups in C++: what the ray hit, what a model is called, and taking it away.
status: reference (svfire manual v48)
---
# 3.22 Interactive plants and brushes from code
The same pickups in C++: what the ray hit, what a model is called, and taking it away.

> **Quick start**
> 1. Include **GameTokenSchematyc/GameTokenSchematyc.h**, **Components/EntityType.h** and **Components/GlobalNodes.h**.
> 2. Cast with **CScreenRaycastComponent::RaycastFromScreen**. An interactive plant or brush comes back as its stand-in's Entity Id.
> 3. Read the hit's Type with **GetLastHitType()**, and a plant's details with **GetLastHitVegetation()**.
> 4. Take it away with **Nodes::InteractiveObjects::RemoveInteractiveObject(id)**.
> 5. To hear the use key with no graph, derive from **INamedSignalListener** as Door does (chapter 3.18).


> **Tip**
> **InteractiveModels::TypesForModel("chest_small", types)** tells you what a model is called without casting a ray: handy for prompts and inventory icons.


> **Common Mistake**
> Keeping an IRenderNode pointer to a plant. The engine deletes and rebuilds painted-layer vegetation as the player moves, so the pointer goes stale. Keep the stand-in's Entity Id, or the model path and position.


### It works if…

**It works if…**
- Your C++ gets the same Type the graph's Switch sees.
- RemoveInteractiveObject returns true and the plant disappears.

*Every setting and node is on the next pages: "3.22 Interactive plants and brushes from code: in detail".*
