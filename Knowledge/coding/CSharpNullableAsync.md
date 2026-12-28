# C# nullable reference types and async
tags: csharp, nullable, nullable reference types, async, await, task, configureawait, null-forgiving
about: Practical nullable and async rules so the AI stops emitting unsafe C# patterns.
status: reference
---
**Nullable**
- Prefer `<Nullable>enable</Nullable>` in the csproj.
- Reference types that can be null must be declared `T?`.
- Use the null-forgiving operator `!` only when you are certain the value is not null.
- Check for null before dereferencing, or use pattern matching / `?.`.

**Async**
- Prefer `async Task` or `async Task<T>`.
- Use `async void` **only** for event handlers.
- Do not block on async code (`.Result` / `.Wait()`) on the UI thread — it can deadlock.
- In library / non-UI code you may use `ConfigureAwait(false)`. In WinForms event handlers you usually want to stay on the UI thread.

**Example**
```csharp
public async Task LoadAsync(string path)
{
    if (string.IsNullOrEmpty(path))
        return;

    try
    {
        string text = await File.ReadAllTextAsync(path);
        // safe to use text
    }
    catch (Exception ex)
    {
        // log or show; do not swallow silently in production code
        System.Diagnostics.Debug.WriteLine(ex.Message);
    }
}
```

Never emit a C# app without a `.csproj`, and never put the csproj inside a `.cs` file.
