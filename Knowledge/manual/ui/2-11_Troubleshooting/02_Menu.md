# 2.11 Troubleshooting: Menu
tags: troubleshooting, ui, svfire, manual, cryengine
about: Menu: Symptom, Menu doesn't open, Buttons or panel are plain boxes, Tab opens two menus, Second Input Action Map, Esc leaves game mode, A button does nothing
status: reference (svfire manual v48)
---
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
