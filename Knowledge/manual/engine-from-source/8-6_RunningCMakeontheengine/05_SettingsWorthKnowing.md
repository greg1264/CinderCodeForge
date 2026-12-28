# 8.6 Running CMake on the engine: Settings worth knowing
tags: running, cmake, the, engine, engine-from-source, svfire, manual, cryengine
about: Settings worth knowing: Row, **CMAKE_TOOLCHAIN_FILE**, **CMAKE_CONFIGURATION_TYPES**, **OPTION_ENGINE**, Row, **OPTION_SANDBOX**, **OPTION_PCH,** **OPTION_UNITY_BUILD**
status: reference (svfire manual v48)
---
### Settings worth knowing

| Row | Meaning |
| --- | --- |
| **CMAKE_TOOLCHAIN_FILE** | The WindowsPC-MSVC.cmake chosen in step 5. Set once; it is kept in the cache. |
| **CMAKE_CONFIGURATION_TYPES** | Debug;Profile;Release. The configurations you can pick in Visual Studio. |
| **OPTION_ENGINE** | On. Builds the engine. (The svfire solution has it off.) |


| Row | Meaning |
| --- | --- |
| **OPTION_SANDBOX** | On. Builds Sandbox and its editor plugins. Needed to change the editor. |
| **OPTION_PCH,** **OPTION_UNITY_BUILD** | On. Faster builds. Leave them on. |
| **OPTION_RC** | On. Builds the Resource Compiler. Needs the FBX SDK in Code\SDKs. |
| **RENDERER_DX11, _DX12,** **_VULKAN** | Which renderers get built. All on by default. |
| **PLUGIN_... rows** | Engine plugins. PLUGIN_SCHEMATYC_EXPERIMENTAL is the Schematyc svfire uses; PLUGIN_SCHEMATYC (the old one) is off. |
| **UNITY_... rows** | Unity build per project. Leave on. |
| **Qt5Core_DIR and other Qt5 rows** | Must point into <engine>/Code/SDKs/Qt. If empty, the SDKs are missing (chapter 8.4). |
| **WINDOWS_SDK** | The Windows 10 SDK, C:/Program Files (x86)/Windows Kits/10. |
| **Other rows** | Leave as Crytek set them unless a chapter says otherwise. |
