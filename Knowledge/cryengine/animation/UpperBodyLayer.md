# Shoot while running: animation layers
tags: layer, upper body, additive, layer weight, blend, play on layer, partial body, wave while walking
about: Play a second animation on its own layer over the movement.
status: from the user's own working code (Components/AnimationQueue.cpp)
---
```cpp
CryCharAnimationParams params;
params.m_nLayerID = 1;                                   // 0 = whole body (walk, run)
params.m_fTransTime = 0.15f;                             // blend in, seconds
params.m_nFlags |= CA_ALLOW_ANIM_RESTART;                // the same animation again from the start
pCharacter->GetISkeletonAnim()->StartAnimation("rifle_reload_upper", params);

pCharacter->GetISkeletonAnim()->StopAnimationInLayer(1, 0.2f);     // fade out
pCharacter->GetISkeletonAnim()->SetLayerBlendWeight(1, 0.5f);      // half strength
```

- The layer alone doesn't limit it to the upper body. The animation itself must have no keys on the legs, or be exported as an additive one.
- Higher layers win over lower ones.
- A one-shot on layer 1 that ends holds or drops its last pose: stop the layer when it is finished, see cryengine/animation/IsItFinished.
- With Mannequin (the Advanced Animation component) don't use this. Its scopes own the layers.
