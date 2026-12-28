# Docked panels overlap or sit in the wrong order
tags: dock, dockstyle.fill, bringtofront, z-order, overlap, header covers list, layout, splitter, panel order
about: Why a filled panel hides behind the header, and the one line that fixes it.
status: compiled and checked with WinForms (types checked)
---
WinForms lays docked controls out from the **last** in the Controls list to the first. A Fill panel that comes last takes everything, and the header then lies on top of its first rows.

```csharp
var header = new Panel { Dock = DockStyle.Top, Height = 48 };
var buttons = new Panel { Dock = DockStyle.Bottom, Height = 52 };
var list = new Panel { Dock = DockStyle.Fill };
Controls.Add(header);
Controls.Add(buttons);
Controls.Add(list);
list.BringToFront();          // laid out last: gets what is left over
```

- It looks like a list that is scrolled down a bit: the first row is missing. That is this bug.
- Several Dock.Top panels come out in reverse order: the one added last is on top. Put the rows into one panel, or use a TableLayoutPanel.
- Give a Fill panel Padding, not Location. Docking ignores the position.
- Add controls between SuspendLayout() and ResumeLayout() when there are many.
