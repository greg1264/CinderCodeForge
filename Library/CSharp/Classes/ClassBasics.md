# Classes: properties, constructors, and members
tags: class, property, constructor, get, set, auto-property, this, public, private, readonly, init
about: The normal shape of a C# class with properties and a constructor.
status: tested (compiled with csc /dotnet and run)
---
- Prefer auto-properties: `public string Name { get; set; }`.
- Give properties starting values where they are declared.
- Constructor sets values before the body runs. Use `: this(...)` for chaining.
- Mark one-argument constructors that shouldn't convert implicitly (rare in C#).
- `readonly` fields can only be set in the constructor.

```csharp
using System;

class Door
{
    public string Name { get; set; } = "door";
    public bool Locked { get; private set; }
    public bool Open { get; private set; }

    public Door() { }                                 // uses the defaults

    public Door(string name, bool locked = false)
    {
        Name = name;
        Locked = locked;
    }

    public bool TryOpen()
    {
        if (Locked) return false;
        Open = true;
        return true;
    }

    public void Unlock() => Locked = false;
}

class Program
{
    static void Main()
    {
        var front = new Door("front", true);
        Console.WriteLine($"{front.Name} opened? {front.TryOpen()}");
        front.Unlock();
        Console.WriteLine($"{front.Name} opened? {front.TryOpen()}");

        var plain = new Door();
        Console.WriteLine($"{plain.Name} open? {plain.Open}");
    }
}
```
