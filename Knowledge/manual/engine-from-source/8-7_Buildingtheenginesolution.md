# 8.7 Building the engine solution
tags: building, the, engine, solution, engine-from-source, svfire, manual, cryengine
about: Build the engine DLLs and Sandbox in Visual Studio 2019.
status: reference (svfire manual v48)
---

# 8.7 Building the engine solution
Build the engine DLLs and Sandbox in Visual Studio 2019.

> **Quick start**
> 1. Toolbar: configuration **Profile**, platform **x64**.
> 2. **Build**, **Build Solution**.
> 3. Wait. The first build can take hours.
> 4. Check the **Error List** for errors only. Warnings are normal.


> **Tip**
> Close Sandbox before building. A running Sandbox locks its DLLs and the build cannot write them.


> **Common Mistake**
> Building **Debug**. A Debug Sandbox stops on Qt asserts in the Project Browser.


### It works if…
The Output window ends with "0 failed". <engine>\bin\win_x64\Sandbox.exe exists and starts.
*Every setting and step is on the next pages: "8.7 Building the engine solution: in detail".*

## 8.7 Building the engine solution: in detail
The first build compiles the whole engine. After that, Visual Studio only rebuilds what changed, so most rebuilds take minutes.

### What Open Project shows
Visual Studio 2019 opens **CRYENGINE_Win64.sln** from solutions\win64: about 142 projects (figure 8.4). Wait until the corner message "Background tasks are still running" is gone before building.

| In Solution Explorer | What it is |
| --- | --- |
| **ALL_BUILD** | Builds every project. Same as Build Solution. |
| **ZERO_CHECK** | Re-runs CMake by itself when a CMakeLists.txt changed. Leave it alone. |
| **INSTALL** | Copies files to CMAKE_INSTALL_PREFIX in Program Files. Do not build it. |
| **CRYENGINE, CryEngine** | The engine projects: Cry3DEngine, CryAction, CryRenderD3D11 and the rest. |
| **CryPlugins** | Engine plugins such as CryDefaultEntities and CryUQS. |
| **Sandbox** | The editor and its Editor... plugins (further down the list). |


### Configurations

| Configuration | Use it? |
| --- | --- |
| **Profile** | Yes. Optimized, with the editor and all tools. This is the one to use. |
| **Debug** | No for daily work. Slow, and Sandbox stops on Qt asserts. |
| **Release** | No. Made for shipping a game: no editor, tools stripped. |


### Building one project instead of everything
After the first full build, build only what you changed: right-click the project in Solution Explorer, Build. For example Cry3DEngine for terrain and vegetation, EditorSchematyc for the graph editor. A changed CryCommon header is used everywhere: build the whole solution.

### Reading errors
- Use the **Error List**, set to Build Only, and fix the **first** error. Later ones often follow from it.
- The Output window shows which project failed.
- Hundreds of errors at once: wrong Visual Studio, or MFC and ATL missing (chapter 8.5).


