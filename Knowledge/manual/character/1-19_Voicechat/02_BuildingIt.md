# 1.19 Voice chat: Building it
tags: voice, chat, character, svfire, manual, cryengine
about: Simple Voice adds files (Components\SimpleVoice.cpp and .h, SimpleVoiceUdp.cpp) and the Opus 1.5.2 library in Code\ThirdParty\opus, which Code\CMakeLists.txt bu
status: reference (svfire manual v48)
---
### Building it
Simple Voice adds files (Components\SimpleVoice.cpp and .h, SimpleVoiceUdp.cpp) and the Opus 1.5.2 library in Code\ThirdParty\opus, which Code\CMakeLists.txt builds as svopus. So CMake runs before the build.

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox. |
| 2 | Unzip the Code zip into the svfire folder and say yes to replacing files. |
| 3 | Right-click Game.cryproject › Open CMake GUI. Not Generate Solution: it rewrites Code\CMakeLists.txt and drops the svopus .c files (chapter 8.8). |
| 4 | Open the project solution in Visual Studio and build Game. |
| 5 | Start Sandbox. The Voice group is in the Schematyc node list, SimpleVoice in Flow Graph's Add Node. |
