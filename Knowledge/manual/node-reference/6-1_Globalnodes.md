# 6.1 Global nodes
tags: global, nodes, node-reference, svfire, manual, cryengine
about: The 129 nodes that need no component, in 21 groups, and the C++ call for each.
status: reference (svfire manual v48)
---

# 6.1 Global nodes
The 129 nodes that need no component, in 21 groups, and the C++ call for each.

> **Quick start**
> 1. In a graph: Add Node, then the group, such as Doors or Game Tokens. Nothing has to be on the entity.
> 2. In C++: #include "Components/GlobalNodes.h".
> 3. Call Nodes::*Group*::*Name*, spaces taken out: Game Tokens::Set Float is Nodes::GameTokens::SetFloat("Health", 100.0f).
> 4. The first output is the return value. Any other output is a reference you pass in.


> **Tip**
> An empty Entity means the Local Player on the Animations, Characters and Skills nodes, so a menu's graph, or any code, can act on the player without finding him first.


> **Common Mistake**
> Range wants entity names, where @player works. Doors, Types and Vehicles want entity ids, such as the Entity Id a raycast hit.


### It works if…

**It works if…**
- The node is under its group in Add Node, and its call builds with only GlobalNodes.h included.
- Node and call give the same result for the same pins.

*Every setting and node is on the next pages: "6.1 Global nodes: in detail".*

## 6.1 Global nodes: in detail
The groups are in A to Z order. In each table the node and its pins are on the left, what it does on the right, and the C++ call underneath. Include Components/GlobalNodes.h once and every call here is available.

### Abilities
**C++:** Nodes::Abilities, in Components/GlobalNodes.h. Defined at the end of Components/PlayerAbilities.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Use Ability** ['m', 'In: Name'] ['m', 'Out: Used'] | Uses the named ability on the Player Abilities entity, from any graph. |
|  |  |
| **Is Ability Active** ['m', 'In: Name'] ['m', 'Out: Active'] | True while the named Buff is running on the Player Abilities entity, from any graph. |
|  |  |
| **Get Ability Cooldown** ['m', 'In: Name'] ['m', 'Out: Seconds Left'] | Seconds until the named ability can be used again, from any graph; 0 when ready. |
|  |  |
| **Get Mana** ['m', 'Out: Mana'] | Current mana of the Player Abilities entity, from any graph. |
|  |  |
| **Get Max Mana** ['m', 'Out: Max Mana'] | Mana when full, from any graph, for a HUD bar. |
|  |  |
| **Set Mana** ['m', 'In: Mana'] ['m', 'Out: New Mana'] | Sets the Player Abilities entity's mana, kept between 0 and Max Mana; outputs the mana it ended up at. |
|  |  |
| **Add Mana** ['m', 'In: Amount'] ['m', 'Out: New Mana'] | Adds to the Player Abilities entity's mana (negative drains it); outputs the mana it ended up at. |
|  |  |
| **Set Max Mana** ['m', 'In: Max Mana'] | Mana when full, e.g. raised on a level-up; current mana is cut down if it is now above it, on the Player Abilities entity, from any graph. |
|  |  |
| **Set Mana Regen** ['m', 'In: Mana Regen'] | Mana refilled per second, on the Player Abilities entity, from any graph. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Mana Regen** ['m', 'Out: Mana Regen'] | Current Mana Regen of the Player Abilities entity, from any graph. |
|  |  |
| **Set Mana Regen Delay** ['m', 'In: Mana Regen Delay'] | Seconds mana waits after an ability use before refilling, while Mana Regen Cooldown is on, on the Player Abilities entity, from any graph. |
|  |  |
| **Get Mana Regen Delay** ['m', 'Out: Mana Regen Delay'] | Current Mana Regen Delay of the Player Abilities entity, from any graph. |
|  |  |
| **Set Mana Regen Cooldown** ['m', 'In: Mana Regen Cooldown'] | On: mana waits Mana Regen Delay after each use. Off: it refills straight away, on the Player Abilities entity, from any graph. |
|  |  |
| **Get Mana Regen Cooldown** ['m', 'Out: Mana Regen Cooldown'] | Current Mana Regen Cooldown of the Player Abilities entity, from any graph. |
|  |  |
| **Set Ability Mana Cost** ['m', 'In: Name, Mana Cost'] ['m', 'Out: Found'] | Mana the named ability costs, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Mana Cost** ['m', 'In: Name'] ['m', 'Out: Mana Cost'] | Current Mana Cost of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |
| **Set Ability Cooldown Time** ['m', 'In: Name, Cooldown Time'] ['m', 'Out: Found'] | Seconds the named ability cools down after each use; a cooldown already running keeps its time. Get Ability Cooldown still gives the seconds left, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Cooldown Time** ['m', 'In: Name'] ['m', 'Out: Cooldown Time'] | Current Cooldown Time of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |
| **Set Ability Damage** ['m', 'In: Name, Damage'] ['m', 'Out: Found'] | Raycast Spell: damage the named ability sends, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Damage** ['m', 'In: Name'] ['m', 'Out: Damage'] | Current Damage of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Ability Duration** ['m', 'In: Name, Duration'] ['m', 'Out: Found'] | Buff: seconds the named ability stays on, from its next use, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Duration** ['m', 'In: Name'] ['m', 'Out: Duration'] | Current Duration of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |
| **Set Ability Range** ['m', 'In: Name, Range'] ['m', 'Out: Found'] | Raycast Spell: reach of the named ability, in metres, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Range** ['m', 'In: Name'] ['m', 'Out: Range'] | Current Range of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |


### Animations
**C++:** Nodes::Animations, in Components/GlobalNodes.h. Defined at the end of Components/AnimationSet.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Animation Folder** ['m', 'In: Entity, Set Name, Folder'] ['m', 'Out: Found'] | Sets the Animation Folder of the Animation Set(s) whose Set Names include Set Name, e.g. pistol. |
|  |  |
| **Set Character Folder** ['m', 'In: Entity, Character Folder'] ['m', 'Out: Found'] | One node per character: every Animation Set uses this folder plus the last part of its own folder. |
|  |  |
| **Get Animation Folder** ['m', 'In: Entity, Set Name'] ['m', 'Out: Found, Folder'] | The Animation Folder the Animation Set named Set Name is using now. Entity empty = the Local Player. |
|  |  |


### Audio
**C++:** Nodes::Audio, in Components/GlobalNodes.h. Defined at the end of Components/SimpleAudio.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Play Sound 2D** ['m', 'In: Sound Name'] ['m', 'Out: Played'] | Plays a sound flat, the same everywhere (UI, music); 3D settings are ignored. |
|  |  |
| **Play Sound At Position** ['m', 'In: Sound Name, Position'] ['m', 'Out: Played'] | Plays a sound at a point in the world; a 2D sound plays flat. |
|  |  |
| **Stop Sound** ['m', 'In: Sound Name'] ['m', 'Out: Stopped'] | Stops every playing copy of a sound, from any entity. |
|  |  |
| **Stop All Sounds** ['m', 'No pins'] | Stops every sound that is playing. |
|  |  |
| **Is Sound Playing** ['m', 'In: Sound Name'] ['m', 'Out: Playing'] | True while any copy of the sound is playing. |
|  |  |
| **Set Group Volume** ['m', 'In: Group, Volume'] ['m', 'Out: Set'] | Player volume for a group, e.g. Music 0.5 from an options menu; 0 is silent, 1 is as mixed in the sounds file. |
|  |  |
| **Get Group Volume** ['m', 'In: Group'] ['m', 'Out: Volume'] | The volume last set with Set Group Volume (1 if never set). |
|  |  |
| **Set Master Volume** ['m', 'In: Volume'] | Volume of everything; 0 is silent, 1 is normal. |
|  |  |
| **Get Master Volume** ['m', 'Out: Volume'] | The volume last set with Set Master Volume (1 if never set). |
|  |  |


### Characters
**C++:** Nodes::Characters, in Components/GlobalNodes.h. Defined at the end of Components/CharacterSelect.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Player Character** ['m', 'In: Entity, Name'] ['m', 'Out: Found'] | For a menu's graph: Apply Character on the entity's Character Select. Entity empty = the Local Player. |
|  |  |


### Console
**C++:** Nodes::Console, in Components/GlobalNodes.h. Defined at the end of Components/ConsoleVarNodes.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Console Number** ['m', 'In: Name'] ['m', 'Out: Value'] | Reads a setting as a number, for example r_VSync or sys_spec. |
|  |  |
| **Get Console Text** ['m', 'In: Name'] ['m', 'Out: Value'] | Reads a setting as text, ready to show on a menu button. |
|  |  |
| **Set Console Number** ['m', 'In: Name, Value'] ['m', 'Out: Applied'] | Writes a number to a setting; false when there is no setting with that name. |
|  |  |
| **Set Console Text** ['m', 'In: Name, Value'] ['m', 'Out: Applied'] | Writes text to a setting; false when there is no setting with that name. |
|  |  |
| **Run Console Command** ['m', 'In: Command, Next Frame'] ['m', 'Out: Ran'] | Runs a console command, optionally on the next frame. |
|  |  |
| **Load Level** ['m', 'In: Level Name'] ['m', 'Out: Started'] | Loads a level by name, e.g. mainmenu; launcher only, Sandbox just warns. |
|  |  |


### Debug Log
**C++:** Nodes::DebugLog, in Components/GlobalNodes.h. Defined at the end of Components/UIDebugLog.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Log** ['m', 'In: Text'] ['m', 'Out: Logged'] | Adds a line to the on-screen debug log. |
|  |  |
| **Clear** ['m', 'No pins'] | Empties the log and returns the view to the newest line. |
|  |  |
| **Scroll** ['m', 'In: Lines'] | Positive scrolls back into history, negative returns toward the newest line. |
|  |  |
| **Set Position** ['m', 'In: X, Y'] | Overlay pixel position of the newest line; feed Get Viewport Center X and Y to centre it. |
|  |  |
| **Set Text Size** ['m', 'In: Size'] | Text height in overlay pixels. |
|  |  |


### Doors
**C++:** Nodes::Doors, in Components/GlobalNodes.h. Defined at the end of Components/Door.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Open Door** ['m', 'In: Door'] ['m', 'Out: Done'] | Opens the door Door is, or is a part of. Done is false when it is Locked or not a door. |
|  |  |
| **Close Door** ['m', 'In: Door'] ['m', 'Out: Done'] | Closes the door Door is, or is a part of. Done is false when it is Locked or not a door. |
|  |  |
| **Toggle Door** ['m', 'In: Door'] ['m', 'Out: Done'] | Opens or closes the door Door is, or is a part of. Done is false when it is Locked or not a door. |
|  |  |
| **Set Door Locked** ['m', 'In: Door, Locked'] ['m', 'Out: Found'] | Locks or unlocks the door Door is, or is a part of. Found is false when it is not a door. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Door Open** ['m', 'In: Door'] ['m', 'Out: Open'] | True when the door Door is, or is a part of, is open or opening. |
|  |  |
| **Is Door Locked** ['m', 'In: Door'] ['m', 'Out: Locked'] | True when the door Door is, or is a part of, is Locked. |
|  |  |


### Game Tokens
**C++:** Nodes::GameTokens, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Float** ['m', 'In: Token Name, Value'] | Creates or sets a float GameToken. |
|  |  |
| **Set Int** ['m', 'In: Token Name, Value'] | Creates or sets an integer GameToken. |
|  |  |
| **Set Bool** ['m', 'In: Token Name, Value'] | Creates or sets a boolean GameToken. |
|  |  |
| **Set String** ['m', 'In: Token Name, Value'] | Creates or sets a string GameToken. |
|  |  |
| **Set Vector3** ['m', 'In: Token Name, Value'] | Creates or sets an X/Y/Z coordinate GameToken. |
|  |  |
| **Set Transform** ['m', 'In: Token Name, Transform'] | Stores a Schematyc Transform as position, rotation, and scale GameTokens. |
|  |  |
| **Get Float** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as float. |
|  |  |
| **Get Int** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as integer. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Bool** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as boolean. |
|  |  |
| **Get String** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as string. |
|  |  |
| **Get Vector3** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as X/Y/Z coordinates. |
|  |  |
| **Get Transform** ['m', 'In: Token Name'] ['m', 'Out: Transform'] | Reconstructs a Schematyc Transform from position, rotation, and scale GameTokens. |
|  |  |
| **Exists** ['m', 'In: Token Name'] ['m', 'Out: Exists'] | Checks whether a GameToken exists. |
|  |  |
| **Delete** ['m', 'In: Token Name'] | Deletes a runtime GameToken. |
|  |  |
| **Add Float** ['m', 'In: Token Name, Amount'] | Adds an amount to a float GameToken. |
|  |  |
| **Add Int** ['m', 'In: Token Name, Amount'] | Adds an amount to an integer GameToken. |
|  |  |
| **Add Vector3** ['m', 'In: Token Name, Amount'] | Adds an X/Y/Z offset to a Vector3 GameToken. |
|  |  |
| **Check Float** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a GameToken with a float. |
|  |  |
| **Check Int** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a GameToken with an integer. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Check Bool** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a GameToken with a boolean. |
|  |  |
| **Check String** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Case-insensitive GameToken string comparison. |
|  |  |
| **Check Vector3** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a Vector3 GameToken with X/Y/Z coordinates. |
|  |  |
| **Get Token Count** ['m', 'Out: Count'] | Returns the number of real GameTokens currently loaded. |
|  |  |
| **Store All Level Tokens** ['m', 'No pins'] | Stores all tokens so they can be restored after a level reload or change. |
|  |  |
| **Restore Level Tokens** ['m', 'No pins'] | Restores tokens previously stored for a level reload or change. |
|  |  |
| **Increment Reload Count** ['m', 'In: Token Name'] ['m', 'Out: Count'] | Increments an integer token and returns the new reload count. |
|  |  |
| **Save Persistent Tokens** ['m', 'In: Save Name'] ['m', 'Out: Success'] | Saves all tokens to a named XML file under the CRYENGINE user folder. |
|  |  |
| **Load Persistent Tokens** ['m', 'In: Save Name'] ['m', 'Out: Loaded Count'] | Loads a named token XML file; returns token count, or -1 on error. |
|  |  |
| **Persistent Save Exists** ['m', 'In: Save Name'] ['m', 'Out: Exists'] | True if a Save Persistent Tokens file with this name exists; loads nothing. False means a new character / first run. |
|  |  |


### Gameplay Teams
**C++:** Nodes::GameplayTeams, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Entity Team** ['m', 'In: Entity, Team'] ['m', 'Out: Found'] | Sets the Gameplay Team of the given entity only, adding the component if it has none. Back to its Properties value when game mode ends. |
|  |  |
| **Get Entity Team** ['m', 'In: Entity'] ['m', 'Out: Team'] | The given entity's Gameplay Team; Neutral when it has none. |
|  |  |


### Input
**C++:** Nodes::Input, in Components/GlobalNodes.h. Defined at the end of Components/InputNodes.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Player Input Enabled** ['m', 'In: Action Map, Enabled'] ['m', 'Out: Found'] | Switches an action map's bindings off or back on, the way an open menu does; the player's map is usually inputbindings. Put back when game mode ends. |
|  |  |
| **Is Player Input Enabled** ['m', 'In: Action Map'] ['m', 'Out: Enabled'] | True while the action map is on; false while a menu, Set Player Input Enabled or a vehicle has it off. |
|  |  |


### Level
**C++:** Nodes::Level, in Components/GlobalNodes.h. Defined at the end of Components/GameEvents.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Current Level Name** ['m', 'Out: Level Name'] | Name of the level that is loaded now; empty while none is. |
|  |  |


### Named Signals
**C++:** Nodes::NamedSignals, in Components/GlobalNodes.h. Defined at the end of Components/NamedSignals.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Send Named Signal** ['m', 'In: Channel, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires Named Signal Received in every Named Signal Receiver listening on Channel. Sent is false when nobody was listening. |
|  |  |
| **Send Named Signal To Type** ['m', 'In: Channel, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Like Send Named Signal, but only receivers on entities whose Entity Type matches Type (vehicle, or vehicle,plane for either). |
|  |  |
| **Send Named Signal To Entity** ['m', 'In: Target, Channel, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires Named Signal Received only in Target's receivers listening on Channel, e.g. the Entity Id a raycast hit. Type arrives as Target's own Types. |
|  |  |
| **Send Signal By Name** ['m', 'In: Name, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires the signal with this Name (vehicle fires Vehicle Signal) in every entity's graph. Several names, vehicle,raycast, fire each. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Send Signal By Name To Type** ['m', 'In: Name, Type, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Like Send Signal By Name, but only entities whose Entity Type matches Type hear it. |
|  |  |
| **Send Signal By Name To Entity** ['m', 'In: Target, Name, Integer, Number, Text,'] ['m', 'Text 2, Text 3, Text 4, Entity, Bool, Vector'] ['m', 'Out: Sent'] | Fires the signal with this Name only in Target's graph, e.g. the Entity Id a raycast hit. Type arrives as Target's own Types. |
|  |  |
| The receiving end is one signal per name, 57 of them, each a node of its own with no component needed. Picking the node picks the name; each carries Type, Integer, Number, Text to Text 4, Entity, Bool and Vector. In C++ they are heard with a listener (chapter 3.18). |  |
| **Signal node** **Name** | **Signal node** **Name** **Signal node** **Name** |
| Interact Signal interact | Open Signal open Save Signal save |
| Use Signal use | Close Signal close Load Signal load |
| Attack Signal attack | Lock Signal lock Sound Signal sound |
| Vehicle Signal vehicle | Unlock Signal unlock Music Signal music |
| Raycast Signal raycast | Switch Signal switch Effect Signal effect |
| Damage Signal damage | Trigger Signal trigger Animation Signal animation |
| Heal Signal heal | Activate Signal activate Ability Signal ability |
| Death Signal death | Deactivate Signal deactivate Mana Signal mana |
| Spawn Signal spawn | Enter Signal enter Health Signal health |
| Respawn Signal respawn | Exit Signal exit Inventory Signal inventory |
| Pickup Signal pickup | Alert Signal alert Dialogue Signal dialogue |
| Drop Signal drop | Aggro Signal aggro Quest Signal quest |
| Equip Signal equip | Target Signal target Player Action Signal player action |
| Unequip Signal unequip | UI Signal ui Player Stats Signal player stats |
| Reload Signal reload | HUD Signal hud Game Signal game |
| Fire Signal fire | Menu Signal menu Stamina Signal stamina |
| Ammo Signal ammo | Score Signal score Skillpoints Signal skillpoints |


| Signal node | Name | Signal node | Name | Signal node | Name |
| --- | --- | --- | --- | --- | --- |


| Signal node | Name | Signal node | Name | Signal node | Name |
| --- | --- | --- | --- | --- | --- |
| Weapon Signal | weapon | Objective Signal | objective | Vehicle Exit Signal | vehicle exit |
| Door Signal | door | Checkpoint Signal | checkpoint | Vehicle Enter Signal | vehicle enter |


| Signal and pins | When it is sent |
| --- | --- |
| **Any Signal By Name** ['m', 'Pins: Name'] | Sent for every Send Signal By Name, whatever its Name. |


### Players
**C++:** Nodes::Players, in Components/GlobalNodes.h. Defined at the end of Components/LocalPlayer.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Local Player** ['m', 'Out: Found, Entity'] | The entity that has the Local Player component; Found is false when none has it. In C++ only the id comes back: INVALID_ENTITYID when Found would be false. |
|  |  |


### Range
**C++:** Nodes::Range, in Components/GlobalNodes.h. Defined at the end of Components/InRange.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Entity In Range** ['m', 'In: Entity A, Entity B, Range, Line Of Sight'] ['m', 'Out: In Range'] | True if Entity B is within Range metres of Entity A; with Line Of Sight, only if nothing blocks the view. Names accept @player. |
|  |  |
| **Get Distance Between** ['m', 'In: Entity A, Entity B'] ['m', 'Out: Distance'] | Metres between two entities, by name; -1 when either is missing. Names accept @player. |
|  |  |


### Skills
**C++:** Nodes::Skills, in Components/GlobalNodes.h. Defined at the end of Components/SkillPoints.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Give Skill Points** ['m', 'In: Entity, Amount'] ['m', 'Out: Given'] | For a collected item: adds points to the entity's Skill Points. Entity empty = the Local Player. |
|  |  |


### String
**C++:** Nodes::String, in Components/GlobalNodes.h. Defined at the end of Components/LogicAny.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set String** ['m', 'In: Value'] ['m', 'Out: Out'] | Like Flow Graph's String:SetString: type the text once in Value, then wire Out to as many text pins as you like. |
|  |  |


### Types
**C++:** Nodes::Types, in Components/GlobalNodes.h. Defined at the end of Components/EntityType.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Entity Type** ['m', 'In: Entity, Type'] ['m', 'Out: Is Type'] | True if the entity, or one it is part of, has an Entity Type with this name (or any of several, comma separated). Feed it a raycast's Entity Id. |
|  |  |
| **Get Types Of Entity** ['m', 'In: Entity'] ['m', 'Out: Types'] | The entity's Types (or the nearest parent's); empty when it has no Entity Type. |
|  |  |


### UI Utilities
**C++:** Nodes::UIUtilities, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Viewport Width** ['m', 'Out: Value'] | Width of the UI overlay viewport in pixels. |
|  |  |
| **Get Viewport Height** ['m', 'Out: Value'] | Height of the UI overlay viewport in pixels. |
|  |  |
| **Get Viewport Center X** ['m', 'Out: Value'] | Viewport width divided by two. |
|  |  |
| **Get Viewport Center Y** ['m', 'Out: Value'] | Viewport height divided by two. |
|  |  |
| **Get Render Width** ['m', 'Out: Value'] | Main game render width in pixels. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Render Height** ['m', 'Out: Value'] | Main game render height in pixels. |
|  |  |


### Vehicles
**C++:** Nodes::Vehicles, in Components/GlobalNodes.h. Defined at the end of Components/VehicleNodes.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Vehicle** ['m', 'In: Entity'] ['m', 'Out: Is Vehicle'] | True if the entity, or one it is part of, has Vehicle Driver or Plane Driver. Feed it a raycast's Entity Id. |
|  |  |
| **Get Vehicle Entity** ['m', 'In: Entity'] ['m', 'Out: Vehicle'] | The car or plane itself, when the entity is a part parented under it; empty if it is no vehicle. |
|  |  |
| **Enter Vehicle** ['m', 'In: Vehicle, Passenger'] ['m', 'Out: Got In'] | Puts Passenger into the car or plane and starts driving or flying. An empty Passenger uses the vehicle's Passenger Name. Got In is false if it is no vehicle or already occupied. |
|  |  |
| **Exit Vehicle** ['m', 'In: Vehicle'] ['m', 'Out: Got Out'] | Gets the passenger out of this car or plane, beside it. |
|  |  |
| **Exit Current Vehicle** ['m', 'In: Passenger'] ['m', 'Out: Got Out'] | Gets Passenger out of whatever car or plane they are in, with no need to aim at it. |
|  |  |
| **Get Current Vehicle** ['m', 'In: Passenger'] ['m', 'Out: Vehicle'] | The car or plane Passenger is riding in; empty when on foot. |
|  |  |
| **Is Vehicle Occupied** ['m', 'In: Vehicle'] ['m', 'Out: Occupied'] | True while somebody is in this car or plane. |
|  |  |
| **Get Vehicle Passenger** ['m', 'In: Vehicle'] ['m', 'Out: Passenger'] | Who is in this car or plane, if anyone. |
|  |  |


### Weapon Attachments
**C++:** Nodes::WeaponAttachments, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Attach Entity To Character Joint** ['m', 'In: Owner Entity, Attachment Entity, Joint'] ['m', 'Name, Local Rotation Degrees'] ['m', 'Out: Attached'] | Global command that attaches one entity to an owner character joint with a joint-local rotation. |
|  |  |
| **Detach Entity From Character Joint** ['m', 'In: Attachment Entity'] ['m', 'Out: Detached'] | Global command that releases the supplied attachment entity from its current character joint. |
|  |  |


### World Save
**C++:** Nodes::WorldSave, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Save Dynamic World** ['m', 'In: Save Name'] ['m', 'Out: Success'] | Saves non-static transforms, physics, component properties and runtime entity proxies without GameTokens or a legacy player actor. |
|  |  |
| **Load Dynamic World** ['m', 'In: Save Name'] ['m', 'Out: Success'] | Restores the non-static entities saved by Save Dynamic World. |
|  |  |
| **Save Entity State** ['m', 'In: Entity Name, Save Name, State'] ['m', 'Out: Success'] | Always-visible node that saves one uniquely named entity's state label. |
|  |  |
| **Load Entity State** ['m', 'In: Entity Name, Save Name'] ['m', 'Out: State'] | Always-visible node that loads one uniquely named entity's saved state label. |
|  |  |
| **Rename Entity** ['m', 'In: Entity Name, New Name'] ['m', 'Out: Renamed'] | Always-visible node that gives a uniquely named entity a new name while the game runs. Refuses a name another entity already has. |
|  |  |
| **Reset All Persistence** ['m', 'Out: Files Removed'] | Deletes every dynamic world, persistent token, and entity state save file; returns the total removed, or -1 on failure. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Delete All Dynamic World Saves** ['m', 'Out: Files Removed'] | Deletes every dynamic world snapshot; use when a stale snapshot is restoring state onto entities that have since changed. |
|  |  |
| **Delete Dynamic World Save** ['m', 'In: Save Name'] ['m', 'Out: Deleted'] | Deletes the dynamic world save with this name. Deleted is false when there was none. |
|  |  |
| **Delete All Persistent Token Saves** ['m', 'Out: Files Removed'] | Deletes every persistent token save; gives how many files went. |
|  |  |
| **Delete Persistent Token Save** ['m', 'In: Save Name'] ['m', 'Out: Deleted'] | Deletes the persistent token save with this name. Deleted is false when there was none. |
|  |  |
| **Delete All Entity State Saves** ['m', 'Out: Files Removed'] | Deletes every entity state save; gives how many files went. |
|  |  |
| **Delete Entity State Save** ['m', 'In: Save Name'] ['m', 'Out: Deleted'] | Deletes the entity state save with this name. Deleted is false when there was none. |
|  |  |


