# Exceptions: try, catch, finally, and when to throw
tags: exception, try, catch, finally, throw, ArgumentException, InvalidOperationException, using
about: How to handle and raise errors the C# way.
status: tested (compiled with csc /dotnet and run)
---
- Catch specific exceptions, not bare `Exception` unless you rethrow or log.
- `finally` always runs (cleanup). Prefer `using` for IDisposable.
- Throw `ArgumentException` / `ArgumentNullException` for bad parameters.
- `throw;` preserves the stack; `throw ex;` does not.

```csharp
using System;

class Program
{
    static void Main()
    {
        try
        {
            int n = ParsePositive("-3");
            Console.WriteLine(n);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Bad input: " + ex.Message);
        }
    }

    static int ParsePositive(string text)
    {
        if (text is null) throw new ArgumentNullException(nameof(text));
        if (!int.TryParse(text, out int n) || n < 0)
            throw new ArgumentException("Must be a non-negative integer", nameof(text));
        return n;
    }
}
```
