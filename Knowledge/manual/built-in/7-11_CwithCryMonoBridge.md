# 7.11 C# with CryMonoBridge
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: C# components, and calls between C# and Game.dll, through the engine's CryMonoBridge plugin.
status: reference (svfire manual v48)
---

# 7.11 C# with CryMonoBridge
C# components, and calls between C# and Game.dll, through the engine's CryMonoBridge plugin.

> **Quick start**
> 1. Put .cs files anywhere under the project's Assets folder, such as Assets/Scripts. No Visual Studio build is needed.
> 2. Start Sandbox. The Console shows Initializing .NET/Mono... and then .NET/Mono Initialization done.
> 3. A C# component is a class that inherits EntityComponent, with a fixed Guid. It shows in Add Component like a C++ one.
> 4. After editing a .cs file, type mono_reload in the Console to recompile without restarting.
> 5. Game.dll and C# talk through console commands (Option A), internal calls (Option B) or a callback (Option C).


> **Tip**
> Start with console commands (Option A). They need no bridge code. Use them for events, not every-frame data, because everything travels as text.


> **Common Mistake**
> No .cs file under Assets. Then Mono never starts, and none of the C++ and C# hooks work either.


### It works if…

**It works if…**
- The Console shows .NET/Mono Initialization done.
- Spin Test is under MyGame in Add Component, and spins in game mode.

*Every setting and node is on the next pages: "7.11 C# with CryMonoBridge: in detail".*

## 7.11 C# with CryMonoBridge: in detail
CryMonoBridge is the engine's C# plugin, in the CryManaged part of the engine source. It runs Mono, and C# code reaches the engine through it automatically. Game.dll and C# talk to each other through one of three small hooks, Options A to C. This chapter is the CryMonoBridge guide of Sep 29, 2026; its code was checked against the engine's CryManaged and CryCommon source.

### How the pieces fit
**Your C# code**
Assets/*.cs components and plug-ins
**CESharp Core**
Entity, Input, Log, Engine.* wrappers
**SWIG layer**
Global.gEnv, generated from SWIG/*.i
**CryMonoBridge**
Runs Mono, registers internal calls
**Your C++ plugin (Game.dll)** Options A to C
Schematyc components, gEnv calls
gEnv
**Engine: CryCommon interfaces through gEnv**
IEntitySystem, IGameTokenSystem, IRenderer, IPhysicalWorld and the rest
*How C#, the bridge, Game.dll and the engine connect.*
Part 1 is the left column, which works on its own. Part 2 is the sideways arrow between Game.dll and C#.

### Part 1, Step 1: where C# code goes
Put your .cs files anywhere inside the project's Assets folder. The editor finds and compiles them on startup. You don't need a Visual Studio build.
1. Create a folder such as Assets/Scripts/. 2. Add a .cs file (Step 2 has one to copy). 3. Start Sandbox. The Console shows Initializing .NET/Mono... and then .NET/Mono Initialization done. 4. Compile errors appear in the Console with file and line. 5. After you edit a .cs file, type mono_reload in the Console to recompile without restarting.
**Why this works:** at startup the bridge checks the Assets folder for .cs files (MonoRuntime.cpp, HasScriptFiles). If it finds none, Mono never starts, and none of Part 2 works either.
The other route is a prebuilt C# DLL listed in the .cryproject as a plug-in of type EPluginType::Managed. The Assets route is simpler to start with.

### Part 1, Step 2: your first C# component
A C# component is a class that inherits EntityComponent. The bridge registers it with the engine automatically, and it shows in the editor's Add Component list like a C++ one. Save this as Assets/Scripts/SpinTest.cs:

```cpp
using CryEngine;
```

```cpp
namespace MyGame
{
    // Fixed GUID so saved levels keep working if you rename the class.
    // Make your own in Visual Studio: Tools > Create GUID.
    [EntityComponent(Name = "Spin Test", Category = "MyGame",
        Guid = "6C1B9A52-3E4F-4B8A-9D21-7F0E5A3C8B14")]
    public class SpinTest : EntityComponent
    {
        private float _speed = 90f;
```

```cpp
        // Shows in the Properties panel.
        [EntityProperty(EntityPropertyType.Primitive, "Degrees per second")]
        public float Speed { get { return _speed; } set { _speed = value; } }
```

```cpp
        // Runs once when game mode starts (Ctrl+G in the editor).
        protected override void OnGameplayStart()
        {
            Log.Always("SpinTest started on " + Entity.Name);
        }
```

```cpp
        // Runs every frame during gameplay.
        protected override void OnUpdate(float frameTime)
        {
            float radians = MathHelpers.DegreesToRadians(_speed * frameTime);
            Entity.Rotation = Entity.Rotation * Quaternion.CreateRotationZ(radians);
```

```cpp
            if (Input.KeyDown(KeyId.Space))
            {
                Log.Always("Space pressed");
            }
        }
    }
}
```
Like a C++ component's, the Guid is best never changed once levels use the component. If one has to change, right-click the project's .cryproject file and run Generate/repair metadata.
To test it:
1. Run mono_reload (or restart Sandbox). 2. Place any entity, click Add Component, and pick MyGame > Spin Test. 3. Press Ctrl+G. The entity spins, and the Console logs the start message.
Other hooks you can override (from EntityComponent.cs): OnInitialize, OnRemove, OnCollision, OnPrePhysicsUpdate, OnTransformChanged, OnEditorUpdate, and the area enter and leave events.
The C# in this chapter uses older syntax, because the editor's built-in compiler may not accept newer syntax.

### Part 1, Step 3: calling the engine from C#
The API comes in levels. Start with the easy wrappers and drop down a level only when something is missing.

| Level | Where it lives | Example |
| --- | --- | --- |
| Easy wrappers | CESharp/Core/ (Entity, Input, Log, Camera, Physics, Audio) | Entity.Find("Player") |
| Shortcuts to engine systems | Engine.cs | Engine.Console, Engine.Engine3D, Engine.PhysicalWorld, Engine.Timer |
| Raw engine API (SWIG) | Global.gEnv, which mirrors the C++ gEnv | Global.gEnv.pRenderer.GetIRenderAuxGeom() |
| Common calls: |  |  |
|  |  |  |
| **What C# cannot reach:** SWIG only wraps the headers listed in CryMonoBridge/SWIG/*.i. IGameTokens.h is not in that list, so game tokens have no C# API. svfire keeps its lasting values in game tokens (chapter 4.2), so reach them through a small C++ function (Option B). Do the same for anything else that is missing. |  |  |


### Exposing C# to Schematyc
C# components appear in Schematyc next to the C++ ones. Mark what you want visible:

```cpp
[EntityComponent(Name = "Door Logic", Category = "MyGame",
    Guid = "2B7E4D10-8A3C-4F61-B5E2-9C0D1F7A6E38")]
public class DoorLogic : EntityComponent
{
    // A Schematyc signal (an output pin). Declare it as a nested delegate.
    [SchematycSignal]
    public delegate void OnOpened(float angle);
```

```cpp
    // A Schematyc function node.
    [SchematycMethod]
    public void Open(float angle)
    {
        // ... do the work ...
        SendSignal<OnOpened>(angle);   // fire the signal
    }
}
```
• [SchematycSignal] on a nested delegate makes a Schematyc signal. • [SchematycMethod] on a method makes a function node. • SendSignal<T>(...) fires the signal.
This lets svfire's C++ Schematyc components and new C# ones connect in the same graph, with no bridge code at all.

### Part 2: Game.dll and C# together

| Option | How it works | Use it for |
| --- | --- | --- |
| A. Console commands | Each side registers a console command; the other runs it by name. | Events. Everything travels as text. |
| B. Internal calls | Game.dll hands Mono a list of plain C functions; C# declares matching extern methods. | C# calling C++ directly, with no text parsing, such as game tokens. |
| C. Callback | C# passes C++ a function pointer through an internal call; C++ stores it and calls it. | C++ telling C# that something happened. |


### Option A: console commands (easiest)
Each side registers a console command, and the other side runs it by name. You don't need any bridge internals. Use it for events, not every-frame data, because everything travels as text.
**C++ calls C#.** In C#, any public static method with this attribute becomes a command. The bridge scans your code for it on load.

```cpp
using CryEngine;
using CryEngine.Attributes;
```

```cpp
public static class MyCommands
{
    [ConsoleCommand("cs_hello", 0, "Handled in C#")]
    public static void Hello(params string[] args)
    {
        // args[0] is the command name, args[1] is the first argument
        Log.Always("C# got: " + (args.Length > 1 ? args[1] : "(none)"));
    }
}
```

```cpp
// Anywhere in your C++ plugin:
gEnv->pConsole->ExecuteString("cs_hello 42");
```
**C# calls C++.** Register a command in the plugin's Initialize; in svfire that is CGamePlugin::Initialize in GamePlugin.cpp (chapter 3.2):

```cpp
#include <CrySystem/IConsole.h>
#include <CrySystem/ConsoleRegistration.h>      // REGISTER_COMMAND
#include <CryGame/IGameFramework.h>
#include <CryGame/IGameTokens.h>
```

```cpp
static void CmdGtSet(IConsoleCmdArgs* pArgs)
{
    if (pArgs->GetArgCount() < 3) return;           // gt_set <token> <value>
    const float value = static_cast<float>(atof(pArgs->GetArg(2)));
    if (IGameTokenSystem* pTokens = gEnv->pGameFramework->GetIGameTokenSystem())
        pTokens->SetOrCreateToken(pArgs->GetArg(1), TFlowInputData(value));
}
```

```cpp
// in Initialize():
REGISTER_COMMAND("gt_set", CmdGtSet, VF_NULL, "gt_set <token> <value>");
```

```cpp
// From C#:
ConsoleCommand.Execute("gt_set Player.Health 75");
```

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

### Option C: C++ calls back into C# (callback)
This builds on Option B. C# passes C++ a function pointer through an internal call, C++ stores it, and C++ calls it whenever it likes. Example: C++ tells C# a weapon fired.
**Step C1.** Add to MonoHooks.cpp:

```cpp
using TOnWeaponFired = void (*)(int weaponId, float damage);
static TOnWeaponFired s_pOnWeaponFired = nullptr;
```

```cpp
static void SetOnWeaponFired(void* pCallback)
{
    // nullptr = unregister
    s_pOnWeaponFired = reinterpret_cast<TOnWeaponFired>(pCallback);
}
```

```cpp
// Call this from your C++ code, on the main thread only.
void NotifyWeaponFired(int weaponId, float damage)
{
    if (s_pOnWeaponFired != nullptr)
        s_pOnWeaponFired(weaponId, damage);
}
```
Then add one line inside RegisterFunctions:

```cpp
func(reinterpret_cast<const void*>(&SetOnWeaponFired), "SetOnWeaponFired");
```
Also declare void NotifyWeaponFired(int weaponId, float damage); in MonoHooks.h, so the rest of Game.dll can call it.
**Step C2.** In C#, add to NativeHooks:

```cpp
[MethodImpl(MethodImplOptions.InternalCall)]
extern public static void SetOnWeaponFired(IntPtr callback);
```
**Step C3.** Add a component that listens. Its file needs using System; using System.Runtime.InteropServices; and using CryEngine;.

```cpp
[EntityComponent(Name = "Weapon Listener", Category = "MyGame",
    Guid = "9A4F2C71-6D3B-4E08-8B5C-1E7D0A9F3B62")]
public class WeaponListener : EntityComponent
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void OnWeaponFiredDelegate(int weaponId, float damage);
```

```cpp
    // Must be a field. If the delegate is garbage-collected,
    // C++ crashes on the next call.
    private static OnWeaponFiredDelegate s_callback;
```

```cpp
    protected override void OnGameplayStart()
    {
        s_callback = OnWeaponFired;
        NativeHooks.SetOnWeaponFired(Marshal.GetFunctionPointerForDelegate(s_callback));
    }
```

```cpp
    protected override void OnRemove()
    {
        NativeHooks.SetOnWeaponFired(IntPtr.Zero);
        s_callback = null;
    }
```

```cpp
    private static void OnWeaponFired(int weaponId, float damage)
    {
        Log.Always("Weapon " + weaponId + " fired for " + damage);
    }
}
```
Place one entity with Weapon Listener in the level. Any C++ call to NotifyWeaponFired(1, 25.f) then logs from C#. This simple version supports one listener at a time.

### Gotchas
Most bridge problems come from Mono not running, from timing, or from a C# delegate that has been freed.

| Symptom | Cause | Fix |
| --- | --- | --- |
| No "Initializing .NET/Mono" line in the log, and Part 2 does nothing | No .cs file in Assets and no managed plug-in, so Mono never started | Add any .cs file under Assets |
| C# throws MissingMethodException or an "ECall" error | The internal call ran before C++ registered it (for example in ICryEnginePlugin.Initialize), or a namespace, class or method name doesn't match | Call it from OnGameStart, OnGameplayStart or later, and check the names letter for letter |
| Linker error: unresolved CMonoClass, CMonoMethod or CMonoDomain | Those wrapper classes live inside the bridge module and aren't exported to your plugin | From C++, use only gEnv->pMonoRuntime virtual functions plus Options A to C |
| Crash when C++ fires a callback | The delegate was garbage-collected, or it went stale after mono_reload | Keep it in a static field. After mono_reload, enter game mode again before C++ fires. |
| Crash when calling across from a worker thread | Mono calls must run on the main thread | Queue the event and fire it from your main update |
| C# component disappears from levels after renaming the class | No fixed Guid | Always set Guid in [EntityComponent] |
| UnmanagedFunctionPointer or Marshal not found | Missing using lines | Add using System; using System.Runtime.InteropServices; using CryEngine; |
| C# compile error on newer syntax such as $"..." or => members | The editor's built-in compiler may be older | Use the older syntax shown in this chapter |
| Crash inside RegisterFunctions | Plugin built with a different compiler than the engine (std::function layout differs) | Build your plugin with the same Visual Studio version as the engine (chapter 3.13) |


