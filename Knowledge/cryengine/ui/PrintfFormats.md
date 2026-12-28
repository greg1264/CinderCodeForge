# %d, %f, %s: wrong format, garbage or crash
tags: printf, format, %d, %s, %f, crylogalways, string format, garbage number, crash in log, csharedstring
about: Match every % with its type, in logs, labels and string.Format.
status: compiled and checked with g++ 13 -Wall -Wformat (the C part)
---
| Type | Format |
|---|---|
| int, int32 | `%d` |
| uint32, EntityId | `%u` |
| float, double | `%.2f` |
| string, CSharedString | `%s` with `.c_str()` |
| bool | `%s` with `flag ? "true" : "false"` |
| uint64 | `%llu` with a cast to `unsigned long long` |

```cpp
CryLogAlways("%s has %d health, id %u", pEntity->GetName(), health, id);
CryLogAlways("%s", m_name.c_str());
```

What goes wrong:
- `%d` with a float prints 0 or nonsense. `%s` with a string object instead of c_str() crashes.
- `%s` with a null pointer crashes on some builds. Write `sz != nullptr ? sz : ""`.
- A percent sign in the text is `%%`.
- Text a person can type is never the format itself: `CryLogAlways(m_text.c_str())` is a crash waiting for a "%s".
