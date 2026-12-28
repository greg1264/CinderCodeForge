# 3.27 Gamepad and voice from code: The pad settings on svfire components
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: Mouse Yaw is in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### The pad settings on svfire components

| Graph | C++ |
| --- | --- |
| Set / Get Stick Look | `void CPlayerMouseYawComponent::SetStickLook(bool v);` `bool CPlayerMouseYawComponent::GetStickLook() const;` |
| Set / Get Stick Yaw Speed | `void SetStickYawSpeed(float v); float GetStickYawSpeed() const;` |
| Set / Get Stick Pitch Speed | `void SetStickPitchSpeed(float v); float GetStickPitchSpeed() const;` |
| Set / Get Stick Dead Zone | `void SetStickDeadZone(float v); float GetStickDeadZone() const;` |
| Get Right Stick X / Y | `float GetStickX() const; float GetStickY() const;` |
| Code only: Climber | `void CClimberComponent::SetKeyboardInput(bool v);` |
| Code only: Aim Zoom | `void CAimZoomComponent::SetAutomaticInput(bool v);` |
| Code only: Simple UI Menu | `void CSimpleUIMenuComponent::SetKeyboardNavigation(bool v);` `void CSimpleUIMenuComponent::SetStartTogglesMenu(bool v);` |

Mouse Yaw is in GameTokenSchematyc/GameTokenSchematyc.h. Every setter has a Get, and every Set goes back when game mode ends (chapter 3.26).
