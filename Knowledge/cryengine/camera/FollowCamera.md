# A camera that follows a vehicle
tags: camera, follow, third person, chase camera, behind, horizon, setTransformMatrix, ccameracomponent, vehicle camera
about: Behind and above, by the heading only, smoothed, on the entity's own Camera component.
status: from the user's own working code (Components/BoatDriver.cpp)
---
```cpp
const Matrix34 boatTM = m_pEntity->GetWorldTM();
Vec3 forward = boatTM.GetColumn1();
forward.z = 0.0f;                                        // heading only: waves and hills don't swing the horizon
if (forward.GetLengthSquared() > 0.0001f) m_lastFlatForward = forward.GetNormalized();

const Vec3 desiredPos = boatTM.GetTranslation() - m_lastFlatForward * m_cameraDistance + Vec3(0.0f, 0.0f, m_cameraHeight);
m_cameraPos += (desiredPos - m_cameraPos) * (1.0f - expf(-m_cameraFollowSpeed * frameTime));

const Vec3 lookDir = (boatTM.GetTranslation() + Vec3(0.0f, 0.0f, m_cameraLookHeight)) - m_cameraPos;
const Matrix34 cameraWorld = Matrix34::Create(Vec3(1.0f), Quat::CreateRotationVDir(lookDir.GetNormalized()), m_cameraPos);
// the Camera component adds its transform to the entity's: give it the pose in the entity's own space
m_pCamera->SetTransformMatrix(boatTM.GetInverted() * cameraWorld);
```

- m_pCamera = m_pEntity->GetComponent<Cry::DefaultComponents::CCameraComponent>(), with Active unticked in Properties. Activate() when he gets in, the player's own camera Activate() when he gets out.
- Snap (m_cameraPos = desiredPos) on the first frame, or it flies in from the old place.
- Straight up there is no heading: keep the last one.
- lookDir of length 0 can't be normalized: check it.
