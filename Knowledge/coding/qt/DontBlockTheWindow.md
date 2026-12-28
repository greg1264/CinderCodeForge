# The editor freezes while my tool works
tags: freeze, not responding, qtconcurrent, qthread, qtimer, processevents, progress, long task, background thread, qfuturewatcher, dialog freezes, working
about: Move long work off the window, or cut it into small pieces.
status: compiled and checked with Qt 5.15
---
```cpp
void Start(const QStringList& files)                  // work that must stay on the main thread (engine calls)
{
	m_files = files;
	m_next = 0;
	Step();
}

void Step()
{
	QElapsedTimer time;
	time.start();
	while (m_next < m_files.size() && time.elapsed() < 15) Handle(m_files[m_next++]);   // 15 ms at a time
	if (m_next < m_files.size()) QTimer::singleShot(0, this, [this]() { Step(); });
	else Finished();
}
```

- Most engine and editor functions may only be called on the main thread. Pure file or number work can go to QtConcurrent::run with a QFutureWatcher for the result.
- Widgets may only be touched on the main thread. From a thread send a signal; Qt brings it over.
- QApplication::processEvents() in the loop lets the user press Start again in the middle of it. The singleShot way has the same risk: switch the button off.
- Let the user cancel. Set a flag that Step() looks at.
