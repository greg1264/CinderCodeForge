# Rename a property and keep the levels
tags: rename property, lost values, reset to default, addmember id, saved level, old level, member name, description change, compatibility
about: What identifies a property in saved levels and what may be changed freely.
status: names checked against the CRYENGINE 5.7 headers (TypeDesc.h, EnvFunction.h); written for this note, not run in a game
---
```cpp
desc.AddMember(&CDoorComponent::m_openAngle, 'angl', "Angle", "Open Angle", "How far it opens, in degrees", 90.0f);
//             member (free)                 id      name     label (free)  description (free)             default
```

| Part | Change it? |
|---|---|
| C++ member name | yes, any time |
| label, description | yes, any time |
| id `'angl'` | no |
| name `"Angle"` | no: levels save the value under it |
| type | only if the old value can still be read |
| order, new members | yes, new ones with new ids |

- Every value back to its default after an update: the name or the component's GUID was changed.
- The default only counts for components added later. Existing ones keep what they saved.
- Two members with one id: one of them gets lost. Keep ids unique within the class.
- A node pin is remembered by its id, a node by its GUID. Change those and the wires are gone.
- To retire a property leave it in and write "not used any more" in the description.
