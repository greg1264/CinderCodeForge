# Unresolved external: qt_metacall, staticMetaObject
tags: q_object, moc, lnk2001, metaobject, unresolved external, vtable, signals in class, automoc, no q_object macro
about: When Q_OBJECT is needed, and the linker error when moc didn't run.
status: compiled and checked with Qt 5.15 with CMake AUTOMOC
---
```cpp
class CPicker : public QWidget
{
	Q_OBJECT                                   // needed for own signals and slots and for tr()

public:
	explicit CPicker(QWidget* pParent = nullptr) : QWidget(pParent) {}
	void Pick(const QString& name) { emit Picked(name); }

signals:
	void Picked(const QString& name);          // only declared; moc writes the body
};
```

```cmake
set(CMAKE_AUTOMOC ON)
```

- LNK2001 with `staticMetaObject`, `qt_metacast` or your signal's name: moc didn't see the class. Is the header in the project's source list? Did CMake run after you added Q_OBJECT?
- A class with Q_OBJECT inside a .cpp needs `#include "ThisFile.moc"` at the end of it.
- CRYENGINE has own switches for this in its plugin CMakeLists (SOLUTION_FOLDER, MOC settings). Copy them from a plugin that works: cryengine/plugins/PluginCMake.
- No own signals? Then leave Q_OBJECT out and connect lambdas. One problem less.
- Templates can't have Q_OBJECT.
