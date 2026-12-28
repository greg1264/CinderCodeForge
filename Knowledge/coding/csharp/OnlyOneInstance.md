# Start the program only once
tags: single instance, mutex, second start, already running, one instance, double start, two servers
about: A named mutex that lives as long as the program.
status: compiled and checked with .NET 10
---
```csharp
static int Main()
{
	using var once = new Mutex(initiallyOwned: true, "MyCompany.MyServer", out var isFirst);
	if (!isFirst)
	{
		Console.Error.WriteLine("Already running.");
		return 2;
	}
	return Run();                    // the mutex is held until Main ends
}
```

- Keep it in a local variable with `using` in Main or in a static field. A mutex nobody refers to can be collected, and the second start works.
- The name counts per signed-in user. With "Global\\" in front it holds for the whole PC.
- A service and a desktop app of the same program are two sessions: use the Global name.
- A program that only counts processes by name fails when somebody renames the .exe.
