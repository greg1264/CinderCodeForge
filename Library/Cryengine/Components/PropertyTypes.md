# Component properties: every type (AddMember), dropdown enums, model/particle files
tags: property, properties, addmember, editor property, reflected property, enum, dropdown, addconstant, csharedstring, string property, geomfilename, model file, particleeffectname, particle, vec3 property, bool property, float property, color, colorf
about: All the property types used in svfire and how to declare them so they show in the Properties panel.
status: built and working in svfire (Components/Door.h, TimedParticle.h, BrushSpawner.h (svfire, built and working), trimmed)
---
- AddMember(&Class::m_member, 'abcd', "Name", "Label", "Tooltip", default). The 4-char id must be unique inside the class and never change (saved levels use it).
- Members used by AddMember must be PUBLIC and in THIS class's ReflectType (a member of another class gives a C2248 that looks like an access error).
- Text: Schematyc::CSharedString (not std::string). Read with .c_str().
- Files: Schematyc::GeomFileName (.cgf model), Schematyc::ParticleEffectName. The path is in .value (m_model.value.c_str()). Include <CrySchematyc/ResourceTypes.h>.
- Dropdown: an enum class + a free ReflectType with AddConstant (needs its own NEW GUID).
- A NEW property doesn't fill in on entities already placed and saved: type the value in by hand after the first build.

```cpp
#include <CrySchematyc/CoreAPI.h>
#include <CrySchematyc/ResourceTypes.h>
#include <CrySchematyc/Utils/SharedString.h>

enum class EDoorKind
{
    Hinged,
    Sliding
};

inline void ReflectType(Schematyc::CTypeDesc<EDoorKind>& desc)
{
    desc.SetGUID("{NEW-GUID}"_cry_guid);
    desc.SetLabel("Door Kind");
    desc.AddConstant(EDoorKind::Hinged, "Hinged", "Hinged");
    desc.AddConstant(EDoorKind::Sliding, "Sliding", "Sliding");
}

class CDoorComponent final : public IEntityComponent
{
public:
    static void ReflectType(Schematyc::CTypeDesc<CDoorComponent>& desc)
    {
        desc.SetGUID("{NEW-GUID}"_cry_guid);
        desc.SetEditorCategory("Game");
        desc.SetLabel("Door");
        desc.AddMember(&CDoorComponent::m_kind, 'kind', "DoorKind", "Door Kind", "Hinged swings around the hinge; Sliding moves by Slide Offset", EDoorKind::Hinged);
        desc.AddMember(&CDoorComponent::m_openAngle, 'angl', "OpenAngle", "Open Angle", "Hinged: degrees it swings open, about the up axis. Negative swings the other way", 90.0f);
        desc.AddMember(&CDoorComponent::m_hingeOffset, 'hing', "HingeOffset", "Hinge Offset", "Hinged: metres from the entity's origin to the hinge, along the door's own axes. 0 when the mesh's pivot is already on the hinge", Vec3(ZERO));
        desc.AddMember(&CDoorComponent::m_slideOffset, 'slid', "SlideOffset", "Slide Offset", "Sliding: where it moves to when open, in metres along the door's own axes, e.g. 1.2,0,0", Vec3(1.0f, 0.0f, 0.0f));
        desc.AddMember(&CDoorComponent::m_openTime, 'time', "OpenTime", "Open Time", "Seconds to open or close fully; 0 is instant", 1.0f);
        desc.AddMember(&CDoorComponent::m_startOpen, 'stop', "StartOpen", "Start Open", "Open when the game starts", false);
        desc.AddMember(&CDoorComponent::m_startLocked, 'lock', "Locked", "Locked", "Starts locked: nothing opens or closes it until Set Door Locked unlocks it", false);
        desc.AddMember(&CDoorComponent::m_raycastName, 'rnam', "RaycastName", "Raycast Name", "Name the player's Send Signal By Name uses for the raycast", Schematyc::CSharedString("raycast"));
        // files (from TimedParticle and BrushSpawner):
        // desc.AddMember(&C::m_effect, 'efx_', "Effect", "Effect", "Particle effect to play", Schematyc::ParticleEffectName());
        // desc.AddMember(&C::m_model, 'modl', "Model", "Model", "Model (.cgf)", Schematyc::GeomFileName());
    }

    EDoorKind m_kind = EDoorKind::Hinged;
    float     m_openAngle = 90.0f;
    Vec3      m_hingeOffset = Vec3(ZERO);
    Vec3      m_slideOffset = Vec3(1.0f, 0.0f, 0.0f);
    float     m_openTime = 1.0f;
    bool      m_startOpen = false;
    bool      m_startLocked = false;
    Schematyc::CSharedString m_raycastName = Schematyc::CSharedString("raycast");
};
```
