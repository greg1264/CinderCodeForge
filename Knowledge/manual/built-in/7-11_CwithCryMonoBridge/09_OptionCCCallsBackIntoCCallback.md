# 7.11 C# with CryMonoBridge: Option C: C++ calls back into C# (callback)
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: This builds on Option B.
status: reference (svfire manual v48)
---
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
