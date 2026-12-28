# A dialog that fits every size and font
tags: layout, qhboxlayout, qvboxlayout, qgridlayout, stretch, setgeometry, resize, qsplitter, cut off text, high dpi, spacing
about: Use layouts and stretch, not fixed positions.
status: compiled and checked with Qt 5.15
---
```cpp
auto* pRow = new QHBoxLayout();
pRow->addWidget(new QLabel(tr("Search")));
pRow->addWidget(new QLineEdit(), 1);                     // 1 = takes the free space
pRow->addWidget(new QPushButton(tr("Go")));

auto* pSplitter = new QSplitter(Qt::Horizontal);
pSplitter->addWidget(new QListWidget());
pSplitter->addWidget(new QPlainTextEdit());
pSplitter->setStretchFactor(1, 3);

auto* pButtons = new QHBoxLayout();
pButtons->addStretch();                                   // pushes the button to the right
pButtons->addWidget(new QPushButton(tr("Close")));

auto* pMain = new QVBoxLayout(this);
pMain->addLayout(pRow);
pMain->addWidget(pSplitter, 1);
pMain->addLayout(pButtons);
```

- setGeometry and move look right on your screen, and cut texts off at 150 % scaling or in another language.
- A widget that is there but can't be seen: it was never added to a layout and sits at 0,0 with no size.
- A window has **one** main layout. A second `new QVBoxLayout(this)` is refused with a line in the log.
- Remember the splitter: `saveState()` when closing, `restoreState()` when opening.
