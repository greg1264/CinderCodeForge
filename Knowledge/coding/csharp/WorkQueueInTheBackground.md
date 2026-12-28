# One job after another in the background
tags: queue, channel, background worker, producer consumer, jobs, convert, one at a time, task, shutdown, worker loop
about: A queue with one worker that survives failing jobs and stops cleanly.
status: compiled and checked with .NET 10
---
```csharp
sealed class JobQueue(Action<string> log)
{
	readonly Channel<Func<CancellationToken, Task>> jobs = Channel.CreateUnbounded<Func<CancellationToken, Task>>();
	readonly CancellationTokenSource stop = new();
	Task? worker;

	public void Start() => worker = Task.Run(RunAsync);
	public void Add(Func<CancellationToken, Task> job) => jobs.Writer.TryWrite(job);

	async Task RunAsync()
	{
		try
		{
			await foreach (var job in jobs.Reader.ReadAllAsync(stop.Token))
			{
				try { await job(stop.Token); }
				catch (Exception ex) when (ex is not OperationCanceledException) { log("job failed: " + ex.Message); }
			}
		}
		catch (OperationCanceledException) { }
	}

	public async Task StopAsync()
	{
		stop.Cancel();
		if (worker is not null) await worker;
	}
}
```

- Without the inner try the first failing job ends the worker. Everything after it waits for ever and nobody notices.
- Jobs in the queue are lost when the program ends. Write "still to do" to disk and add those again at the start.
- Don't put the same file in twice: a ConcurrentDictionary with the names that are waiting.
- UI programs: the job runs on another thread, see coding/WinFormsUiThread.
