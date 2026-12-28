# Anchored buttons land in the middle of the page
tags: anchor, resize, tabpage, wrong position, bottom right, anchor before add, maximized, stretch, layout
about: An anchor remembers a distance, so the parent needs its real size first.
status: compiled and checked with WinForms (types checked)
---
Anchor stores the gap to the edge at the moment the control is added. A new TabPage or Panel is 200 x 100 then, so "20 from the bottom" turns into nonsense when it grows.

```csharp
var page = new TabPage("Parts") { Size = new Size(1164, 712) };       // the size you designed for, FIRST
var save = new Button { Text = "Save", Bounds = new Rectangle(1034, 662, 110, 34) };
save.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
page.Controls.Add(save);

var search = new TextBox { Bounds = new Rectangle(20, 20, 1124, 26) };
search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;    // grows with the window
page.Controls.Add(search);
```

- The default is Top + Left: nothing moves when the window is maximised, and all new space is dead space.
- Without a fixed size use docking. It has no number that can be wrong: coding/winforms/DockOrder.
- Lists, text fields and previews grow. Number fields, dates and buttons keep their size.
