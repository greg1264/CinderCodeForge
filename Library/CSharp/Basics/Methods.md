# Methods: parameters, return values, overloads, default arguments
tags: method, function, parameter, argument, return, overload, default argument, params, out, ref
about: How to write methods, pass values in and get results out.
status: tested (compiled with csc /dotnet and run)
---
- Methods live inside a class. Static methods don't need an instance.
- `out` and `ref` let you write back to the caller's variable.
- Default arguments go at the end.
- Overloads share a name but differ in parameter types.

```csharp
using System;

class MathHelper
{
    public static int Add(int a, int b = 0) => a + b;

    public static bool TryParsePositive(string text, out int value)
    {
        value = 0;
        if (!int.TryParse(text, out int n) || n < 0) return false;
        value = n;
        return true;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine(MathHelper.Add(3, 4));
        Console.WriteLine(MathHelper.Add(5));          // uses default

        if (MathHelper.TryParsePositive("12", out int n))
            Console.WriteLine(n);
    }
}
```
