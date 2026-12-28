# 6.7 HUD, menus and sound: Simple UI Button
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: C++: CSimpleUIButtonComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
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
