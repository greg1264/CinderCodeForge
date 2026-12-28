# Index: manual/logic-in-code/3-27_Gamepadandvoicefromcode
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/00_Overview - Bind pad keys, read the sticks and run voice chat from C++, with no graph.
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/01_GamepadAndVoiceFromCodeInDetail - Chapter 3.9 registers keys in C++ with the Input component.
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/02_OneActionSeveralKeys - BindAction adds one key each time it runs.
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/03_AnAxis - An axis only calls back while it moves.
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/04_ReadingThePadDirectly - Player Mouse Yaw, Climber, Aim Zoom and Simple UI Menu skip the action map: they are IInputEventListener and look at each SInpu...
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/05_ThePadSettingsOnSvfireComponents - Mouse Yaw is in GameTokenSchematyc/GameTokenSchematyc.h.
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/06_VoiceFromCode - Every Voice node is a function in Nodes::Voice, in Components/GlobalNodes.h, named like the node.
- manual/logic-in-code/3-27_Gamepadandvoicefromcode/07_YourOwnNetwork - Simple Voice does all the audio; your code only moves bytes: one packet per 20 ms while sending, about 60 bytes at 24 kbps.
