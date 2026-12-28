# Load a model and give it collision from code
tags: loadgeometry, physicalize, pe_static, collision, model, cgf, slot, mesh, swap model, collider
about: Show a .cgf on the entity and make it a solid static object.
status: from the user's own working code (Components/DestroyableMesh.cpp)
---
```cpp
if (m_modelSlot < 0) m_modelSlot = GetOrMakeEntitySlotId();

if (m_pEntity->LoadGeometry(m_modelSlot, szModel) >= 0)
{
	SEntityPhysicalizeParams physParams;
	physParams.type = PE_STATIC;              // PE_NONE = no collision
	m_pEntity->Physicalize(physParams);       // from the model's own physics proxy
}
else
{
	m_pEntity->FreeSlot(m_modelSlot);
	CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Name] '%s': model '%s' did not load", m_pEntity->GetName(), szModel);
}
```

- Physicalize again after every model change, or the old collision stays.
- One owner per entity: no Static Mesh or Rigidbody component next to a component that physicalizes the entity itself.
- A model without a physics proxy loads but has no collision.
- Change model and physics from Update, never inside a hit or collision callback: set a flag there.
