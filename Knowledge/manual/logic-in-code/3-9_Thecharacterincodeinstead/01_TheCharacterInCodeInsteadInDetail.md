# 3.9 The character in code instead: The character in code instead: in detail
tags: the, character, code, instead, logic-in-code, svfire, manual, cryengine
about: Section 1 drives the character from graphs.
status: reference (svfire manual v48)
---
## 3.9 The character in code instead: in detail
Section 1 drives the character from graphs. The same work can be done entirely in C++, and the Blank template's **CPlayerComponent** is where the engine expects it: it creates the camera, registers the keys, and moves the entity in its Update.

```cpp
// header
#include <DefaultComponents/Input/InputComponent.h>
#include <DefaultComponents/Cameras/CameraComponent.h>
```

```cpp
Cry::DefaultComponents::CInputComponent*  m_pInputComponent  = nullptr;
Cry::DefaultComponents::CCameraComponent* m_pCameraComponent = nullptr;
```
