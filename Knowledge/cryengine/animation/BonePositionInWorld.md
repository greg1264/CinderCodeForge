# Where is this bone?
tags: bone, joint, bone position, getabsjointbyid, muzzle, hand position, foot, skeleton pose, world position of bone
about: Read the world position and rotation of a joint, for effects and hits.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
ICharacterInstance* pCharacter = m_pEntity->GetCharacter(slot);
if (pCharacter == nullptr) return false;
const int joint = pCharacter->GetIDefaultSkeleton().GetJointIDByName("Bip01 R Hand");
if (joint < 0) return false;

const QuatT& pose = pCharacter->GetISkeletonPose()->GetAbsJointByID(joint);     // in model space
const Matrix34 slotWorld = m_pEntity->GetSlotWorldTM(slot);
const Vec3 worldPos = slotWorld.TransformPoint(pose.t);
const Quat worldRot = Quat(Matrix33(slotWorld)) * pose.q;
```

- The pose is relative to the model. Forget the slot matrix and the effect sits at the world's origin.
- Look the id up once per character, not every frame: it is a text search.
- Names differ between skeletons. Make the name a property and warn once when it isn't found.
- You see last frame's pose if you ask before the animation update. For things that must stick, use an attachment.
- With a scaled entity, normalize the rotation.
