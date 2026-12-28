# Try several servers in turn
tags: fallback, retry, next address, lan or internet, failover, candidate, 405, 404, unreachable, reconnect, server url
about: Go to the next address on a dead line, but accept a real answer, also a "no".
status: compiled and checked with .NET 10
---
```csharp
static async Task<HttpResponseMessage?> SendToFirstAsync(IEnumerable<string> roots, Func<string, HttpRequestMessage> build)
{
	foreach (var root in roots)
	{
		using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(4));
		try
		{
			var response = await http.SendAsync(build(root), limit.Token);       // a NEW request each time
			if ((int)response.StatusCode is 404 or 405 or 502 or 503)              // wrong machine or dead proxy
			{
				response.Dispose();
				continue;
			}
			return response;                                                       // 200, but also 401 and 409
		}
		catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { }
	}
	return null;
}
```

- 401, 403 and 409 are answers. Asking the next server hides "wrong key" behind "can't connect".
- An HttpRequestMessage can be sent only once. Build a new one for every try.
- Test a connection with a call that needs the key. A public /health says "fine" with a wrong key.
- GET works and POST gives 405: the address leads to another program, a router page or a half set up proxy.
- Say which addresses were tried when all fail.
