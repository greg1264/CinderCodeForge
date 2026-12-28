# 2.11 Troubleshooting: HUD
tags: troubleshooting, ui, svfire, manual, cryengine
about: HUD: Symptom, Number always shows 0, Number stuck on one value, or flickers, Label says "Health" instead of your text, Element won't hide with its slot, Reads bar, Layout changes don't show in game
status: reference (svfire manual v48)
---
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
