# Filling a dialog fires all its signals
tags: qsignalblocker, blocksignals, setvalue fires, loop, load settings, valuechanged, recursion, update ui, programmatic change
about: Load values into the controls without starting the "user changed it" code.
status: compiled and checked with Qt 5.15
---
```cpp
void Show(const SSettings& settings)
{
	const QSignalBlocker blockCount(m_pCount);          // until the end of the function
	const QSignalBlocker blockOn(m_pOn);
	const QSignalBlocker blockMode(m_pMode);
	m_pCount->setValue(settings.count);
	m_pOn->setChecked(settings.on);
	m_pMode->clear();
	m_pMode->addItems({ tr("Off"), tr("Slow"), tr("Fast") });
	m_pMode->setCurrentIndex(settings.mode);
	UpdatePreview();                                     // once, when everything is in
}
```

- Without the blockers the first setValue saves the half filled dialog over your settings.
- addItems on an empty combo box selects the first entry and says so. clear() says -1.
- QSignalBlocker undoes itself, also after an early return. `blockSignals(true)` gets forgotten.
- A table or list has a model with own signals. Block the widget, not the model, or the view shows old rows.
- `clicked` and QLineEdit's `textEdited` only come from the user. Often that is all you need.
