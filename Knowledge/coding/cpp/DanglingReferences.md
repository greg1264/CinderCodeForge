# Pointers to things that are gone
tags: dangling, use after free, c_str, temporary, reference to local, stack, returned pointer, garbage text, random crash
about: The usual ways to keep a pointer to something that no longer exists.
status: compiled and checked with g++ 13 -Wall (right versions)
---
| Wrong | Why |
|---|---|
| `const char* sz = GetName().c_str();` | the text belongs to a temporary that dies at the semicolon |
| `const string& f() { string s; return s; }` | s is gone when f returns |
| `m_p = &list[3];` then `list.push_back(x);` | the list may have moved |
| `[&]` in a lambda that runs later | the locals are gone by then |
| `IEntity* m_pTarget` over several frames | somebody removed the entity |

```cpp
const string name = GetName();                    // keep the owner
Use(name.c_str());

later = [this, value]() { m_id = value; };        // copy the value, not a reference to it
```

- It "works" in the debug build and shows garbage in release. The memory just hasn't been used again yet.
- 0xDDDDDDDD in the debugger means freed memory, 0xCDCDCDCD never set, 0xCCCCCCCC an unset local.
- `this` in a lambda is a pointer too. Make sure the object lives as long as the call.
- Engine objects: keep the id and ask again each time.
