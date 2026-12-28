# Schematyc functions with input and output pins, and global nodes
tags: schematyc function, bindinput, bindoutput, input pin, output pin, return value, node inputs, node outputs, parameters, global node, module, schematyc_make_env_module, explicitentityid, entity pin, function node
about: Expose member functions with inputs/outputs, and global nodes that take an entity pin.
status: built and working in svfire (Components/Door.h + Door.cpp (svfire, built and working), trimmed)
---
- PIN NUMBERS: 0 = the return value, parameters start at 1 (even for void functions). BindOutput(0, ...) for the return value, BindInput(1, ...) for the first parameter, BindInput(2, ...) for the second.
- Each BindInput/BindOutput gets a 4-char id unique in that function.
- Parameter types: bool, int32, float, Vec3, const Schematyc::CSharedString&, enums with ReflectType, Schematyc::ExplicitEntityId.
- If you CHANGE a function's parameters or return type, give it a NEW GUID: old nodes with the old signature crash instead of showing as broken. Then right-click the project file > repair metadata.
- Global nodes (not tied to one component): register a module once with SCHEMATYC_MAKE_ENV_MODULE and free functions in its scope.

```cpp
// .h (in the class)
bool OpenDoor();                     // return value -> output pin 0
void SetDoorLocked(bool locked);     // parameter    -> input pin 1
bool IsDoorOpen() const;
```

```cpp
// .cpp: inside Register()
    {
        auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CDoorComponent::OpenDoor,
            "{NEW-GUID}"_cry_guid, "Open Door");
        pFunction->SetDescription("Opens the door. Done is false when it is Locked");
        pFunction->BindOutput(0, 'done', "Done");
        componentScope.Register(pFunction);
    }
    {
        auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CDoorComponent::SetDoorLocked,
            "{NEW-GUID}"_cry_guid, "Set Door Locked");
        pFunction->SetDescription("Locked: the raycast and Open, Close and Toggle do nothing but send Locked Door Tried. Back to the Locked property when game mode ends");
        pFunction->BindInput(1, 'lock', "Locked");
        componentScope.Register(pFunction);
    }
    {
        auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CDoorComponent::IsDoorOpen,
            "{NEW-GUID}"_cry_guid, "Is Door Open");
        pFunction->SetDescription("True when it is open or opening");
        pFunction->BindOutput(0, 'open', "Open");
        componentScope.Register(pFunction);
    }

// global node with an entity pin: Doors::Set Door Locked(Door, Locked)
namespace DoorDetail
{
constexpr CryGUID g_doorsModuleGuid = "{NEW-GUID}"_cry_guid;
bool GlobalSetDoorLocked(const Schematyc::ExplicitEntityId& door, bool locked)
{
    CDoorComponent* pDoor = Find(door);
    if (pDoor == nullptr)
    {
        return false;
    }
    pDoor->SetDoorLocked(locked);
    return true;
}
}
    registrar.RootScope().Register(SCHEMATYC_MAKE_ENV_MODULE(DoorDetail::g_doorsModuleGuid, "Doors"));
    Schematyc::CEnvRegistrationScope scope = registrar.Scope(DoorDetail::g_doorsModuleGuid);
{
    auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&DoorDetail::GlobalSetDoorLocked,
        "{NEW-GUID}"_cry_guid, "Set Door Locked");
    pFunction->BindOutput(0, 'done', "Done");
    pFunction->BindInput(1, 'door', "Door");
    pFunction->BindInput(2, 'lock', "Locked");
    scope.Register(pFunction);
}
```
