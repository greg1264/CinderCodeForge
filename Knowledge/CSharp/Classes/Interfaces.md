# Interfaces and implementing them
tags: interface, implements, IDisposable, contract, multiple interfaces
about: A list of methods a class promises to have.
status: tested (compiled with csc /dotnet and run)
---
- An interface has no data, only method/property signatures.
- A class can implement several interfaces.
- Use interfaces to depend on "what it can do" instead of the concrete type.

```csharp
using System;

interface IDamageable
{
    int Health { get; }
    void TakeDamage(int amount);
}

class Enemy : IDamageable
{
    public int Health { get; private set; } = 100;
    public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
}

class Program
{
    static void Main()
    {
        IDamageable target = new Enemy();
        target.TakeDamage(30);
        Console.WriteLine(target.Health);
    }
}
```
