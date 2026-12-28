# Schematyc function GUID rules
tags: schematyc, guid, schmatyc_make_env_function, new guid, unique guid, two functions, cry_guid, env function
about: Every SCHEMATYC_MAKE_ENV_FUNCTION and every component type must have its own fresh GUID. Sharing a GUID is a hard error.
status: reference
---
**Rule: cannot have two functions (or two components) with the same GUID.**

- Each call to `SCHEMATYC_MAKE_ENV_FUNCTION` needs its own `{NEW-GUID}` (or a real unique GUID).
- The component’s `ReflectType` also gets its own GUID.
- Never copy a GUID from another component, another function, or from the engine source.
- The app replaces `{NEW-GUID}` with a fresh GUID when it saves or opens the answer.

Wrong (two nodes share a GUID):
```cpp
SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::DoA, "{SAME-GUID}"_cry_guid, "DoA");
SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::DoB, "{SAME-GUID}"_cry_guid, "DoB");  // broken
```

Right:
```cpp
SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::DoA, "{NEW-GUID}"_cry_guid, "DoA");
SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::DoB, "{NEW-GUID}"_cry_guid, "DoB");
```

`CRY_STATIC_AUTO_REGISTER_FUNCTION` must be the last line of the `.cpp`, never in the header.
