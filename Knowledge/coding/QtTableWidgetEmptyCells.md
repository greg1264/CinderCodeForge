# Qt: QTableWidget::item() is null in an empty cell
tags: qtablewidget, qtablewidgetitem, item, setitem, table cell, empty cell, celldoubleclicked, qt table, nullptr
about: A table cell nothing was put in has NO item: item(row, col) returns nullptr, so code that only writes into an existing item silently does nothing.
status: lesson (EditorSimpleMaterial agent run, 2026-12-21: picked texture files were lost)
---
**Rule:** `QTableWidget::item(row, column)` returns `nullptr` for every cell that `setItem` never filled.
New rows from `insertRow` and the cells of `QTableWidget(rows, cols)` are empty: no items.

**Wrong** (the picked file is lost in an empty Diffuse / Bumpmap cell)
```cpp
if (QTableWidgetItem* pItem = m_pTable->item(row, column))
    pItem->setText(AssetsRelativePath(file));
```

**Correct**
```cpp
QTableWidgetItem* pItem = m_pTable->item(row, column);
if (!pItem)
{
    pItem = new QTableWidgetItem();
    m_pTable->setItem(row, column, pItem);   // the table owns it now
}
pItem->setText(AssetsRelativePath(file));
```

- When you read a cell, check for null too: `const QTableWidgetItem* p = m_pTable->item(r, c); QString text = p ? p->text() : QString();`
- Or give every cell an item when the row is made (`setItem` for each column in OnAddSlot).
- The self-check reports the wrong form as an error (rule "QTableWidget: item() is null in an empty cell").
