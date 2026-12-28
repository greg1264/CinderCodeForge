# Stop something that takes too long
tags: cancellationtoken, cancel, timeout, cancellationtokensource, operationcanceledexception, abort, stop button, linked token
about: One token for "the user stopped it" and one for "it took too long".
status: compiled and checked with .NET 10
---
```csharp
static async Task<string?> DownloadOrNullAsync(string url, CancellationToken userStop)
{
	using var limit = CancellationTokenSource.CreateLinkedTokenSource(userStop);
	limit.CancelAfter(TimeSpan.FromSeconds(1));
	try
	{
		return await DownloadAsync(url, limit.Token);
	}
	catch (OperationCanceledException) when (!userStop.IsCancellationRequested)
	{
		return null;                          // our time limit, not the user
	}
}
```

- Pass the token to **every** async call inside. One that doesn't get it runs to its end.
- A loop that only computes looks itself: `token.ThrowIfCancellationRequested();`
- A source is used up after a cancel. Make a new one for the next start.
- `catch (Exception)` before it swallows the cancel, and the Stop button does nothing.
- Dispose the source. With CancelAfter it holds a timer.
