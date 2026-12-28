# 2.11 Troubleshooting
tags: troubleshooting, ui, svfire, manual, cryengine
about: Something on the HUD or a menu is wrong. Find it fast.
status: reference (svfire manual v48)
---

# 2.11 Troubleshooting
Something on the HUD or a menu is wrong. Find it fast.

> **Quick start**
> 1. Open the console. Look for **[HUD Layout]**, **[UI Menu]** and **[UI Sprite]** lines.
> 2. Saved? A * in a SimpleUI tab title or the graph name means not yet.
> 3. Check the paths: Layout File and Atlas File, from Assets, with forward slashes.
> 4. Art changed? Save it in SimpleUI's Atlas tab, then restart Sandbox.
> 5. Still stuck: find your symptom in the tables on the next pages.


> **Tip**
> A **Log** node after Set HUD Bar Value shows what is really being sent.


> **Common Mistake**
> A number that flickers between two values: two entities write the same slot. Often an old copy of a weapon left in the level.


### It works if…

**It works if…**
- The console has no warnings.

*Every setting and node is on the next pages: "2.11 Troubleshooting: in detail".*

## 2.11 Troubleshooting: in detail

### HUD

| Symptom | Cause and fix |
| --- | --- |
| Number always shows 0 | Game.dll is older than the %d fix. Rebuild the Code project. |
| Number stuck on one value, or flickers | Two senders write the same slot. Look for a duplicate entity in the level (an old copy of the weapon) and delete it. A Log node after the Set node showing two alternating numbers confirms this. |
| Label says "Health" instead of your text | Source is Label. Change it to Static. |
| Element won't hide with its slot | Its **Reads bar** doesn't match. Set it to the slot you hide. |
| Layout changes don't show in game | Save in SimpleUI (the * must go away) and check the Layout File path on Apply HUD Layout. |
| Graph changes don't take effect | Save the Schematyc file. A * next to the graph name means unsaved. |
| Bars are plain rectangles | Atlas File on Simple HUD is wrong, or there is no .dds yet: Save the atlas in SimpleUI's Atlas tab. Check the console for [UI Sprite] warnings. |
| HUD shows the wrong art after the menu update | Each component uses only its own Atlas File. Set Simple HUD's Atlas File to textures/hud/hud_atlas.xml. |
| Atlas art changes don't show in game | Save the atlas in SimpleUI's Atlas tab, then restart Sandbox. |
| Sprite shows a plain box in game | The sprite name isn't in Simple HUD's Atlas File, or Sprite is empty. The game only uses that property, never SimpleUI's Atlas XML. Set it to textures/hud/hud_atlas.xml. |
| Spare count shows the wrong slot | clip must read the same slot as ammo, with Source Maximum. |
| Sprite doesn't show at all in game | It is off screen. Offsets scale with screen height, so on a narrower window an element anchored to the far corner slides off. Select it and use Anchor to nearest corner. Sprite none also draws nothing. |
| Sprite stays when its slot is hidden | Sprites don't follow Reads bar yet (SimpleUI has no field for it). Hide it with Set HUD Sprite, Sprite none; bring it back with its sprite name. |
| Hide HUD N comes undone | A Show HUD with Index 0 (or left empty) ran later and switched every slot back on. Give it the slot it means, or remove it. |
| Set HUD Sprite changes nothing | No sprite element has that Element Name (Found is false). Check the Name in SimpleUI. |
| New sprites in hud_atlas.xml not found in game | The game reads each atlas file once per Sandbox session. Restart Sandbox. |
| SimpleUI says Atlas XML not found | The layout still holds an old full path (for example the CryHudGen exe's Desktop folder). Pick hud_atlas.xml again with ... . For Atlas image pick the .png or .dds, not the .thmb.png. |


### Menu

| Symptom | Cause and fix |
| --- | --- |
| Menu doesn't open | Layout File is wrong or the file has no pages. The console shows [UI Menu] could not load, or not opening. |
| Buttons or panel are plain boxes | Atlas File is wrong, the PNG was never imported, or the sprite name isn't in the atlas. Press F7 in the Menu Editor and check the console for [UI Sprite] warnings. |
| Tab opens two menus | The old Simple UI Button and an Input component are still toggling on Tab. Remove them from that entity. |
| The car still drives while the menu is open | The vehicle action map isn't blocked. Put it in **Second Input Action Map**. |
| Esc leaves game mode | That's Sandbox. Use Backspace to go back in the editor. |
| A button does nothing | Its action is none and nothing is connected to Menu Button Clicked, or the button is disabled. |
| Hover or press looks the same as normal | The state sprite sits on the same pixels as the normal one. Move it onto its own art in the Atlas Editor. |
| Menu edits don't show | Save in the Menu Editor. An open menu reloads the file within half a second. |
| Atlas edits don't show in the Menu Editor | Save in the Atlas Editor, or use Reload atlas (F5). |
| The editor closed during testing | A button used **quit**. Avoid quit while testing in Sandbox. |
| Set Menu Sprite or Set Menu Label Text changes nothing | No element has that name (**Found** is false). Check the Name in the Menu Editor. |
| A change lands on the wrong element, or two at once | Another element, maybe on another page, has the same name. Names are shared across pages; give slots unique names such as slot1 to slot4. |
| Typing does nothing in a field | The field has no name, or the menu isn't the selected element. Click the box, or select it and press Enter. |
| The console and Game.log show **[HUD Layout]**, **[UI Menu]** and **[UI Sprite]** messages: successful loads report what was applied, and a bad file, bad action or missing sprite is reported as a warning. |  |


