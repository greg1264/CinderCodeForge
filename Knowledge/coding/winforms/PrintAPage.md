# Print from a desktop app
tags: print, printdocument, printpage, graphics, page, margins, hasmorepages, printer, preview, invoice print
about: Draw a page with Graphics, across several pages, with measured heights.
status: compiled and checked with WinForms (types checked)
---
```csharp
void PrintLines()
{
	var next = 0;                                                     // where the next page starts
	using var font = new Font("Segoe UI", 10);
	using var document = new PrintDocument { DocumentName = "Report" };
	document.BeginPrint += (_, _) => next = 0;                         // a preview prints twice
	document.PrintPage += (_, e) =>
	{
		var g = e.Graphics!;
		var y = (float)e.MarginBounds.Top;
		while (next < lines.Count)
		{
			var size = g.MeasureString(lines[next], font, e.MarginBounds.Width);
			if (y + size.Height > e.MarginBounds.Bottom) break;
			g.DrawString(lines[next], font, Brushes.Black, new RectangleF(e.MarginBounds.Left, y, e.MarginBounds.Width, size.Height));
			y += size.Height;
			next++;
		}
		e.HasMorePages = next < lines.Count;
	};
	using var dialog = new PrintDialog { Document = document };
	if (dialog.ShowDialog(this) == DialogResult.OK) document.Print();
}
```

- Units are 1/100 inch, not pixels. A4 is 827 x 1169.
- Measure before you draw boxes. A header with a fixed height cuts the last line in half when the text gets longer.
- One line higher than the page never fits, and it prints empty pages for ever. Make sure `next` moves on.
- The same drawing function can fill a Bitmap for a preview or a PNG.
