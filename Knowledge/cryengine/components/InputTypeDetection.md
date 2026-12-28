# Input type detection (controller vs keyboard)
tags: input, controller, keyboard, mouse, iinputeventlistener, last used device, is using controller
about: Controller vs keyboard/mouse already exists in svfire: Nodes::Input::IsUsingController() and the Input nodes.
status: reference
---
**svfire already has this.** Don't write a new listener: call the existing Input nodes from code
(`#include "GlobalNodes.h"`, defined at the end of `Components/InputNodes.cpp`):

```cpp
if (Nodes::Input::IsUsingController())        { /* gamepad or joystick was used last */ }
if (Nodes::Input::IsUsingKeyboardAndMouse())  { /* keyboard or mouse was used last */ }
string type = Nodes::Input::GetCurrentInputType();   // "Controller", "MouseKeyboard" or "Unknown"
```

In a graph they are **Input::Is Using Controller**, **Input::Is Using Keyboard and Mouse** and **Input::Get Current Input Type**.

How it works (for reference): `InputNodes.cpp` registers one `IInputEventListener` with `gEnv->pInput->AddEventListener(this)`
and remembers the device of the last event. The real 5.7 `EInputDeviceType` values (`CryInput/IInput.h`):
`eIDT_Keyboard`, `eIDT_Mouse`, `eIDT_Joystick`, `eIDT_EyeTracker`, `eIDT_Gamepad`, `eIDT_MotionController`, `eIDT_Unknown = 0xff`.
Controller = `eIDT_Gamepad` or `eIDT_Joystick`; keyboard and mouse = `eIDT_Keyboard` or `eIDT_Mouse`.
