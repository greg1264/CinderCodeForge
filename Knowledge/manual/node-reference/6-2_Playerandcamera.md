# 6.2 Player and camera
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: Mouse look, the camera, movement keys, the screen raycast, character choice and skill points.
status: reference (svfire manual v48)
---

# 6.2 Player and camera
Mouse look, the camera, movement keys, the screen raycast, character choice and skill points.

> **Quick start**
> 1. These components sit on mplayer. Their nodes are under each component's name in Add Node.
> 2. In C++: include the header named under the component, such as GameTokenSchematyc/GameTokenSchematyc.h for Player Mouse Yaw.
> 3. On the player: m_pEntity->GetComponent<CPlayerMouseYawComponent>(). From another entity, find the player with Nodes::Players::GetLocalPlayer() first.
> 4. Call the function shown under the node.


> **Tip**
> Sensitivity and Invert changed by a Set node go back to the Properties values when game mode ends, so trying out an options menu in Sandbox never changes the level.


> **Common Mistake**
> Raycast From Screen with Text 2 empty only casts. Fill Text 2 with the action, such as use, to send the raycast signal to doors and every other listener.


### It works if…

**It works if…**
- The node shows under the component's name once the component is on mplayer.
- GetComponent on the player gives a pointer, not nullptr.

*Every setting and node is on the next pages: "6.2 Player and camera: in detail".*

## 6.2 Player and camera: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node.

### Player Mouse Yaw
**C++:** CPlayerMouseYawComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CPlayerMouseYawComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Mouse X To Character Yaw** ['m', 'In: Mouse X'] ['m', 'Out: Applied Degrees'] | Optional manual input node; Automatic Input on the component normally handles Mouse X without graph wiring. |
|  |  |
| **Apply Mouse Y To Camera Pitch** ['m', 'In: Mouse Y'] ['m', 'Out: Pitch Degrees'] | Optional manual node; Drive Camera Pitch normally routes Mouse Y to Local Camera Pitch without graph wiring. |
|  |  |
| **Set Mouse Yaw Options** ['m', 'In: Sensitivity, Invert, Enabled'] | Sensitivity, Invert and Enabled in one node. Back to the Properties values when game mode ends. |
|  |  |
| **Get Character Forward Direction** ['m', 'Out: Direction'] | Returns the owning character's live horizontal forward direction after mouse yaw. |
|  |  |
| **Get Character Right Direction** ['m', 'Out: Direction'] | Returns the owning character's live horizontal right direction after mouse yaw. |
|  |  |
| **Build Character Move Direction** ['m', 'In: Forward Amount, Right Amount'] ['m', 'Out: Direction'] | Combines forward/back and right/left amounts into a normalized direction using current character yaw. |
|  |  |
| **Set Mouse Yaw Sensitivity** ['m', 'In: Sensitivity'] | Yaw degrees per unit of mouse X, e.g. from an options slider. Back to the Properties value when game mode ends. |
|  |  |
| **Get Mouse Yaw Sensitivity** ['m', 'Out: Sensitivity'] | Current Sensitivity. |
|  |  |
| **Set Mouse Yaw Invert** ['m', 'In: Invert'] | Reverses the horizontal mouse direction. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Mouse Yaw Invert** ['m', 'Out: Invert'] | Current Invert. |
|  |  |


### Local Camera Pitch
**C++:** CLocalCameraPitchComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CLocalCameraPitchComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Mouse Y** ['m', 'In: Mouse Y'] ['m', 'Out: Pitch Degrees'] | Adds Mouse Y to this entity's local Camera Component pitch and clamps it to the component limits. |
|  |  |
| **Reset Local Camera Pitch** ['m', 'No pins'] | Returns the local camera pitch to Start Pitch after a teleport or respawn. |
|  |  |
| **Get Camera Aim Origin** ['m', 'Out: Origin'] | World point the aim ray starts from. |
|  |  |
| **Get Camera Aim Direction** ['m', 'Out: Direction'] | World forward axis of the camera; the ray under a centred crosshair, including character yaw and camera pitch. |
|  |  |
| **Set Camera Pitch Limits** ['m', 'In: Minimum, Maximum'] | Changes how far up and down the camera can look; re-clamps the current pitch straight away. |
|  |  |
| **Get Camera Pitch Degrees** ['m', 'Out: Pitch Degrees'] | Current local camera pitch in degrees. |
|  |  |
| **Set Camera Pitch Sensitivity** ['m', 'In: Sensitivity'] | Degrees per unit of mouse Y, e.g. from an options slider. Back to the Properties value when game mode ends. |
|  |  |
| **Get Camera Pitch Sensitivity** ['m', 'Out: Sensitivity'] | Current Sensitivity. |
|  |  |
| **Set Camera Pitch Invert Y** ['m', 'In: Invert Y'] | Reverses the vertical mouse direction. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Camera Pitch Invert Y** ['m', 'Out: Invert Y'] | Current Invert Y. |
|  |  |
| **Get Camera Pitch Minimum** ['m', 'Out: Minimum'] | Current Minimum. |
|  |  |
| **Get Camera Pitch Maximum** ['m', 'Out: Maximum'] | Current Maximum. |
|  |  |


### Move Direction Queue
**C++:** CMoveDirectionQueueComponent, in Components/MoveDirectionQueue.h. Get it with GetComponent<CMoveDirectionQueueComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Press Direction** ['m', 'In: Name'] | A movement key went down: puts its direction at the front, so it is now in charge. Names not in Directions are ignored. |
|  |  |
| **Release Direction** ['m', 'In: Name'] | A movement key came up: takes its direction out of the list; the newest key still held takes over, or Idle Name when none is. |
|  |  |
| **Clear Directions** ['m', 'No pins'] | Forgets every held key, so the direction becomes Idle Name; use when key releases may have been missed. |
|  |  |
| **Get Current Direction** ['m', 'Out: Direction'] | The newest held direction, or Idle Name when none is held. |
|  |  |
| **Get Held Count** ['m', 'Out: Held'] | How many movement keys are held right now. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Direction Changed** ['m', 'Pins: Direction, Previous'] | Sent when the newest held movement key changes, or Idle Name when none is held. |


### Screen Raycast
**C++:** CScreenRaycastComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CScreenRaycastComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Raycast From Screen** ['m', 'In: X, Y, Max Distance, Text 2'] ['m', 'Out: Hit, Position, Normal, Entity Id, Entity'] ['m', 'Name, Distance, World Hit'] | Casts through a viewport pixel, skipping the ignore list; negative X or Y uses the live viewport centre. With Text 2 filled in it also sends the raycast signal (Send Name) to every raycast listener: Type = the hit's Entity Types, Text = its name, Text 2, Number = distance, Entity, Bool = Hit, Vector = position. Empty Text 2 sends nothing. |
|  |  |
| **Get Last Hit Entity** ['m', 'Out: Entity'] | Entity from the most recent cast, as a return value; use if the Entity Id socket on the cast node stays empty. |
|  |  |
| **Get Last Hit Entity Name** ['m', 'Out: Entity Name'] | Name of what the most recent cast hit; empty after a miss. |
|  |  |
| **Get Screen Ray** ['m', 'In: X, Y'] ['m', 'Out: Success, Origin, Direction'] | Same ray without casting; use for tracer origins or a manually spawned projectile. |
|  |  |
| **Add Ignore Entity** ['m', 'In: Entity'] | Adds a runtime entity to the ignore list; use for spawned entities the properties cannot name. |
|  |  |
| **Add Ignore Entity By Name** ['m', 'In: Entity Name'] | Adds the entity with this name to the ignore list; @player works. Does nothing when no entity has the name. |
|  |  |
| **Clear Ignore Entities** ['m', 'No pins'] | Clears only the runtime additions; the component's named properties still apply. |
|  |  |
| **Set Screen Raycast Debug** ['m', 'In: Enabled'] | Draws the last ray red on a hit and blue on a miss, with a sphere at the impact. |
|  |  |
| **Send Last Team Raycast Hit** ['m', 'In: Damage'] ['m', 'Out: Accepted'] | Sends the latest entity raycast hit to its Team Raycast Hit Listener; the Screen Raycast owner is the attacker and only hostile Team 1/Team 2 pairs are accepted. |
|  |  |


### Character Select
**C++:** CCharacterSelectComponent, in Components/CharacterSelect.h. Get it with GetComponent<CCharacterSelectComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Character** ['m', 'In: Name'] ['m', 'Out: Found'] | Swaps to the character with this Name and writes it to Save Token. Character Changed follows once the new body is in. Found is false for an unknown Name. |
|  |  |
| **Apply Character Index** ['m', 'In: Index'] ['m', 'Out: Found'] | Same as Apply Character, by slot number 1-8. |
|  |  |
| **Step Character** ['m', 'In: Step'] ['m', 'Out: Index'] | For select screen arrows: Step 1 applies the next filled slot, -1 the previous; wraps around. Index is the slot applied (0 when none are filled). |
|  |  |
| **Apply Saved Character** ['m', 'Out: Found'] | Applies the character named in Save Token, e.g. right after Load Persistent Tokens. Found is false when the token is empty or unknown. |
|  |  |
| **Get Character** ['m', 'Out: Index, Name, Health, Mana, Stamina'] | The character chosen last: its slot Index (0 = none, the Animated Mesh's own File), Name and starting Health, Mana, Stamina. |
|  |  |
| **Get Character Count** ['m', 'Out: Count'] | How many slots have both a Name and a Character File. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Character Changed** ['m', 'Pins: Name, Index, Health, Mana, Stamina'] | The new character's body is in. On a new game, set max health and so on from these. |


### Skill Points
**C++:** CSkillPointsComponent, in Components/SkillPoints.h. Get it with GetComponent<CSkillPointsComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Add Points** ['m', 'In: Amount'] | Adds points available to spend, e.g. when an item is collected. Amount 0 does nothing. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Spend Point** ['m', 'In: Skill'] ['m', 'Out: Spent'] | Puts one available point into a skill. Sends Skill Raised, or Skill Point Refused. |
|  |  |
| **Set Available Points** ['m', 'In: Amount'] | Sets the points available to spend (loading a save, testing). |
|  |  |
| **Set Skill Total** ['m', 'In: Skill, Total'] | Sets how many points are in a skill (loading a save, testing). Doesn't send Skill Raised. |
|  |  |
| **Refund All Points** ['m', 'No pins'] | Every skill back to 0; its points become available again. |
|  |  |
| **Get Available Points** ['m', 'Out: Available'] | Points available to spend. |
|  |  |
| **Get Skill Total** ['m', 'In: Skill'] ['m', 'Out: Total'] | Points in a skill; 0 for a name not in Skills. |
|  |  |
| **Get Points Earned** ['m', 'Out: Earned'] | Points earned altogether, spent or not. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Skill Raised** ['m', 'Pins: Skill, Total, Available'] | A point went into a skill. Use it to raise max health, mana and so on. |
| **Skill Point Refused** ['m', 'Pins: Skill, Reason'] | Spend Point did nothing: no points available, the skill isn't in Skills, or it is at Max Per Skill. |
| **Skill Points Changed** ['m', 'Pins: Available, Earned'] | Points were added, spent, set or refunded. Refresh menu labels or the HUD here. |


## 6.2 Player and camera: newer nodes
Nodes added since this chapter was written. Set nodes go back to the Properties value when game mode ends.

### Aim Zoom

| Node and pins | What it does |
| --- | --- |
| **Start Zoom / Stop Zoom / Toggle Zoom** | Zooms in or out, the same as holding right mouse. |
| **Is Zoomed** ['m', 'Out: Zoomed'] | True from the moment zoom is asked for until it is released. |
| **Get Zoom Blend** ['m', 'Out: Blend'] | 0 = normal view, 1 = fully zoomed. |


### Player Mouse Yaw: gamepad stick

| Node and pins | What it does |
| --- | --- |
| **Set Stick Look** ['m', 'In: Enabled'] | Right-stick look on or off. |
| **Set Stick Yaw Speed / Set Stick Pitch Speed** ['m', 'In: Speed'] | Degrees per second at full stick, e.g. from an options slider. |
| **Set Stick Dead Zone** ['m', 'In: Dead Zone'] | Stick values below this (0-1) are ignored. |
| **Get Right Stick Y** ['m', 'Out: Y'] | Live right-stick Y after the dead zone, -1 to 1, up positive. |


### Screen Raycast

| Node and pins | What it does |
| --- | --- |
| **Screen Raycast Action Shoot** | Wire before a shooting raycast: rays pass through plants, brushes and terrain between camera and player. Stays on until Action Use. |
| **Screen Raycast Action Use** | Wire before a use raycast: rays hit everything, near plants included (the default). |


### Climber

| Node and pins | What it does |
| --- | --- |
| **Set Block Action Map** ['m', 'In: Action Map'] | The action map turned off while climbing (default inputbindings). Chapter 1.17. |

From C++: CAimZoomComponent (Components/AimZoom.h), CPlayerMouseYawComponent and CScreenRaycastComponent (GameTokenSchematyc.h), CClimberComponent (Components/Climb.h): the same names as functions.

