# 1.11 In Range
tags: range, character, svfire, manual, cryengine
about: One component instead of a raycast-and-distance chain of nodes.
status: reference (svfire manual v48)
---

# 1.11 In Range
One component instead of a raycast-and-distance chain of nodes.

> **Quick start**
> 1. Add **In Range** to the entity that cares: an AI, a pickup.
> 2. Leave **Target Name** at **@player**, or type another entity's name.
> 3. Set **Range** in metres.
> 4. In its graph, start from **Entered Range** and **Left Range**, or ask **Is In Range**.
> 5. Several distances on one entity: add more and rename them, like **aggro**.


> **Tip**
> Tick **Line Of Sight** so walls block it. **Max Look Angle** about 20 picks the one of two things the player is facing.


> **Common Mistake**
> A misspelt Target Name is never in range. The console says once: **[In Range] ... no entity named ...**


### It works if…

**It works if…**
- Entered Range fires once as the player walks up.
- Left Range fires as he walks away.

*Every setting and node is on the next pages: "1.11 In Range: in detail".*

## 1.11 In Range: in detail
In Range checks a few times a second (Check Interval) and only sends a signal when the answer changes. Add several and rename them (aggro, doorrange) to watch several distances on one entity; their nodes then read **aggro::Is In Range** and so on.

### Properties

| Property | What it does |
| --- | --- |
| Target Name | Entity to watch, by name. @player means the Local Player (chapter 1.1). |
| Range | Metres. Within this the target counts as in range. Default 10. |
| Check Interval | Seconds between checks; 0 checks every frame. Default 0.2. |
| Line Of Sight | Also needs a clear ray to the target: walls and terrain block it. |
| Max Look Angle | Degrees. The target must also be looking at this entity within this angle; the player looks through his camera. 0 is off. |
| Eye Height | Line Of Sight: metres above this entity's origin the ray starts from. Default 1.5. |
| Target Height | Line Of Sight: metres above the target's origin the ray aims at. Default 1. |
| Enabled | Off: no checks and no signals. |


### Signals

| Signal | Carries |
| --- | --- |
| Entered Range | Target (the entity) and Distance in metres. |
| Left Range | Target and Distance. Distance is -1 when the target no longer exists. |


### Nodes on the component

| Node | What it does |
| --- | --- |
| Is In Range | True if the target is within Range right now (and in sight, with Line Of Sight). |
| Get Distance To Target | Metres to the target right now; -1 when there is no such entity. |
| Get Range Target | The entity Target Name finds right now. |
| Set Range / Get Range | Change or read Range. |
| Set Range Target | Watch another entity, by name. |
| Set Max Look Angle / Get Max Look Angle | Change or read Max Look Angle. |
| Set In Range Enabled | Off stops checks and signals. On starts fresh, so a target already in range fires Entered Range. |

The Set nodes go back to the Properties values when game mode ends (chapter 3.16).

### Range nodes: no component needed

| Node (Range) | What it does |
| --- | --- |
| Is Entity In Range | Entity A, Entity B, Range, Line Of Sight. True if B is within Range metres of A; with Line Of Sight, only if nothing blocks the view. |
| Get Distance Between | Metres between Entity A and Entity B; -1 when either is missing. |
| Both take entity names and accept @player. Chapter 4.14 uses Is Entity In Range to stop the use key from working on a car across the map. |  |


