# Start a program and read its output
tags: process, processstartinfo, ffmpeg, redirect output, hang, exit code, arguments, command line, waitforexit, deadlock, console window
about: Run a tool without a hang, with safe arguments and a time limit.
status: compiled and checked with .NET 10
---
```csharp
static async Task<(int Code, string Output, string Errors)> RunAsync(string exe, string[] arguments, TimeSpan limit, CancellationToken token = default)
{
	var info = new ProcessStartInfo(exe)
	{
		UseShellExecute = false, CreateNoWindow = true,
		RedirectStandardOutput = true, RedirectStandardError = true
	};
	foreach (var argument in arguments) info.ArgumentList.Add(argument);        // quotes and spaces are handled

	using var process = Process.Start(info) ?? throw new InvalidOperationException("could not start " + exe);
	var output = process.StandardOutput.ReadToEndAsync();                          // both at the same time
	var errors = process.StandardError.ReadToEndAsync();

	using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
	stop.CancelAfter(limit);
	try { await process.WaitForExitAsync(stop.Token); }
	catch (OperationCanceledException)
	{
		try { process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
		throw new TimeoutException($"{Path.GetFileName(exe)} was stopped");
	}
	return (process.ExitCode, await output, await errors);
}
```

- Reading only one of the two streams hangs: the other one fills up (4 KB are enough) and the program waits for ever.
- One Arguments string built from a file name breaks on spaces and lets a name add its own options. ArgumentList doesn't.
- Many tools write progress to the error stream. Errors aren't empty although all is well; trust the exit code.
- A long job that must not slow the PC down: `process.PriorityClass = ProcessPriorityClass.BelowNormal;`
