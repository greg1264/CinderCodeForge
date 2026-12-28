# Qt containers: iterators and const
tags: qt, qmap, qlist, qhash, qvector, qstringlist, iterator, qmutablemapiterator, qmapiterator, qmutablelistiterator, begin, end, const, range for, compile error
about: QMutable...Iterator only takes a non-const container, and begin()/end() return an iterator, never a QList/QMap.
status: lesson (EditorSimpleMaterial agent run 2026-12-21, Qwen3.6: both mistakes in one file), checked against the engine's Qt 5.12.3
---
**1. A QMutable...Iterator needs a container it may change.**
`QMutableMapIterator` / `QMutableListIterator` / `QMutableHashIterator` take a NON-const reference. A `const QMap&`
parameter can't go in.

Wrong (does not compile)
```cpp
bool Write(const QMap<QString, STextureSlot>& textureSlots)
{
    QMutableMapIterator<QString, STextureSlot> it(textureSlots);
```

Correct: only reading, so use the read-only iterator (or a range-for)
```cpp
    QMapIterator<QString, STextureSlot> it(textureSlots);
    while (it.hasNext()) { it.next(); /* it.key(), it.value() */ }
    // or: for (const STextureSlot& slot : textureSlots) { ... }
```

**2. begin() / end() give an ITERATOR.**

Wrong (does not compile: a QList can't be made from an iterator)
```cpp
QList<QListWidgetItem*> it = selected.begin();
```

Correct
```cpp
for (QListWidgetItem* pItem : selected) { ... }      // simplest
auto it = selected.begin();                          // or this
QList<QListWidgetItem*>::iterator it2 = selected.begin();
```

- The self-check reports both as errors (rules "Qt: a QMutable...Iterator needs a non-const container" and
  "Qt: begin() / end() give an iterator, not a container").
