# Parent and child entities
tags: parent, child, attach, attachchild, detach, detachthis, hierarchy, passenger, carry, keep transformation
about: Hang one entity on another, with or without jumping to it, and let it go again.
status: from the user's own working code (Components/VehicleDriver.cpp)
---
```cpp
// stays where it is now, moves with the parent from here on
pVehicle->AttachChild(pPassenger, SChildAttachParams(IEntity::ATTACHMENT_KEEP_TRANSFORMATION));
pPassenger->SetPos(seatOffset);               // now relative to the parent
pPassenger->SetRotation(Quat(IDENTITY));

pPassenger->DetachThis(IEntity::ATTACHMENT_KEEP_TRANSFORMATION);   // stays where it is in the world

for (int i = 0; i < pVehicle->GetChildCount(); ++i)
	if (IEntity* pChild = pVehicle->GetChild(i)) { }
```

What goes wrong:
- Without ATTACHMENT_KEEP_TRANSFORMATION the child's old world position is read as an offset, and it lands far away.
- With a parent, GetPos() and SetPos() are local. World values are GetWorldPos() and GetWorldRotation().
- A child with a rigid body keeps being moved by physics. Turn its physics off while it is attached: EnablePhysics(false).
- Before you remove the parent, detach what must stay (the driver of a vehicle that explodes).
- Looping over GetChild(i) while detaching skips every second one. Loop from the last to the first.
