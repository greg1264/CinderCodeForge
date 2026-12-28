# Qt: never name anything slots, signals or emit
tags: qt, slots, signals, emit, q_slots, q_signals, keyword, macro, variable name, qvector, qobjectdefs, compile error, editor plugin
about: Qt #defines slots, signals and emit, so a variable or function with one of those names vanishes before the compiler sees it.
status: lesson (EditorSimpleMaterial agent run 2026-12-21: QVector<SSlot> slots; in OnGenerate), checked in the engine's Qt 5.12.3 QtCore/qobjectdefs.h
---
**Rule:** `slots`, `signals` and `emit` are macros in Qt (QtCore/qobjectdefs.h, lines 92, 93 and 101 in the engine's Qt 5.12.3):

```cpp
#define slots Q_SLOTS      // Q_SLOTS is an empty annotation
#define signals Q_SIGNALS  // "public" + annotation
#define emit               // nothing at all
```

They only work in their own places: `public slots:`, `signals:` and `emit Changed(5);`. Anywhere else the word is removed or replaced.

**Wrong** (doesn't compile: the line becomes `QVector<SSlot> ;`, and `slots.append(s)` becomes `.append(s)`)
```cpp
QVector<SSlot> slots;
slots.append(s);
```

**Correct**
```cpp
QVector<SSlot> slotList;
slotList.append(s);
```

- Same for `signals` (use `signalNames`) and `emit` (use `emitCount`, `doEmit` ...).
- `foreach` is a Qt macro too: don't use it as a name. In new code use a range-for instead of `foreach (x, list)`.
- The self-check reports these names as an error (rule "Qt: slots / signals / emit are macros, not names").
