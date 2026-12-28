# Editor plugin vs game plugin
tags: editor plugin, game plugin, tools menu, sandbox, cryeditorplugin, crygamemodule, when to use
about: When to make an Editor plugin (Sandbox tool) versus a game plugin (IEntityComponent / Schematyc).
status: reference
---
"Engine plugin", "Sandbox plugin", "editor tool" and "Tools menu tool" all mean an **Editor plugin** here.

| Need | Kind | Macro | Base |
|------|------|-------|------|
| Tools menu, dockable window, file conversion, Qt UI, anything that runs only in Sandbox | **Editor plugin** | `CryEditorPlugin` | `IPlugin` + `CDockableWidget` |
| Entity component, Schematyc node, gameplay, runs in game and editor | **Game project** (Game.dll) | `CryGameModule` (already in Code/CMakeLists.txt: never change it) | `IEntityComponent` |

**Editor plugin checklist**
- Lives under `Code/Sandbox/Plugins/EditorSimpleName/`
- `REGISTER_PLUGIN` + `REGISTER_VIEWPANE_FACTORY(..., "Tools", true)`
- Qt is available (`QWidget`, `QImage`, `QFileDialog`, etc.)
- See `EditorPluginSkeleton` for the real file set

**Game plugin checklist**
- Lives under the game Code folder (`Components/`), files added to the existing `Code/CMakeLists.txt` add_sources block
- `CRY_STATIC_AUTO_REGISTER_FUNCTION` at the end of the `.cpp`
- Each Schematyc function gets its own `{NEW-GUID}`
- See the component skeleton knowledge entries

A DDS → TIF/PNG converter is a file tool → **Editor plugin**, using texconv.exe.
