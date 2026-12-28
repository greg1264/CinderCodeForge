# Edits disappear after a reload
tags: stale reference, lost edit, reload, refresh, selected item, deserialize, same id different object, sync, changes not saved
about: After loading, open windows still hold the old objects: find them again by id.
status: after the user's own working desktop app
---
The first save works, the second one is lost. In between, the program loaded its data anew. The edit page still holds the record from before, changes that one, and the list that gets saved knows nothing of it.

```csharp
async Task ReloadAsync()
{
	var id = editing?.Id;                                             // remember WHICH, not the object
	data = await LoadAsync();
	editing = id is null ? null : data.Invoices.FirstOrDefault(x => x.Id == id);
	ShowEditor();                                                     // also when it is null: deleted elsewhere
}
```

- The same goes for the items of a ComboBox, rows of a grid, and closures in event handlers. Fill them again after each load.
- Two objects with the same id aren't equal. Compare ids, not objects.
- Keep what the user is typing: save it before the reload, or don't reload while something is being edited.
- When the record can't be found, stop with a message. Never "then create a new one": that makes silent duplicates.
