# async and await basics
tags: async, await, Task, Task<T>, async void, ConfigureAwait, deadlock, asynchronous
about: How to write non-blocking methods that return a Task.
status: tested (compiled with csc /dotnet and run)
---
- Mark the method `async` and return `Task` or `Task<T>`.
- `await` the call that takes time. The method resumes after it finishes.
- Never use `async void` except for event handlers (you can't await it or catch its exceptions cleanly).
- In library code prefer `ConfigureAwait(false)` if you don't need the original context.

```csharp
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string result = await FetchAsync("player-1");
        Console.WriteLine(result);
    }

    static async Task<string> FetchAsync(string id)
    {
        await Task.Delay(100);          // pretend network
        return $"data for {id}";
    }
}
```
