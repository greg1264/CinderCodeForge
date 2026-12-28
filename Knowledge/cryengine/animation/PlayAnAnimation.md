# Play an animation from code
tags: animation, startanimationbyid, crycharanimationparams, iskeletonanim, icharacterinstance, loop, blend, layer, caf, shoot animation, attack animation
about: Start a clip by its file, looped or once, and why it must not be started again every frame.
status: from the user's own working code (Components/AnimationQueue.cpp)
---
```cpp
ICharacterInstance* pCharacter = m_pEntity->GetCharacter(slot);       // may be null: look through the slots
// find the clip by its file path
const uint32 crc = CCrc32::ComputeLowercase(szFile);
IAnimationSet* pAnimationSet = pCharacter->GetIAnimationSet();
for (int i = 0; i < pAnimationSet->GetAnimationCount(); ++i)
	if (pAnimationSet->GetFilePathCRCByAnimID(i) == crc) animId = i;

CryCharAnimationParams params;
params.m_nLayerID = 0;                         // 0 = body, 1 and up = on top of it
params.m_fPlaybackSpeed = 1.0f;
params.m_fTransTime = 0.2f;                    // blend in seconds
params.m_nFlags |= CA_LOOP_ANIMATION;          // leave out for a clip that plays once
pCharacter->GetISkeletonAnim()->StartAnimationById(animId, params);
```

What goes wrong:
- Starting it on every frame stacks restarts in the layer: it shakes on the first frame, then the engine refuses. Start only when the clip **changes**.
- The same one-shot twice (shoot, shoot) is refused: add CA_ALLOW_ANIM_RESTART.
- The Animated Mesh makes its slot at run time: slot 0 can be empty, so go through GetSlotCount().
- Not in the character's animation list (.chrparams): not found, however right the path is.

This project has it ready: **Animation Queue** (Play Base, Queue Action) and **Animation Set**.
