# Who deletes a Qt widget
tags: qt, parent, delete, deletelater, qobject, memory leak, double delete, child, qpointer, widget lifetime
about: The parent deletes its children; use deleteLater and QPointer for the rest.
status: compiled and checked with Qt 5.15
---
```cpp
auto* pLayout = new QVBoxLayout(this);          // belongs to this widget from here on
auto* pLabel = new QLabel(tr("Name"));           // no parent yet
pLayout->addWidget(pLabel);                      // now the widget is its parent

QPointer<QLabel> guarded = pLabel;               // turns into null by itself when the label is deleted
pLabel->deleteLater();                           // safe, also from inside one of its own signals
if (guarded) guarded->setText(tr("still here"));
```

- `new` without a delete is right in Qt as long as the object has a parent.
- `delete` on a widget in its own clicked handler crashes: Qt still uses it after the handler returns. deleteLater waits.
- An object on the stack with a parent is deleted twice, unless it is declared after its parent.
- Removing a widget from a layout doesn't delete it. It stays where it was, often on top of everything.
