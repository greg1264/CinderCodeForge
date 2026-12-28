# 3.14 Animation, moves and signals from code: Signals by name from code
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: The send function lives in the NamedSignalsDetail namespace in NamedSignals.cpp, with no header, as chapter 3.7 describes.
status: reference (svfire manual v48)
---
### Signals by name from code
The send function lives in the NamedSignalsDetail namespace in NamedSignals.cpp, with no header, as chapter 3.7 describes. A small header next to it is all a component needs:

```cpp
// Components/NamedSignalsAPI.h
#pragma once
#include <CrySchematyc/CoreAPI.h>
#include <CryMath/Cry_Math.h>
#include <CrySchematyc/MathTypes.h>        // ExplicitEntityId, as in the .cpp
#include <CrySchematyc/Utils/SharedString.h>
namespace NamedSignalsDetail
{
bool SendSignalByName(const Schematyc::CSharedString& name,
                      const Schematyc::CSharedString& type,
                      int32 integer, float number,
                      const Schematyc::CSharedString& text,
                      const Schematyc::CSharedString& text2,
                      const Schematyc::CSharedString& text3,
                      const Schematyc::CSharedString& text4,
                      const Schematyc::ExplicitEntityId& entity,
                      bool flag, const Vec3& vector);
}
```

```cpp
#include "Components/NamedSignalsAPI.h"
// a new character: name, class and two stats to whoever has Objective Signal
NamedSignalsDetail::SendSignalByName("objective", "", 0, 0.0f,
    "Rogan", "elvin", "120", "80",
    Schematyc::ExplicitEntityId(INVALID_ENTITYID), false, Vec3(ZERO));
```
Sending from code is the same as sending from a node: delivery is immediate, into graphs only, and a graph that answers by sending the same name again is cut off once one chain passes 1000 sends. Do not send from inside an input callback; note it there and send in Update (chapter 3.8).
