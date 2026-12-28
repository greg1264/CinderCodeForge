# Look up and down without flipping over
tags: pitch, camera pitch, look up, clamp, limits, mouse y, flip, gimbal, yaw on body, first person camera
about: Yaw turns the body, pitch only the camera, and the pitch is a clamped member.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
m_pitchDegrees = clamp_tpl(m_pitchDegrees + mouseY * m_sensitivity, m_minPitch, m_maxPitch);   // e.g. -80 to 80

const Vec3 eyeOffset = m_pCamera->GetTransformMatrix().GetTranslation();       // keep the eye height
Matrix34 local;
local.SetIdentity();
local.SetRotation33(CCamera::CreateOrientationYPR(Ang3(0.0f, DEG2RAD(m_pitchDegrees), 0.0f)));
local.SetTranslation(eyeOffset);
m_pCamera->SetTransformMatrix(local);

const Matrix34 eyeWorld = m_pEntity->GetWorldTM() * m_pCamera->GetTransformMatrix();   // for aiming
```

- The camera component's transform is local to the entity. Its yaw comes from the body by itself.
- Never read the pitch back from the matrix. Past 90 degrees the angles jump; the member doesn't.
- Limits of exactly 90 make "forward" undefined. Stay at 85 or less.
- The body tilts on slopes and the view tilts along: build the body's rotation from yaw only.
