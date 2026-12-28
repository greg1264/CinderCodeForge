# Connect signals the safe way
tags: connect, signal, slot, lambda, qt, qoverload, overloaded signal, no matching function, disconnect, context object, valuechanged
about: Function pointers instead of SIGNAL()/SLOT(), and a context object for lambdas.
status: compiled and checked with Qt 5.15
---
```cpp
connect(pButton, &QPushButton::clicked, this, &CTool::OnApply);

connect(pSpin, QOverload<int>::of(&QSpinBox::valueChanged), this,      // there are two valueChanged in Qt 5
	[this](int value) { setWindowTitle(QString::number(value)); });

connect(pTimer, &QTimer::timeout, this, [this]() { update(); });       // the third argument is the context
```

- The compiler checks this form. The old `SIGNAL(clicked())` fails at run time with one line in the log that nobody reads.
- A lambda without the context object goes on being called after your tool was closed, and crashes on `this`.
- Capture `[this, value]`, not `[&]`: locals are gone when the signal comes.
- Connecting in a function that runs several times connects several times. One click, three calls. Connect in the constructor.
- For keeping other things from reacting while you fill in values: coding/qt/FillWithoutSignals.
