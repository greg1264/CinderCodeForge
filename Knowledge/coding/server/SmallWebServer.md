# A small web server in C#
tags: web server, minimal api, asp.net core, mapget, mappost, kestrel, api, json endpoint, rest, useurls
about: The smallest server with JSON in and out, and where it can be reached from.
status: compiled and checked with ASP.NET Core 10
---
```csharp
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:5080");            // this PC only
var app = builder.Build();

var notes = new List<Note>();
var gate = new object();

app.MapGet("/api/notes", () => { lock (gate) return Results.Json(notes.ToList()); });
app.MapPost("/api/notes", (Note note) =>
{
	if (string.IsNullOrWhiteSpace(note.Text) || note.Text.Length > 2000)
		return Results.BadRequest(new { error = "Text must have 1 to 2000 characters." });
	lock (gate) notes.Add(note);
	return Results.Ok(new { count = notes.Count });
});

app.Run();

record Note(string Text);
```

| Address | Reached from |
|---|---|
| `http://127.0.0.1:5080` | this PC |
| `http://0.0.0.0:5080` | everybody in the network |

- The project needs Sdk="Microsoft.NET.Sdk.Web".
- Requests run at the same time. Every shared list needs a lock.
- From outside "can't connect": listening on 127.0.0.1, or the Windows firewall.
- Open to the internet only behind a proxy with HTTPS, with a login, and with a limit on wrong tries.
- Answer errors as JSON with a clear text, so the page can show it.
