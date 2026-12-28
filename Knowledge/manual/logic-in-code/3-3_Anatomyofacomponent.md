# 3.3 Anatomy of a component
tags: anatomy, component, logic-in-code, svfire, manual, cryengine
about: The four parts every component has.
status: reference (svfire manual v48)
---

# 3.3 Anatomy of a component
The four parts every component has.

> **Quick start**
> 1. **ReflectType**: its GUID, label, folder, tooltip and properties.
> 2. **Initialize**: setup when it is created.
> 3. **GetEventMask** and **ProcessEvent**: the events it wants, like Update or Reset.
> 4. **Register**: adds its nodes.


> **Tip**
> Ask only for the events you need. A component that does not ask for Update costs nothing each frame.


> **Common Mistake**
> Changing a component's GUID once a level uses it is not a good idea: every entity using it loses it. If you have to, right-click the project's .cryproject file and run Generate/repair metadata.


### It works if…

**It works if…**
- It shows in the right folder with its tooltip.
- Update runs only when you asked for it.

*Every setting and node is on the next pages: "3.3 Anatomy of a component: in detail".*

## 3.3 Anatomy of a component: in detail
A component is a class deriving from IEntityComponent with four parts: a ReflectType that describes it to the engine, Initialize, an event mask with a ProcessEvent, and a Register that adds its nodes. The Named Signal Receiver is about as small as one gets; it has nothing to set up, so it leaves Initialize out:

```cpp
class CNamedSignalReceiverComponent final : public IEntityComponent
{
public:
    static void ReflectType(Schematyc::CTypeDesc<...>& desc)
    {
        desc.SetGUID("{0B07E846-...}"_cry_guid);
        desc.SetEditorCategory("Logic Utilities");
        desc.SetLabel("Named Signal Receiver");
        desc.SetDescription("Fires Named Signal Received when something is sent ...");
        desc.SetComponentFlags({ IEntityComponent::EFlags::Socket,
                                 IEntityComponent::EFlags::Attach });
        desc.AddMember(&CNamedSignalReceiverComponent::m_channel, 'chan',
                       "Channel", "Channel", "Channel names to listen on", ...);
    }
    virtual Cry::Entity::EventFlags GetEventMask() const override;
    virtual void ProcessEvent(const SEntityEvent& event) override;
    static void Register(Schematyc::IEnvRegistrar& registrar);
};
```

| Piece | What it decides |
| --- | --- |
| SetGUID | The component's identity, stored in levels: changing it orphans every entity using it. If you must, right-click the .cryproject file and run Generate/repair metadata. |
| SetLabel | The name in the Add Component list and in node names. |
| SetEditorCategory | Which folder it sits in there, for example UI Utilities or Logic Utilities. |
| SetDescription | The tooltip. Worth writing: it is the only documentation visible in the editor. |
| SetComponentFlags | Singleton allows one per entity. Socket and Attach let it be added more than once and renamed, which is what makes named gates like stamgate possible. |
| AddMember | One property in the Sandbox panel (chapter 3.4). |


### Events instead of a tick
A component is not called every frame unless it asks to be. GetEventMask returns the events it wants, and ProcessEvent handles them. Asking only for what is needed is free performance:

```cpp
Cry::Entity::EventFlags CPlayerComponent::GetEventMask() const
{
    return Cry::Entity::EEvent::BecomeLocalPlayer
         | Cry::Entity::EEvent::Update
         | Cry::Entity::EEvent::Reset;
}
```

| Event | When it arrives |
| --- | --- |
| Update | Every frame. **event.fParam[0]** is the frame time; multiply movement by it or the game runs at a different speed on a different machine. |
| Reset | Entering or leaving game mode in Sandbox. **event.nParam[0]** is non-zero when entering. This is where state is put back to how it started. |
| BecomeLocalPlayer | This entity is now the local player, so client-only setup belongs here. |
| GameplayStarted | The level is running. Anything that needs other entities to exist waits for this rather than doing it in Initialize. |


