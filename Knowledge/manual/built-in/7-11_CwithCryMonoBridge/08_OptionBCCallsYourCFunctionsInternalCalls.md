# 7.11 C# with CryMonoBridge: Option B: C# calls your C++ functions (internal calls)
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: This is the mechanism the bridge itself uses for Entity, Console and Audio (NativeToManagedInterfaces/).
status: reference (svfire manual v48)
---
### Option B: C# calls your C++ functions (internal calls)
This is the mechanism the bridge itself uses for Entity, Console and Audio (NativeToManagedInterfaces/). Game.dll hands Mono a list of plain C functions. C# then declares matching extern methods and calls them directly, with no text parsing. The example exposes game tokens to C#.
**Step B1.** Add MonoHooks.h to the Code project. The interface struct is not in CryCommon, so copy it exactly as shown. The bridge calls it through its vtable.

```cpp
#pragma once
#include <functional>
#include <CryMono/IMonoRuntime.h>
```

```cpp
// Copied from CryManaged/CryMonoBridge/NativeToManagedInterfaces/
//             IMonoNativeToManagedInterface.h
// Do not reorder or change these functions.
struct IMonoNativeToManagedInterface
{
    virtual ~IMonoNativeToManagedInterface() {}
    virtual const char* GetNamespace() const { return "CryEngine.NativeInternals"; }
    virtual const char* GetClassName() const = 0;
    virtual void RegisterFunctions(
        std::function<void(const void* pMethod, const char* methodName)> func) = 0;
};
```

```cpp
void RegisterMonoHooks();
```
**Step B2.** Add MonoHooks.cpp with the functions C# may call, and name it in CMakeLists.txt like any new file (chapter 3.1):

```cpp
#include "StdAfx.h"
#include "MonoHooks.h"
#include <CryGame/IGameFramework.h>
#include <CryGame/IGameTokens.h>
```

```cpp
static void SetTokenFloat(const char* szName, float value)
{
    if (szName == nullptr) return;
    if (IGameTokenSystem* pTokens = gEnv->pGameFramework->GetIGameTokenSystem())
        pTokens->SetOrCreateToken(szName, TFlowInputData(value));
}
```

```cpp
static float GetTokenFloat(const char* szName)
{
    float value = 0.f;
    if (szName != nullptr)
        if (IGameTokenSystem* pTokens = gEnv->pGameFramework->GetIGameTokenSystem())
            pTokens->GetTokenValueAs(szName, value);
    return value;
}
```

```cpp
class CMyGameHooks final : public IMonoNativeToManagedInterface
{
    // C# must use this exact namespace + class name (Step B4).
    virtual const char* GetNamespace() const override { return "MyGame"; }
    virtual const char* GetClassName() const override { return "NativeHooks"; }
```

```cpp
    virtual void RegisterFunctions(
        std::function<void(const void*, const char*)> func) override
    {
        func(reinterpret_cast<const void*>(&SetTokenFloat), "SetTokenFloat");
        func(reinterpret_cast<const void*>(&GetTokenFloat), "GetTokenFloat");
    }
};
```

```cpp
void RegisterMonoHooks()
{
    // Mono only exists when the project has C# (Part 1, Step 1).
    if (gEnv->pMonoRuntime == nullptr
        || gEnv->pMonoRuntime->GetRootDomain() == nullptr)
        return;
```

```cpp
    CMyGameHooks hooks;
    gEnv->pMonoRuntime->RegisterNativeToManagedInterface(hooks);
}
```
**Step B3.** Call RegisterMonoHooks() at the right moment. The Mono runtime starts during ESYSTEM_EVENT_GAME_POST_INIT, so register on the event right after it. Add this case to CGamePlugin::OnSystemEvent in GamePlugin.cpp, with #include "MonoHooks.h" at the top. CGamePlugin is already a system-event listener (chapter 3.2).

```cpp
case ESYSTEM_EVENT_GAME_POST_INIT_DONE:
    RegisterMonoHooks();
    break;
```
**Step B4.** Declare and call from C#. The namespace and class name must match Step B2. Strings go across as IntPtr, because a C# string arrives in C++ as a Mono object the plugin can't read.

```cpp
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
```

```cpp
namespace MyGame
{
    internal static class NativeHooks
    {
        [MethodImpl(MethodImplOptions.InternalCall)]
        extern public static void SetTokenFloat(IntPtr name, float value);
```

```cpp
        [MethodImpl(MethodImplOptions.InternalCall)]
        extern public static float GetTokenFloat(IntPtr name);
    }
```

```cpp
    // Friendly wrapper so the rest of your C# never touches IntPtr.
    public static class GameTokens
    {
        public static void SetFloat(string name, float value)
        {
            IntPtr p = Marshal.StringToHGlobalAnsi(name);
            try { NativeHooks.SetTokenFloat(p, value); }
            finally { Marshal.FreeHGlobal(p); }
        }
```

```cpp
        public static float GetFloat(string name)
        {
            IntPtr p = Marshal.StringToHGlobalAnsi(name);
            try { return NativeHooks.GetTokenFloat(p); }
            finally { Marshal.FreeHGlobal(p); }
        }
    }
}
```
Use it from any component, for example GameTokens.SetFloat("Player.Health", 75f);.
Parameter types that cross safely are int, float, double and IntPtr (which maps to a C++ pointer). Avoid bool and string: pass int 0 or 1 instead of bool, and pass strings as above.
