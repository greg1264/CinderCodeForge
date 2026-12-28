# unique_ptr, shared_ptr or a plain pointer
tags: unique_ptr, shared_ptr, ownership, memory leak, make_unique, raw pointer, delete, weak_ptr, smart pointer, move
about: Say who owns an object, and use plain pointers only for looking.
status: compiled and checked with g++ 13
---
```cpp
class CPathStore
{
public:
	SPath& Add()                                                   // the store owns it
	{
		m_paths.push_back(std::make_unique<SPath>());
		return *m_paths.back();
	}
	const SPath* Find(size_t index) const                          // only looking: may be null, never delete it
	{
		return index < m_paths.size() ? m_paths[index].get() : nullptr;
	}

private:
	std::vector<std::unique_ptr<SPath>> m_paths;                    // freed with the store
};
```

| Need | Use |
|---|---|
| one owner | std::unique_ptr |
| several owners, unclear who is last | std::shared_ptr |
| look at a shared one without holding it | std::weak_ptr |
| look only, for a short time | plain pointer or reference |

- unique_ptr can't be copied, only moved: `std::move(p)`. That is the point.
- Two shared_ptr that hold each other are never freed. One of them must be a weak_ptr.
- Engine objects have own rules: entities belong to the entity system, IMaterial and IStatObj count references (_smart_ptr). Never delete those.
