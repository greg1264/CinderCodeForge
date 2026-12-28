# Index: manual/logic-in-code/3-25_Climbingfromcode
- manual/logic-in-code/3-25_Climbingfromcode/00_Overview - The same climbing in C++: grab, move, let go, change settings, and hear every signal.
- manual/logic-in-code/3-25_Climbingfromcode/01_ClimbingFromCodeInDetail - Every graph piece of chapter 1.17 has a C++ call, on CClimberComponent or CClimbPointComponent in Components/Climb.h.
- manual/logic-in-code/3-25_Climbingfromcode/02_CodeOnlyNoNode - These are public, so C++ can call them, but no node runs them.
- manual/logic-in-code/3-25_Climbingfromcode/03_GrabbingAndMoving - Get the Climber from the player.
- manual/logic-in-code/3-25_Climbingfromcode/04_HearingTheSignals - Each signal goes to the climber's graph first, then to the listeners: every one added with no entity, or with this climber.
- manual/logic-in-code/3-25_Climbingfromcode/05_ClimbPointsFromCode - Climb Points from code (3.25 Climbing from code)
- manual/logic-in-code/3-25_Climbingfromcode/06_SettingsInPlay - Each setting has a Set and a Get node, and the same pair in C++.
- manual/logic-in-code/3-25_Climbingfromcode/07_WhatHappensUnderneath - What happens underneath: Part, Finding, Auto grab, Physics, Input, Pull up, Signals
