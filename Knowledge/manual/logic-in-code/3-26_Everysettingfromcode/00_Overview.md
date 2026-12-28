# 3.26 Every setting from code
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Read and change any Properties setting in C++, and have it put back when game mode ends.
status: reference (svfire manual v48)
---
# 3.26 Every setting from code
Read and change any Properties setting in C++, and have it put back when game mode ends.

> **Quick start**
> 1. Include the component's header, such as **Components/AimZoom.h**.
> 2. Get the component from its entity: **GetComponent<CAimZoomComponent>()**, and check it is not nullptr.
> 3. Change a setting with Set and its Properties name without spaces: **SetZoomFov(15.0f)**.
> 4. Read it with Get: **GetZoomFov()**.
> 5. Leave game mode. Every value you Set is back to its Properties value.


> **Tip**
> Text settings take a plain **"..."**: it turns into a Schematyc::CSharedString by itself, so **SetKeys("use")** just works.


> **Common Mistake**
> Writing the member, **pZoom->m_zoomFov = 15.0f**. It compiles, but nothing remembers the Properties value, so the change outlives the play session and can be saved into the level.


### It works if…

**It works if…**
- The Get returns the value you just Set.
- The change shows in game: a narrower zoom, a faster door.
- After leaving game mode, the Properties panel shows the original value.

*Every setting and node is on the next pages: "3.26 Every setting from code: in detail".*
