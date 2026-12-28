# lock and await don't mix
tags: lock, await in lock, semaphoreslim, deadlock, thread safe, race condition, shared list, collection was modified, concurrent, cs1996
about: Protect shared data with lock, and with SemaphoreSlim where something is awaited.
status: compiled and checked with .NET 10
---
```csharp
readonly object gate = new();
readonly List<string> lines = new();

public void Add(string line) { lock (gate) lines.Add(line); }
public List<string> Copy()   { lock (gate) return lines.ToList(); }     // hand out copies, never the list

readonly SemaphoreSlim saving = new(1, 1);

public async Task SaveAsync()
{
	await saving.WaitAsync();
	try { await WriteAsync(string.Join('\n', Copy())); }
	finally { saving.Release(); }
}
```

- `await` inside `lock` is error CS1996.
- Without the finally one exception locks the save for good.
- "Collection was modified": somebody changed the list while another thread walked through it. Loop over a copy.
- `task.Result` and `task.Wait()` on the UI thread hang the window. Go async all the way up.
- Don't call foreign code (events, callbacks) while you hold the lock.
