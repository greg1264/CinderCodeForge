# 7.11 C# with CryMonoBridge: Exposing C# to Schematyc
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: C# components appear in Schematyc next to the C++ ones.
status: reference (svfire manual v48)
---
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
