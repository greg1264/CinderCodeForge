# Two devices changed the same record
tags: version, conflict, last write wins, optimistic concurrency, syncversion, overwrite, 409, lost update, stale, two people, same record, edit, invoice
about: A version number per record that every client must send back.
status: after the user's own working sync server
---
```csharp
enum Outcome { Saved, Conflict }

Outcome Save(Customer incoming)
{
	lock (gate)
	{
		if (customers.TryGetValue(incoming.Id, out var stored) && incoming.Version != stored.Version)
			return Outcome.Conflict;                        // somebody else saved in between: answer 409
		incoming.Version = (stored?.Version ?? 0) + 1;       // only the server counts
		customers[incoming.Id] = incoming;
		return Outcome.Saved;
	}
}
```

- A client that forgets to send the version sends 0. Its changes are refused for ever, and it looks like "saving doesn't work on the phone". Report a refusal, don't swallow it.
- Clients that rebuild a record field by field drop fields they don't know. Let the server keep old values for fields that are missing.
- Clocks of phones and PCs differ. Never decide by the time of day.
- For notes and texts keep both versions instead of throwing one away.
