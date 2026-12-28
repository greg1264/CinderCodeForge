# HttpClient: one for the whole program
tags: httpclient, http, request, download, socket, timeout, headers, api key, get, post, leak
about: Share one HttpClient and put what changes on the request.
status: compiled and checked with .NET 10
---
```csharp
static readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(30) };

static async Task<string> PostAsync(string url, string json, string apiKey, CancellationToken token)
{
	using var request = new HttpRequestMessage(HttpMethod.Post, url);
	request.Headers.TryAddWithoutValidation("X-Api-Key", apiKey);          // on the request, not on the client
	request.Content = new StringContent(json, Encoding.UTF8, "application/json");
	using var response = await http.SendAsync(request, token);
	var text = await response.Content.ReadAsStringAsync(token);
	if (!response.IsSuccessStatusCode)
		throw new HttpRequestException($"{(int)response.StatusCode} from {url}: {text[..Math.Min(200, text.Length)]}");
	return text;
}
```

- `new HttpClient()` per call leaves sockets open for minutes. Under load the program runs out of them.
- DefaultRequestHeaders are shared by all calls at once. One user's key must not go there.
- Timeout throws TaskCanceledException, the same type as a cancel. Look at `token.IsCancellationRequested` to tell them apart.
- For a shorter limit on one call use a CancellationTokenSource with a time: coding/csharp/CancelAndTimeout.
- EnsureSuccessStatusCode throws away the text of the error. Read it first; the reason is in there.
