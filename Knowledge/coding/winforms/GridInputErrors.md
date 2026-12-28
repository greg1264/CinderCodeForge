# DataGridView shows an error dialog for a typing mistake
tags: datagridview, dataerror, invalid input, default error dialog, format exception, cell, bindinglist, edit grid, decimal cell
about: Handle DataError, bind to a BindingList, and get the last edit before saving.
status: compiled and checked with WinForms (types checked)
---
```csharp
var rows = new BindingList<Row>();
grid.AutoGenerateColumns = false;
grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Row.Quantity), HeaderText = "Qty", Width = 60 });
grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Row.Description), HeaderText = "Description",
	AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
grid.DataSource = rows;

grid.DataError += (_, e) => { e.ThrowException = false; e.Cancel = true; };      // "abc" in a number column
rows.ListChanged += (_, _) => total = rows.Sum(row => row.Quantity);

var save = new Button { Text = "Save" };
save.Click += (_, _) => { grid.EndEdit(); Save(rows); };                          // the cell still being edited
```

- Without DataError a wrong character opens a big technical dialog, and the cell can stay stuck.
- Without EndEdit the value just typed is missing from what you save.
- A List<T> as the source doesn't show rows added later. BindingList does.
- After loading data again, bind the new list. The grid otherwise edits objects nobody saves: coding/winforms/OldObjectsAfterReload.
