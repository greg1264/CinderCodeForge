# 3.17 Engine change: Set on component properties
tags: engine, change, set, component, properties, logic-in-code, svfire, manual, cryengine
about: Set any component property from a graph, the way Get already reads it. Needs the source-built engine.
status: reference (svfire manual v48)
---

# 3.17 Engine change: Set on component properties
Set any component property from a graph, the way Get already reads it. Needs the source-built engine.

> **Quick start**
> 1. Make the change in the engine source and build it (chapter 3.13).
> 2. In a graph, add **Set** and pick **Components**, the component, then the property.
> 3. Wire **In**, and the new value into **Value**.
> 4. Read it back with **Get** > Components.


> **Tip**
> Where a change must undo itself at Esc, use the component's own Set nodes instead (chapter 4.12).


> **Common Mistake**
> Not built and tested yet: check it the first time. A component that reads a property only at Initialize will not see the new value; every svfire component reads its properties live.


### It works if…

**It works if…**
- Set lists Components::[component]::[property].
- The property changes in game mode when the node runs.

*Every setting and node is on the next pages: "3.17 Engine change: Set on component properties: in detail".*

## 3.17 Engine change: Set on component properties: in

## detail
Stock 5.7 already has **Get > Components**: one Get for every property of every component on the entity. It reads the live value and has no flow pins. The Set node was never given the same; it lists variables only. This change copies what Get does into Set.

| Where | What changed |
| --- | --- |
| Node menu | Set lists Components::[component]::[property], the way Get does. |
| Layout | In / Out flow pins and a Value input of the property's type. |
| Saved file | The node also saves memberId, the property it writes. Variable Sets do not, so old files are unchanged. |
| Run | Writes Value into the property on the component, then sends the entity the same "property changed" event the editor sends after an edit. |


### Before relying on it
• It has not been built and tested yet. If **ENTITY_EVENT_EDITOR_PROPERTY_CHANGED** does not
compile, that event has another name in this engine. • A component that copies a property into its own state once, at Initialize, and does not react to the property-changed event will not see the new value. Every svfire component reads its properties live. • Values set during play may remain after Esc. Use the Tier 1 Set nodes (chapter 4.12) where a change must undo itself.
Tried and dropped: marking our own Get function nodes Pure to remove their flow pins. The 5.7 function node always adds In and Out and ignores that flag, and changing a node's pins after graphs use it moves saved links onto the wrong pins, because links name flow pins by position. Get > Components already gives flow-less reads.

