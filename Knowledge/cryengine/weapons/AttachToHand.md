# Put a weapon in a character's hand
tags: attach, attachment, bone, joint, hand, weapon, hold, equip, entity attachment, addbinding, clearbinding, socket, sword, character
about: Bind another entity to a bone and let go of it again without a crash.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
#include <CryAnimation/IAttachment.h>

ICharacterInstance* pCharacter = pOwner->GetCharacter(slot);     // try all slots up to GetSlotCount()
if (pCharacter == nullptr || pCharacter->GetIDefaultSkeleton().GetJointIDByName(szJoint) < 0) return false;

IAttachmentManager* pManager = pCharacter->GetIAttachmentManager();
IAttachment* pAttachment = pManager->CreateAttachment(szAttachmentName, CA_BONE, szJoint);
if (pAttachment == nullptr) return false;
pAttachment->AlignJointAttachment();

CEntityAttachment* pBinding = new CEntityAttachment();            // the engine owns it from AddBinding on
pBinding->SetEntityId(m_pEntity->GetId());
pBinding->SetScale(m_pEntity->GetScale());
pAttachment->AddBinding(pBinding);

QuatT offset = QuatT::CreateRotationXYZ(Ang3(DEG2RAD(m_rotationOffsetDegrees)));
offset.t = m_positionOffset;
pAttachment->SetAttRelativeDefault(offset);
pAttachment->UpdateAttModelRelative();
```

What goes wrong:
- Letting go is `pAttachment->ClearBinding()` only. Removing the attachment in the same frame trips an engine check, because the unbinding is queued until later in the frame. Remove the empty one the next time you attach.
- Not from the destructor and not when either entity `IsGarbage()`: ClearBinding looks the entity up again and finds null.
- The mesh may be in any slot; slot 0 can be a static mesh.
- The attachment name must be unique per attach, or CreateAttachment finds the old one.
- The gun keeps its physics in the hand and pushes its owner: see cryengine/physics/IgnoreOnePair.
