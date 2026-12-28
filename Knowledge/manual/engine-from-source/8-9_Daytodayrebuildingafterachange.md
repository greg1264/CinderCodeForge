# 8.9 Day to day: rebuilding after a change
tags: day, rebuilding, after, change, engine-from-source, svfire, manual, cryengine
about: What to do after editing engine code, and when CMake is needed.
status: reference (svfire manual v48)
---

# 8.9 Day to day: rebuilding after a change
What to do after editing engine code, and when CMake is needed.

> **Quick start**
> 1. Close Sandbox.
> 2. Only edited existing .cpp or .h files: **Build** the owning project. No CMake.
> 3. Added, removed or renamed files, or a CMakeLists.txt changed: **CMake first** (8.6), then build.
> 4. Start Sandbox. New nodes, properties and signals need the restart.


> **Tip**
> Engine change chapters in this manual list their files. The folder tells you the project: Code\CryEngine\Cry3DEngine is Cry3DEngine.


> **Common Mistake**
> Building the svfire solution after an engine change. Engine files are only in the engine solution.


### It works if…
The change shows in Sandbox after a restart.
*Every setting and step is on the next pages: "8.9 Day to day: rebuilding after a change: in detail".*

## 8.9 Day to day: rebuilding after a change: in detail

### Which project to build

| You changed | Build this |
| --- | --- |
| svfire\Code files | Game, in the svfire solution |
| Code\CryEngine\Cry3DEngine | Cry3DEngine, in the engine solution |
| Code\Sandbox\Plugins\Editor... | That Editor plugin, in the engine solution |
| Code\GameSDK or CryDefaultEntities files | That project, in the engine solution |
| RenderDll files | The renderer project in the engine solution |
| Code\CryEngine\CryCommon headers | The whole engine solution, then Game |


### When CMake has to run

| Change | CMake? |
| --- | --- |
| Edited an existing .cpp or .h | No |
| Added, removed or renamed a file | Yes: Configure, Generate, Reload All |
| Edited a CMakeLists.txt | Yes |
| New plugin or new project | Yes |


