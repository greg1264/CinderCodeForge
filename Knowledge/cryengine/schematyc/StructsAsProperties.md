# Group properties in a struct
tags: struct property, group, nested, reflecttype struct, property group, operator==, collapse, foldout
about: A foldout group in the property grid, made from a small struct.
status: works like CRYENGINE 5.7's own default component (PointLightComponent.h); not run in a game
---
```cpp
struct SBlinkSettings
{
	inline bool operator==(const SBlinkSettings& rhs) const { return m_on == rhs.m_on && m_seconds == rhs.m_seconds; }

	bool m_on = false;
	float m_seconds = 0.5f;
};

static void ReflectType(Schematyc::CTypeDesc<SBlinkSettings>& desc)
{
	desc.SetGUID("{NEW-GUID}"_cry_guid);
	desc.SetLabel("Blink");
	desc.AddMember(&SBlinkSettings::m_on, 'on', "On", "Blink", nullptr, false);
	desc.AddMember(&SBlinkSettings::m_seconds, 'secs', "Seconds", "Seconds", "On and off time", 0.5f);
}

desc.AddMember(&CLampComponent::m_blink, 'blin', "Blink", "Blink", nullptr, SBlinkSettings());
```

- operator== is required: the engine compares against the default. A missing one gives a long template error.
- Compare **all** members in it. One left out and a change to it isn't saved.
- The struct needs its own GUID and must be reflected before the component that uses it.
- The free function goes in the same namespace as the struct, or the compiler doesn't find it.
