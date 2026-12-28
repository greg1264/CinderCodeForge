# A label above an object
tags: world text, label, name tag, 3d text, drawlabel, debug label, above head
about: Text that floats at a place in the level.
status: from the user's own working code (Components/Race.cpp, Components/AnimalBrain.cpp)
---
```cpp
const Vec3 above = m_pEntity->GetWorldPos() + Vec3(0.0f, 0.0f, 2.0f);
const float color[4] = { 1.0f, 1.0f, 0.4f, 1.0f };
IRenderAuxText::DrawLabelEx(above, 1.3f, color, true, true, m_label.c_str());    // fixed size, centred
IRenderAuxText::DrawLabelF(above, 1.5f, "%d%s", index, szTag);                   // with values
```

- One frame only, like all auxiliary drawing.
- It shows through walls and at any distance. Skip it beyond 30 m and when the point is behind the camera.
- Meant for debugging. Put it behind a "Debug" tick in the properties, off by default.
- Several lines at one point lie on top of each other: put "\n" in one string.
