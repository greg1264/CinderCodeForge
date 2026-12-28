# Variables and basic types
tags: variable, type, int, float, double, bool, char, string, var, decimal, declare, initialize, null
about: Which number/text types to use, how to declare and initialize them, and the sizes you can count on.
status: tested (compiled with csc /dotnet and run)
---
- Always give a variable a starting value. An uninitialized local holds nothing useful.
- Use `var` when the type is obvious from the right side: `var count = 5;` is `int`.
- `int` is 32-bit. Use `long` for big whole numbers, `double` for most decimals, `decimal` for money.
- `string` is a reference type. `null` means "no object".
- `bool` is true or false. No implicit conversion from numbers.

Common mistakes:
- `float f = 1/3;` is 0 because 1/3 is integer division. Write `1.0f / 3.0f` or `1d / 3`.
- Forgetting `f` on float literals: `float x = 1.5;` does not compile (it's double).

```csharp
using System;

class Program
{
    static void Main()
    {
        int count = 3;                  // whole number, 32-bit
        float speed = 2.5f;             // 'f' = float literal
        double precise = 1.0 / 3.0;     // ~15 digits
        decimal money = 19.99m;         // money, exact
        bool alive = true;
        char letter = 'A';
        string name = "player";
        long big = 9_000_000_000L;      // underscores for readability

        var n = new List<int> { 1, 2, 3 }.Count;   // var -> int

        Console.WriteLine($"{count} {speed} {precise:F5} {alive} {letter} {name} {big} {n}");
        Console.WriteLine($"sizes: int {sizeof(int)}, long {sizeof(long)}, float {sizeof(float)}, double {sizeof(double)}");
    }
}
```
