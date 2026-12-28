# 1.19 Voice chat
tags: voice, chat, character, svfire, manual, cryengine
about: Players talk to each other: the mic, Opus packets, voices in 3D at a character, and a built-in UDP connection. All from global nodes in the 
status: reference (svfire manual v48)
---
# 1.19 Voice chat
Players talk to each other: the mic, Opus packets, voices in 3D at a character, and a built-in UDP connection. All from global nodes in the Voice group.

> **Quick start**
> 1. Unzip the Code zip into svfire, right-click Game.cryproject › **Open CMake GUI** (not Generate Solution), then build Game. New files, so CMake first.
> 2. In a graph that runs at start: **Voice::Set Voice Id** (a number per player, not 0), then **Voice::Set Mic** **Enabled** true.
> 3. One player: **Voice::Voice Host**, port 40400. The others: **Voice::Voice Join** with the host's IP address and the same port.
> 4. Push to talk: **Set Push To Talk** true, then a talk action wired to **Set Talk Key Down**: true on press, false on release.
> 5. Talk. **Audio::Set Group Volume** with group Voice sets everyone's volume.


> **Tip**
> Test alone first: **Set Voice Local Test** true sends your voice through the whole network path and back, no second computer needed. You hear yourself as speaker 0.


> **Common Mistake**
> Reading Voice Join's Success as connected. It only says the socket opened. **Is Voice Connected** says whether the host answered in the last 5 seconds.


### It works if…

**It works if…**
- Is Voice Connected is true on both computers.
- Get Mic Level moves when you talk.
- The other player hears you, and Is Speaker Talking is true on their side.

*Every setting and node is on the next pages: "1.19 Voice chat: in detail".*
