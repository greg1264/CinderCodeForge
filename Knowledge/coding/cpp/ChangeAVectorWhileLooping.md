# Crash when removing from a vector in a loop
tags: vector, erase, iterator, invalidated, loop, remove, crash, remove_if, erase_if, push_back in loop, range for
about: Three safe ways to remove, and why push_back inside a loop crashes later.
status: compiled and checked with g++ 13
---
```cpp
// 1. remove all that match (order stays)
shots.erase(std::remove_if(shots.begin(), shots.end(), [](const Shot& s) { return s.dead; }), shots.end());

// 2. with an index, backwards
for (int i = static_cast<int>(copy.size()) - 1; i >= 0; --i)
	if (copy[i].dead) copy.erase(copy.begin() + i);

// 3. order doesn't matter: swap with the last one, fast
for (size_t i = 0; i < third.size(); )
	if (third[i].dead) { std::swap(third[i], third.back()); third.pop_back(); }
	else ++i;
```

- Never erase, push_back or insert inside `for (auto& x : list)`. The list may move in memory and the loop goes on in the old place.
- It often works by luck and crashes weeks later. In Visual Studio's debug build it says "vector iterators incompatible".
- A reference or pointer to an element dies with the next push_back. Keep an index or an id.
- Things that callbacks can change while you loop (listeners, enemies): loop over a copy.
