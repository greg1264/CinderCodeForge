# A light made in code
tags: light, point light, srenderlight, loadlight, lamp, flicker, brightness, color, shadow, dlf_point
about: Fill an SRenderLight, load it into a slot, and change it later.
status: works like CRYENGINE 5.7's own default component (PointLightComponent.cpp); not run in a game
---
```cpp
SRenderLight light;
light.SetPosition(ZERO);                                        // relative to the slot
light.m_Flags = DLF_DEFERRED_LIGHT | DLF_POINT;
if (m_castShadows) light.m_Flags |= DLF_CASTSHADOW_MAPS;
light.SetLightColor(ColorF(1.0f, 0.8f, 0.5f) * m_brightness);   // brightness is part of the colour
light.SetSpecularMult(1.0f);
light.SetRadius(m_radius);

m_pEntity->LoadLight(GetOrMakeEntitySlotId(), &light);
```

- Any change (colour, radius) means filling the struct and calling LoadLight again on the same slot.
- Nothing to see: radius 0, brightness 0, or a colour given as 255. In daylight a lamp needs a brightness of 10 and more.
- Flicker: change the brightness only, a few times a second. Shadows that change every frame are dear.
- Off means FreeEntitySlot(). A light with brightness 0 still costs time.
- Easier: add the stock Point Light component and change its properties.
