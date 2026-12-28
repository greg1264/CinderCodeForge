# 7.2 Meshes, cameras and input: Input
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: Exposes support for inputs and action maps.
status: reference (svfire manual v48)
---
### Input
Exposes support for inputs and action maps. (not in Sandbox's Add Component list: add it in the Schematyc
editor or from code)
**C++:** Cry::DefaultComponents::CInputComponent, in <DefaultComponents/Input/InputComponent.h>.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **RegisterKeyboardAction** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the keyboard input to it. |
|  |  |
| **RegisterMouseAction** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the mouse input to it. |
|  |  |
| **RegisterXboxAction** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the Xbox input to it. |
|  |  |
| **RegisterPS4Action** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the PS4 input to it. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **On Action Pressed** ['m', 'Pins: Action Name, Value'] | A registered action was pressed (Receive Press Events). |
| **On Action Released** ['m', 'Pins: Action Name, Value'] | A registered action was released (Receive Release Events). |
| **On Action Changed** ['m', 'Pins: Action Name, Value'] | A registered action is held, or its analog value changed (Receive Hold Events). |
