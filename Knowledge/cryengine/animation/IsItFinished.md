# Know when an animation has finished
tags: animation finished, end, done, normalized time, fifo, user token, callback, wait for animation
about: Give the clip a token, find it in the layer's queue and read how far it is.
status: from the user's own working code (Components/AnimationQueue.cpp)
---
```cpp
params.m_nUserToken = NextToken();             // your own number, when you start it

ISkeletonAnim* pSkeletonAnim = pCharacter->GetISkeletonAnim();
const int count = pSkeletonAnim->GetNumAnimsInFIFO(layer);
for (int index = 0; index < count; ++index)
{
	CAnimation& candidate = pSkeletonAnim->GetAnimFromFIFO(layer, index);
	if (candidate.HasUserToken(token) && candidate.GetAnimationId() == animId)
	{
		const float time = clamp_tpl(pSkeletonAnim->GetAnimationNormalizedTime(&candidate), 0.0f, 1.0f);
		finished = time >= 0.98f;              // the next one blends over the last few frames
	}
}
```

- Not in the queue any more after you have seen it: it ended or something replaced it. That counts as finished too.
- Accepted but never seen for 0.25 s: give up, don't wait for ever.
- A looped clip never finishes.
