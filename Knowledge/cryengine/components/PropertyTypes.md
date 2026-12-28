# Component properties and editor groups
tags: property, properties, addmember, editor property, reflected property, editor category, editor group, csharedstring, enum, dropdown, addconstant, geomfilename, particleeffectname
about: How to declare properties so they appear correctly in the Properties panel, and the rules the AI must not break.
status: reference
---
**Rules (do not guess):**

- Use `desc.AddMember(&Class::m_member, 'abcd', "Name", "Label", "Tooltip", default)`.
- The 4-character id (`'abcd'`) must be **unique inside the class** and must **never change** (saved levels store it).
- The member must be declared in **this** class. A member of a base or another class produces a C2248 that looks like an access error.
- Public is simplest, but inside the class's own static `ReflectType` protected and private members work too (the engine's `CPointLightComponent` reflects a protected `m_radius`). Only a **free** `ReflectType` function (for a struct or enum) needs the members public.
- Text properties use `Schematyc::CSharedString` (not `std::string`). Read with `.c_str()`.
- File properties: `Schematyc::GeomFileName` (model), `Schematyc::ParticleEffectName`. Path is in `.value`. Include `<CrySchematyc/ResourceTypes.h>`.
- Dropdown: an `enum class` + a free `ReflectType` that calls `AddConstant`. That ReflectType needs its **own** `{NEW-GUID}`.
- A new property does **not** auto-fill on entities that were already placed and saved. The user must type the value after the first build.

**Editor category / group**
```cpp
desc.SetEditorCategory("Game");          // top-level category in the component list
// Properties appear under the component; use the Label/Name strings to group them visually.
```

**Minimal example**
```cpp
enum class EDoorKind { Hinged, Sliding };

inline void ReflectType(Schematyc::CTypeDesc<EDoorKind>& desc)
{
    desc.SetGUID("{NEW-GUID}"_cry_guid);
    desc.SetLabel("Door Kind");
    desc.AddConstant(EDoorKind::Hinged, "Hinged", "Hinged");
    desc.AddConstant(EDoorKind::Sliding, "Sliding", "Sliding");
}

// inside the component ReflectType:
desc.AddMember(&CDoorComponent::m_kind, 'kind', "DoorKind", "Door Kind",
               "Hinged or Sliding", EDoorKind::Hinged);
desc.AddMember(&CDoorComponent::m_label, 'labl', "Label", "Label",
               "Shown in the editor", Schematyc::CSharedString("Door"));
```

Never invent a 4-character id that collides with another member, and never reuse a GUID for the enum ReflectType.
