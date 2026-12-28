# Define a signal with values
tags: signal, processsignal, ctypedesc, addmember, schematyc_make_env_signal, struct, payload, output pins, fire, not firing, missing node
about: The struct, its values, the registration and the send, for a graph's signal node with output pins.
status: from the user's own working code (Components/ProximityTrigger.h, Components/ProximityTrigger.cpp)
---
```cpp
struct SProximityEnteredSignal
{
	SProximityEnteredSignal() = default;     // needed
	SProximityEnteredSignal(EntityId who, int32 inside)
		: entity(static_cast<Schematyc::ExplicitEntityId>(who)), count(inside) {}

	static void ReflectType(Schematyc::CTypeDesc<SProximityEnteredSignal>& desc)
	{
		desc.SetGUID("{NEW-GUID}"_cry_guid);
		desc.SetLabel("Entered");
		desc.SetDescription("An entity came inside the trigger");
		desc.AddMember(&SProximityEnteredSignal::entity, 'enti', "Entity", "Entity", "The entity that came in", static_cast<Schematyc::ExplicitEntityId>(INVALID_ENTITYID));
		desc.AddMember(&SProximityEnteredSignal::count, 'cnt_', "Count", "Count", "How many are inside now", 0);
	}

	Schematyc::ExplicitEntityId entity = static_cast<Schematyc::ExplicitEntityId>(INVALID_ENTITYID);
	int32 count = 0;
};
```

```cpp
componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SProximityEnteredSignal));               // in the .cpp's register function
pObject->ProcessSignal(SProximityEnteredSignal(who, count), GetGUID());                    // send it
```

- Text is Schematyc::CSharedString, an entity is Schematyc::ExplicitEntityId. Never string, const char* or EntityId.
- The default value in AddMember has the member's own type: -1.0f for a float, 0 for an int32.
- Not registered = no node in the graph and no error.
