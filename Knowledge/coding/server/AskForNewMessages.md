# Chat without websockets: polling
tags: polling, chat, new messages, after id, revision, long polling, refresh, live update, sync, deleted messages
about: The page asks "anything after number N?", and a revision number covers edits and deletes.
status: after the user's own working chat server
---
```csharp
app.MapGet("/chat/messages", (long? after, int? rev) =>
{
	lock (gate)
	{
		var reset = (after ?? 0) <= 0 || rev != revision;               // first call, or something old changed
		var list = messages.Where(m => reset || m.Id > after).TakeLast(200).ToList();
		return Results.Json(new { rev = revision, reset, messages = list });
	}
});
```

```js
async function poll() {
  try {
    const answer = await (await fetch(`/chat/messages?after=${lastId}&rev=${rev}`)).json();
    if (answer.reset) list.replaceChildren();
    for (const m of answer.messages) { show(m); lastId = m.id; }
    rev = answer.rev;
  } catch { /* offline: try again next time */ }
  setTimeout(poll, document.hidden ? 15000 : 2000);
}
```

- Ids only count up. Never use the time: two messages can have the same one, and clocks differ.
- Editing or deleting raises `revision`, and every page loads its list afresh. Simple and always right.
- setTimeout **after** the answer, not setInterval. On a slow line the requests pile up otherwise.
- Up to a few hundred people this is less trouble than websockets.
- Show texts with textContent, never innerHTML: coding/web/ShowForeignText.
