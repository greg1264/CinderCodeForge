# 6.7 HUD, menus and sound
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: Simple HUD, Simple UI Menu, the older Simple UI Button, and Simple Audio.
status: reference (svfire manual v48)
---

# 6.7 HUD, menus and sound
Simple HUD, Simple UI Menu, the older Simple UI Button, and Simple Audio.

> **Quick start**
> 1. Simple HUD and Simple UI Menu go on the entity that owns the screen; Simple Audio on anything that makes a sound.
> 2. In C++: Simple HUD and Simple UI Button are in GameTokenSchematyc/GameTokenSchematyc.h. Simple UI Menu and Simple Audio have their own headers.
> 3. HUD colours take 0 to 1, or 0 to 255: any channel above 1 means the whole colour is read as 0 to 255.
> 4. Sounds are named in the sounds file made in Tools > Simple Audio. Play them by that name.


> **Tip**
> For a sound with no entity, such as a menu click, use the Audio group: Nodes::Audio::PlaySound2D("click").


> **Common Mistake**
> Calling PlaySound in code. The function is PlayNamedSound: windows.h turns PlaySound into PlaySoundA.


### It works if…

**It works if…**
- Bars, menu text and sounds change from code as they do from the nodes.
- Menu Button Clicked still reaches the menu's graph.

*Every setting and node is on the next pages: "6.7 HUD, menus and sound: in detail".*

## 6.7 HUD, menus and sound: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node.

### Simple HUD
**C++:** CSimpleHUDComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CSimpleHUDComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Show HUD** ['m', 'In: Index'] ['m', 'Out: Shown'] | Shows one bar, or every configured bar when Index is 0. |
|  |  |
| **Hide HUD** ['m', 'In: Index'] ['m', 'Out: Hidden'] | Hides one bar, or the whole HUD when Index is 0. |
|  |  |
| **Is HUD Visible** ['m', 'Out: Visible'] | True while the HUD is shown. |
|  |  |
| **Configure HUD Bar** ['m', 'In: Index, Label, Center X, Center Y,'] ['m', 'Width, Height, Text Size'] ['m', 'Out: Success'] | Configures one of six generic HUD bars; negative X/Y means viewport center. |
|  |  |
| **Set HUD Bar Value** ['m', 'In: Index, Value, Maximum'] ['m', 'Out: Success'] | Updates a configured HUD bar's current and maximum counts. |
|  |  |
| **Set HUD Bar Size** ['m', 'In: Index, Width, Height, Text Size'] ['m', 'Out: Success'] | Sets width, height and text size directly; zero on any input leaves it unchanged. |
|  |  |
| **Set HUD Bar Text** ['m', 'In: Index, Text'] ['m', 'Out: Success'] | Overrides the bar's text line; empty restores the generated label. |
|  |  |
| **Set HUD Bar Fill Color** ['m', 'In: Index, R, G, B, A'] ['m', 'Out: Success'] | Colour of bar Index's fill. R, G, B, A as 0 to 1, or 0 to 255. Success is false when there is no bar Index. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set HUD Bar Background Color** ['m', 'In: Index, R, G, B, A'] ['m', 'Out: Success'] | Colour behind bar Index's fill. R, G, B, A as 0 to 1, or 0 to 255. Success is false when there is no bar Index. |
|  |  |
| **Set HUD Bar Text Color** ['m', 'In: Index, R, G, B, A'] ['m', 'Out: Success'] | Colour of bar Index's text. R, G, B, A as 0 to 1, or 0 to 255. Success is false when there is no bar Index. |
|  |  |
| **Apply HUD Layout** ['m', 'In: Layout File'] ['m', 'Out: Success'] | Applies bar position, size, colour and visibility from a SimpleUI layout file, then reloads it automatically when the file is saved. |
|  |  |
| **Configure Crosshair** ['m', 'In: Center X, Center Y, Size, Gap,'] ['m', 'Thickness, Show Dot'] | Sets crosshair pixel centre, arm length, centre gap, stroke thickness, and centre dot; negative Centre X/Y uses the live viewport centre. |
|  |  |
| **Set Crosshair Color** ['m', 'In: R, G, B, A'] | Colour of the crosshair. R, G, B, A as 0 to 1, or 0 to 255. |
|  |  |
| **Show Crosshair** ['m', 'Out: Shown'] | Shows the crosshair; independent of Show HUD. |
|  |  |
| **Hide Crosshair** ['m', 'Out: Hidden'] | Hides the crosshair. Hidden is true when it was showing. |
|  |  |


### Simple UI Menu
**C++:** CSimpleUIMenuComponent, in Components/SimpleUIMenu.h. Get it with GetComponent<CSimpleUIMenuComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Show Menu** ['m', 'Out: Opened'] | Opens the menu on its start page; only needed when the toggle key is not enough. |
|  |  |
| **Hide Menu** ['m', 'Out: Closed'] | Closes the menu and restores input, cursor, HUD and screen effects. |
|  |  |
| **Toggle Menu** ['m', 'Out: Open'] | Opens the menu if closed, closes it if open. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Menu Open** ['m', 'Out: Open'] | True while the menu is showing. |
|  |  |
| **Go To Menu Page** ['m', 'In: Page'] ['m', 'Out: Found'] | Shows a page by name, opening the menu first if needed. |
|  |  |
| **Set Menu Button Text** ['m', 'In: Button Name, Text'] ['m', 'Out: Found'] | Changes the text of every button with this name; kept across layout reloads. |
|  |  |
| **Set Menu Label Text** ['m', 'In: Label Name, Text'] ['m', 'Out: Found'] | Changes the text of every label with this name, on any page; kept across layout reloads. |
|  |  |
| **Set Menu Sprite** ['m', 'In: Element Name, Sprite'] ['m', 'Out: Found'] | Changes the picture of every panel or button with this name to a sprite from the menu's atlas; kept across layout reloads. An empty sprite draws a plain box, none draws nothing. |
|  |  |
| **Set Menu Button Enabled** ['m', 'In: Button Name, Enabled'] ['m', 'Out: Found'] | Greys out or re-enables every button with this name; disabled buttons cannot be clicked or selected. |
|  |  |
| **Get Menu Field Text** ['m', 'In: Field Name'] ['m', 'Out: Text'] | What is currently typed in a menu field. |
|  |  |
| **Set Menu Field Text** ['m', 'In: Field Name, Text'] ['m', 'Out: Found'] | Fills in a menu field, for example with a suggested save name. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Menu Button Clicked** ['m', 'Pins: Button Name, Page, Text'] | Sent when a Simple UI Menu button is activated; the button's own action has already been queued. |
| **Menu Text Entered** ['m', 'Pins: Field Name, Text'] | Sent when the player finishes typing in a menu field, for a character or save name. |
| **Menu Opened** ['m', 'No pins'] | Sent after the Simple UI Menu opens. |


| Signal and pins | When it is sent |
| --- | --- |
| **Menu Closed** ['m', 'No pins'] | Sent after the Simple UI Menu closes. |
| **Menu Page Changed** ['m', 'Pins: Page'] | Sent when the Simple UI Menu shows a different page. |


### Simple UI Button
**C++:** CSimpleUIButtonComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CSimpleUIButtonComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Show Menu** ['m', 'Out: Opened'] | Shows the three-button test menu and enables its mouse input. |
|  |  |
| **Hide Menu** ['m', 'Out: Closed'] | Hides the test menu and releases its mouse input. |
|  |  |
| **Toggle Menu** ['m', 'Out: Visible'] | Toggles the test menu and returns its new visibility. |
|  |  |
| **Is Menu Visible** ['m', 'Out: Visible'] | Returns true while the menu is open. |
|  |  |
| **Set Button 1** ['m', 'In: Text, Center X, Center Y, Width, Height,'] ['m', 'Text Size'] | Sets close-button text, pixel-center position, size, and text size; negative X/Y means viewport center. |
|  |  |
| **Set Button 2** ['m', 'In: Text, Center X, Center Y, Width, Height,'] ['m', 'Text Size'] | Enables and configures button 2; its click keeps the menu open. |
|  |  |
| **Set Button 3** ['m', 'In: Text, Center X, Center Y, Width, Height,'] ['m', 'Text Size'] | Enables and configures button 3; its click keeps the menu open. |
|  |  |
| **Set Button 1 Colors** ['m', 'In: Button R, Button G, Button B, Button A,'] ['m', 'Text R, Text G, Text B, Text A'] | Sets button 1 background and text colors using RGBA values from 0 to 1. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Button 2 Colors** ['m', 'In: Button R, Button G, Button B, Button A,'] ['m', 'Text R, Text G, Text B, Text A'] | Sets button 2 background and text colors using RGBA values from 0 to 1. |
|  |  |
| **Set Button 3 Colors** ['m', 'In: Button R, Button G, Button B, Button A,'] ['m', 'Text R, Text G, Text B, Text A'] | Sets button 3 background and text colors using RGBA values from 0 to 1. |
|  |  |
| **Set Menu Input Block** ['m', 'In: Enabled, Action Map'] | Disables a player action-map group while the menu is open and restores its previous state on close. |
|  |  |
| **Set Menu Blur** ['m', 'In: Enabled, Amount, Type'] | Configures the blur automatically applied by Show Menu and restored by Hide Menu. |
|  |  |
| **Set Menu Color Look** ['m', 'In: Enabled, Luminance, Brightness,'] ['m', 'Contrast, Saturation'] | Configures the color correction automatically applied by Show Menu and restored by Hide Menu. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Button Clicked** ['m', 'Pins: Button Index, Text'] | Sent when the pointer is released over one of the three Simple UI Buttons. |
| **Menu Closed** ['m', 'No pins'] | Sent when the Simple UI Button menu closes. |


### Simple Audio
**C++:** CSimpleAudioComponent, in Components/SimpleAudio.h. Get it with GetComponent<CSimpleAudioComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Play Sound** ['m', 'In: Sound Name'] ['m', 'Out: Played'] | Plays a sound from the sounds file; a 3D sound plays at this entity and follows it. |
|  |  |
| **Play Sound At Position** ['m', 'In: Sound Name, Position'] ['m', 'Out: Played'] | Plays a sound at a point in the world (e.g. a hit point); it doesn't follow this entity. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Stop Sound** ['m', 'In: Sound Name'] ['m', 'Out: Stopped'] | Stops this entity's copies of a sound (fading out if the sound has Fade Out). |
|  |  |
| **Stop All Sounds** ['m', 'No pins'] | Stops every sound this entity is playing. |
|  |  |
| **Is Sound Playing** ['m', 'In: Sound Name'] ['m', 'Out: Playing'] | True while this entity is playing the sound. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Sound Finished** ['m', 'Pins: Sound Name'] | One of this entity's sounds played to its end; not sent for looping sounds or Stop Sound. |


### Simple HUD: sprite nodes
**Added in ed.36.** The other Simple HUD nodes are on pages 501 and 502. Same component (CSimpleHUDComponent) on the player entity.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set HUD Sprite** ['m', 'In: Element Name, Sprite'] ['m', 'Out: Found'] | Changes the picture of the layout sprite element with that name, e.g. to the held weapon's name. Empty draws a plain box, none draws nothing. Kept across layout reloads, put back on leaving game mode. Found is false when no sprite element has that name. |
|  |  |
| **Get HUD Sprite** ['m', 'In: Element Name'] ['m', 'Out: Sprite'] | The sprite that element draws right now; empty when there is no sprite element with that name. |
|  |  |


## 6.7 HUD, menus and sound: newer nodes

### Simple HUD

| Node and pins | What it does |
| --- | --- |
| **Set / Get HUD Bar Sprites** ['m', 'Index, Track Sprite, Fill Sprite'] | The pair a bar draws (chapter 2.13). Empty keeps the layout's; none draws nothing. |
| **Set / Get HUD Bar Fill Direction** ['m', 'Index, Direction'] | Right, Left, Up or Down. |
| **Set Minimap Range** ['m', 'In: Element Name, Range. Out: Found'] | Zoom of the layout's minimap: metres from centre to edge, 0 = whole map. |
| **Set Crosshair Texture** ['m', 'In: Texture, Size'] | Crosshair image. Empty: line strokes again; Size 0 keeps the size. |
| **Configure Scope Overlay** ['m', 'In: Texture, Size, Fill Outside'] | Scope image, size (0 fits the screen height), black around it. |
| **Show / Hide Scope Overlay, Is Scope Overlay** **Visible** ['m', 'Shown, Hidden, Visible'] | The full-screen scope image, apart from Show HUD and Show Crosshair. |


### Simple UI Menu: map pages

| Node and pins | What it does |
| --- | --- |
| **Set Menu Map Range** ['m', 'In: Map Name, Range. Out: Found'] | Zoom of every map element with this name; 0 shows the whole map. |
| **Set / Get Menu Map Center** ['m', 'Map Name, Position, Found'] | Pans the map so Position is in the middle. |
| **Get Menu Map Cursor** ['m', 'In: Map Name. Out: Over, Position'] | Ground point under the mouse. Over is false off the map. |


### Minimap Marker

| Node and pins | What it does |
| --- | --- |
| **Set Marker Sprite** ['m', 'In: Sprite'] | The marker's sprite in the map's atlas. |


### Voice (global)

| Node and pins | What it does |
| --- | --- |
| **Set Talk Threshold** ['m', 'In: Threshold'] | Mic level that counts as talking, 0 to 1 (default 0.05). |
| **Set Mic Loopback** ['m', 'In: On. Out: Success'] | Hear your own mic through Opus, as others would. For testing. |


