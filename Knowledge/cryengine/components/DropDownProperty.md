# A drop-down list in Properties
tags: enum, dropdown, drop-down, addconstant, choice, list, mode, property, reflecttype
about: An enum class with its own ReflectType shows as a list to pick from.
status: from the user's own working code (Components/ProximityTrigger.h)
---
```cpp
enum class EProximityShape { Box, Sphere };

inline void ReflectType(Schematyc::CTypeDesc<EProximityShape>& desc)     // a free function, next to the enum
{
	desc.SetGUID("{NEW-GUID}"_cry_guid);
	desc.SetLabel("Proximity Shape");
	desc.AddConstant(EProximityShape::Box, "Box", "Box");                // value, name in files, name on screen
	desc.AddConstant(EProximityShape::Sphere, "Sphere", "Sphere");
}

EProximityShape m_shape = EProximityShape::Box;
desc.AddMember(&CProximityTriggerComponent::m_shape, 'shap', "Shape", "Shape", "Box or sphere", EProximityShape::Box);
```

- `inline`, because it is in a header.
- Once levels use it, leave the names and the order of the old values alone and put new values at the end.
- It also works as a pin type of a node.
