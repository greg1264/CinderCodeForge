# Editor plugin skeleton (Sandbox Tools menu)
tags: editor plugin, sandbox plugin, tools menu, cryeditorplugin, register_plugin, register_viewpane_factory, cdockablewidget, iplugin, editorsimple
about: The 7 files of an EditorSimple* Sandbox plugin (Tools menu, dockable pane), matching the app's editor plugin rules.
status: reference (from ECode/Sandbox/Plugins/EditorSimpleTexture, matches the app's editor plugin rules)
---
A tool that lives in Sandbox (Tools menu, dockable window, file conversion, Qt UI) is an **Editor plugin**, not a game plugin.

Name = the tool name with no spaces (`DdsToTiff`). Folder = `EditorSimple` + Name, in `Code/Sandbox/Plugins/`.
First line of the answer: `FOLDER: EditorSimpleName`. Always all 7 files below.

**1. CMakeLists.txt** (CMake comments use `#`, never `//`)
```cmake
# CMakeLists.txt
start_sources()
sources_platform(ALL)
add_sources("NoUberFile"
	SOURCE_GROUP "Plugin"
		"StdAfx.cpp"
		"StdAfx.h"
		"Plugin.cpp"
		"Plugin.h"
		"NamePane.cpp"
		"NamePane.h"
)
end_sources()

CryEditorPlugin(EditorSimpleName PCH "StdAfx.cpp" SOLUTION_FOLDER "Sandbox/Plugins")
```

**2. StdAfx.h**
```cpp
// StdAfx.h
#pragma once
#include <CryCore/Platform/platform.h>
#ifdef CRY_PLATFORM_WINDOWS
#include <CryCore/Platform/CryWindows.h>
#endif
#include "EditorCommon.h"
```

**3. StdAfx.cpp** (one line, never leave this file out)
```cpp
// StdAfx.cpp
#include "StdAfx.h"
```

**4. Plugin.h** (do not `#define eCryModule` or include CryModuleDefs.h; the build sets those)
```cpp
// Plugin.h
#pragma once
#include "IPlugin.h"

#if defined(EditorSimpleName_EXPORTS)
	#define NAME_PLUGIN_API DLL_EXPORT
#else
	#define NAME_PLUGIN_API DLL_IMPORT
#endif

class NAME_PLUGIN_API CNamePlugin : public IPlugin
{
public:
	int32       GetPluginVersion() override     { return 1; }
	const char* GetPluginName() override        { return "Simple Name"; }
	const char* GetPluginDescription() override { return "What it does"; }
};
```

**5. Plugin.cpp**
```cpp
// Plugin.cpp
#include "StdAfx.h"
#include "Plugin.h"
#include <CryCore/Platform/platform_impl.inl>

REGISTER_PLUGIN(CNamePlugin);
```

**6. NamePane.h** (derives from `CDockableWidget`; no `Q_OBJECT`, no slots)
```cpp
// NamePane.h
#pragma once
#include <QtViewPane.h>

class CNamePane : public CDockableWidget
{
public:
	CNamePane();
	virtual const char*                       GetPaneTitle() const override        { return "Simple Name"; }
	virtual IViewPaneClass::EDockingDirection GetDockingDirection() const override { return IViewPaneClass::DOCK_FLOAT; }
	virtual QRect                             GetPaneRect() override               { return QRect(0, 0, 800, 600); }
};
```

**7. NamePane.cpp**
```cpp
// NamePane.cpp
#include "StdAfx.h"
#include "NamePane.h"
#include <QVBoxLayout>

REGISTER_VIEWPANE_FACTORY(CNamePane, "Simple Name", "Tools", true);

CNamePane::CNamePane()
{
	auto* pLayout = new QVBoxLayout(this);
	pLayout->setContentsMargins(0, 0, 0, 0);
	// add your widgets here; anything buttons share is a MEMBER, not a local
}
```

**Rules**
- Use `CryEditorPlugin(...)`, not `CryEngineModule(...)` or `CryGameModule(...)`.
- `REGISTER_PLUGIN` in Plugin.cpp, `REGISTER_VIEWPANE_FACTORY` in the pane .cpp.
- Never `Q_OBJECT`, `slots` or `signals` (no moc step). Connect with lambdas capturing `[this]`.
- Every Qt class used gets its own `#include` (or `class QName;` in the .h).
- The full standard tool pane (pick files, queue, QProcess, log) is in the app's Editor plugins rules.
- Do not invent `ISandboxPlugin` / `SPane` / `SToolbar`. The real base is `IPlugin` + `CDockableWidget`.
