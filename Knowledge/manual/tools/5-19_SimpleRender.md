# 5.19 Simple Render
tags: simple, render, tools, svfire, manual, cryengine
about: Records how a level renders over time: frame time, draw calls, triangles, memory and GPU time per stage, in Sandbox or in the real launcher.
status: reference (svfire manual v48)
---

# 5.19 Simple Render
Records how a level renders over time: frame time, draw calls, triangles, memory and GPU time per stage, in Sandbox or in the real launcher. A Sandbox pane: Tools > Simple Render.

> **Quick start**
> 1. **Tools > Simple Render**, **Live** tab. Ctrl+G: the graph starts moving.
> 2. Tick **GPU time per render stage** to see where the GPU time goes.
> 3. Press **Record**, play, **Add marker** at spots worth a look ("entered forest"), then **Stop**.
> 4. Tick **Launcher runs record automatically** and play in the launcher for the real numbers.
> 5. **Recordings** tab: pick a run. Summary, Events, Render stages, Objects and textures.


> **Tip**
> Sandbox numbers are only a guide: the editor eats time of its own. Record in the launcher before you decide what to cut.


> **Common Mistake**
> "The Render Reader engine plugin isn't loaded": add CryRenderReader to the plugins in Game.cryproject, build CryRenderReader in the engine solution, restart Sandbox.


### It works if…

**It works if…**
- The Live graph shows frame time (orange) and draw calls (blue).
- A launcher run appears in the Recordings tab after you quit.
- Slow frames and draw call jumps are listed under Events.

*Every part is on the next page: "5.19 Simple Render: in detail".*

## 5.19 Simple Render: in detail
Two parts: the engine plugin **CryRenderReader** collects every frame (also in the launcher), the Sandbox pane **EditorSimpleRender** shows it. Recordings go to <project>/user/RenderReader, one folder per run.

| Part | What it does |
| --- | --- |
| **Live** | Last minute: FPS, frame time, draw calls, shadow draw calls, triangles, video memory, memory. Bars: GPU time per render stage over the last second. |
| **Snapshot** | Writes the list of loaded textures and objects right now. |
| **Open folder** | The folder with all recordings. |
| **Summary** | Average FPS, 1% low, worst frame, median, draw calls, slow frames. |
| **Events** | Slow frame, Draw call jump, Marker, Level loading / loaded, Gameplay start, Snapshot. |
| **Objects and textures** | Objects worst first (LOD0 triangles x copies); On screen and Batched columns. Textures biggest video memory first. |
| **Delete** | Deletes the picked recording folder (asks first). |


### Reading it
- Frame time follows draw calls: about 1 ms per 1,000 on the render thread.
- A spike with a big jump in **Shadow draw calls** = the sun shadow cache redrawing.
- A spike with draw calls unchanged = the CPU side (game code, loading), not rendering.
- No summary = the game closed or crashed before Stop. The frames are still there.

Build: new engine plugin + new Sandbox plugin (Engine_RenderReader2): CMake (Configure, Generate), reload, build CryRenderReader and EditorSimpleRender.

