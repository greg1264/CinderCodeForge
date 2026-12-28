# Deleted records come back after a sync
tags: sync, tombstone, deleted, merge, offline, resurrect, deleted ids, client server, conflict, two devices
about: Remember what was deleted, or the next device brings it back.
status: after the user's own working sync server
---
Phone A deletes an invoice. PC B still has it and sends its whole list. For the server that looks like a new invoice.

```csharp
void Merge(Package incoming)
{
	lock (gate)
	{
		foreach (var id in incoming.DeletedInvoiceIds)                      // 1. remember deletes for good
			if (id != 0 && !data.DeletedInvoiceIds.Contains(id)) data.DeletedInvoiceIds.Add(id);
		var dead = data.DeletedInvoiceIds.ToHashSet();
		data.Invoices.RemoveAll(x => dead.Contains(x.Id));                   // 2. carry them out

		foreach (var invoice in incoming.Invoices)                           // 3. then take over the rest
		{
			if (invoice.Id == 0 || dead.Contains(invoice.Id)) continue;
			data.Invoices.RemoveAll(x => x.Id == invoice.Id);
			data.Invoices.Add(invoice);
		}
	}
}
```

- Deletes come first, then the updates.
- What belongs to a deleted record (lines, vehicles) is removed on the server. An old client doesn't know about it.
- An empty list from a client doesn't mean "delete everything". It may be an older version that has never heard of that list.
- Who wins when two change the same record: coding/server/VersionsInASync.
