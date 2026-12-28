# Angles in degrees for people, radians for code
tags: cangle, angle property, degrees, radians, _degrees, todegrees, toradians, field of view property
about: Use CAngle, or a float with "degrees" in its label.
status: works like CRYENGINE 5.7's own default component (CameraComponent.h, PointConstraint.h); not run in a game
---
```cpp
#include <CrySchematyc/MathTypes.h>

CryTransform::CAngle m_fieldOfView = 60.0_degrees;

desc.AddMember(&CScopeComponent::m_fieldOfView, 'fov', "FieldOfView", "Field of View", nullptr, 60.0_degrees);

const float radians = m_fieldOfView.ToRadians();
const float degrees = m_fieldOfView.ToDegrees();
```

- Sandbox shows degrees, the code gets what it asks for. No DEG2RAD forgotten, none done twice.
- A plain float is fine too: name it `m_turnSpeedDegrees` and convert where it is used.
- Mixed up? The door opens 5000 degrees or almost nothing. 57.3 is the factor to look for.
- CryTransform::CRotation and CTransform do the same for full rotations and transforms on node pins.
