# 1.13 Doors
tags: doors, character, svfire, manual, cryengine
about: A hinged or sliding door, set up in properties and opened by the use key.
status: reference (svfire manual v48)
---

# 1.13 Doors
A hinged or sliding door, set up in properties and opened by the use key.

> **Quick start**
> 1. Make one door entity: its mesh with **Static** physics, **Entity Type** door, and **Door**.
> 2. Pick **Door Kind**: Hinged (**Open Angle**) or Sliding (**Slide Offset**).
> 3. In mplayer's playerinteractions graph, the **door** case of the Type Switch: **Is Door Locked**, **Branch**, then **Toggle Door** on False.
> 4. Wire Raycast Signal's **Entity** into both **Door** pins.
> 5. On the door, untick **Auto Toggle**, because the player's graph does the opening now.


> **Tip**
> Place the same door entity as often as you like. Each copy keeps its own Door properties in the level, so one can swing the other way, slide, or be Locked.


> **Common Mistake**
> Auto Toggle left ticked while the player's graph also toggles: every use toggles twice, so the door never moves. **Open Door** still works, which hides it.


### It works if…

**It works if…**
- Use on the door opens it; use again closes it.
- Attack on the door does not move it.
- Leaving game mode puts it back where it was placed.

*Every setting and node is on the next pages: "1.13 Doors: in detail".*

## 1.13 Doors: in detail
Door moves the whole entity it is on, and anything parented
under it, such as a handle. The mesh needs **Static** physics: it then does not fall, and its collision moves with the door. A door parented to a frame moves relative to the frame.
Entity Type with Types **door** is what sends the door to the door case of the player's Type Switch (chapter 4.14). The Timed Particle here plays smoke when the door is shot (Figure 1.22).
Figure 1.20. A door entity: Door, Entity Type with Types door, the mesh and its physics, and a Timed Particle.

### Two ways to open it
Pick one per door. Both at once toggle it twice per press, and it never moves.

| Way | Set up | Use it when |
| --- | --- | --- |
| From the player's graph, like Enter Vehicle | Auto Toggle off. playerinteractions: door case, Is Door Locked, Branch, Toggle Door with the raycast's Entity. | The player decides what use does. svfire does this. |
| By itself | Listen To Raycast and Auto Toggle on. Keys, Range Target and Use Range decide. | A door that needs no graph at all. |

Toggle Door refuses a Locked door by itself as well: Done is false and the door's graph gets **Locked Door** **Tried**. The Is Door Locked branch is there so the player's graph can answer too, for example with a message.

### Properties

| Property | What it does |
| --- | --- |
| Door Kind | Hinged swings around the hinge. Sliding moves by Slide Offset. |
| Open Angle | Hinged: degrees it swings open, about the up axis. Negative swings the other way. Default 90. |
| Hinge Offset | Hinged: metres from the entity's origin to the hinge, along the door's own axes. 0 when the mesh's pivot is already on the hinge. |
| Slide Offset | Sliding: where it moves to when open, in metres along the door's own axes. Default 1, 0, 0. |
| Open Time | Seconds to open or close fully, easing in and out; 0 is instant. Default 1. |
| Start Open | Open when the game starts. |
| Locked | Starts locked: nothing opens or closes it until Set Door Locked unlocks it. |
| Auto Close | Seconds after it is fully open that it closes by itself; 0 stays open. It does not count while Locked. |
| Listen To Raycast | Hears the player's raycast when it names this door, and sends Door Raycast. |
| Auto Toggle | The raycast opens and closes it by itself when the key matches and it is in range. Off: only Door Raycast fires. |
| Raycast Name | Name the player's raycast is sent with. Default raycast. |
| Keys | Keys on Text 2 that use the door, e.g. use. Empty: any key. |
| Range Target | Who must be within Use Range, by name. Default @player. |
| Use Range | Metres from Range Target to the nearest point of the door; 0 is any distance. Default 3. |
| New properties do not fill in on doors placed before a build that added them. Type them in once in the level's Properties panel. |  |


### Nodes on the door's own graph

| Node | What it does |
| --- | --- |
| Open Door, Close Door | Opens or closes it. Done is false when it is Locked. |
| Toggle Door | Opens it if closed, closes it if open, as the raycast does. Done is false when Locked. |
| Set Door Locked | Locks or unlocks it. A locked door only sends Locked Door Tried. |
| Is Door Open | True when it is open or opening. |
| Is Door Locked | True when it is Locked. |
| Set Door Listen To Raycast | Off: the raycast is ignored and Door Raycast stops. |
| Set Door Auto Toggle | Off: the raycast only sends Door Raycast. |
| Set Door Keys | Keys on Text 2 that use the door; empty is any key. |
| Set Door Use Range / Get Door Use Range | Change or read Use Range. |
| Set Door Range Target | Who must be within Use Range, by name; @player works. |
| Is In Door Use Range | In Range right now, and the Distance; -1 when there is no Range Target. |
| The Set nodes go back to the Properties values when game mode ends (chapter 3.16), and leaving game mode puts the door back where it was placed. |  |


### Doors nodes: from any graph

| Node (Doors) | What it does |
| --- | --- |
| Open Door, Close Door, Toggle Door | As above, on the door the Door pin names. Done is false when it is Locked or not a door. |
| Set Door Locked | Locks or unlocks it. Found is false when it is not a door. |
| Is Door Open, Is Door Locked | As above. |
| The Door pin takes the raycast's Entity straight in. A part parented under the door, a handle say, counts as the door. |  |


### Signals into the door's graph

| Signal | Carries, or when |
| --- | --- |
| Door Raycast | The player's raycast named this door, whatever the key or distance. **Key** (Text 2), **Key** **Matches**, **In Range**, **Distance**. Needs Listen To Raycast; Auto Toggle can be off. |
| Door Opening, Door Opened | It started to open; it is fully open. |
| Door Closing, Door Closed | It started to close; it is fully closed. |
| Locked Door Tried | Something tried to open or close it while Locked. Show "Locked" or play a rattle. |
| Signals are sent from the door's own update, never from inside the node that caused them, so a graph answering Door Opened can call Close Door safely. |  |


### A hundred doors
• Make **one** door entity and place it a hundred times. Every copy shares its graph; each has its own Door
properties in the level. A door with logic of its own, a quest door say, gets its own entity. • Cost: a door standing still does nothing per frame worth measuring. Per use press, each listening door checks "is this me?", which is a few comparisons. • Graphs that must tell one door from another should compare **Entity**, not names. Entity ids are always unique; names are only unique while nobody copies a door.

