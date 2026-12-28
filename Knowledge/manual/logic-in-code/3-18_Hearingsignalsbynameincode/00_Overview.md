# 3.18 Hearing signals by name in code
tags: hearing, signals, name, code, logic-in-code, svfire, manual, cryengine
about: Let a C++ component answer Send Signal By Name with no graph, the way the Door hears the raycast.
status: reference (svfire manual v48)
---
# 3.18 Hearing signals by name in code
Let a C++ component answer Send Signal By Name with no graph, the way the Door hears the raycast.

> **Quick start**
> 1. **#include "NamedSignals.h"** and derive the component from **INamedSignalListener**.
> 2. In Initialize: **NamedSignals::AddListener(this)**.
> 3. In OnShutDown and the destructor: **NamedSignals::RemoveListener(this)**.
> 4. Write **OnSignalByName**: check the name with **NamedSignals::NameInList**, then whether it is meant for you.
> 5. To send one from code: **NamedSignals::SendSignalByName**.


> **Tip**
> Adding twice is ignored, so calling AddListener from Initialize is safe even though Initialize runs again whenever a property is edited.


> **Common Mistake**
> Sending a signal into your own graph from inside OnSignalByName. Queue it and send it in Update, as the Door does.


### It works if…

**It works if…**
- OnSignalByName runs when a graph sends the name.
- Removing the entity in game mode does not crash.

*Every setting and node is on the next pages: "3.18 Hearing signals by name in code: in detail".*
