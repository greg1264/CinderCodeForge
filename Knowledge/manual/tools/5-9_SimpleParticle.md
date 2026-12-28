# 5.9 Simple Particle
tags: simple, particle, tools, svfire, manual, cryengine
about: Open, edit and create particle effects in plain words, with a live preview.
status: reference (svfire manual v48)
---

# 5.9 Simple Particle
Open, edit and create particle effects in plain words, with a live preview.

> **Quick start**
> 1. **Tools > Simple Particle**. Pick an effect in **Project effects**, or **File > New effect...** (Ctrl+N).
> 2. Pick a component on the left: flame, glow, light...
> 3. Change values in the **Simple** tab. The preview on the right follows.
> 4. Ctrl+S to save.
> 5. A new effect? Run CryMetaGen on the particles folder.


> **Tip**
> Each feature shows its real name in brackets, such as [SpawnRate]. The **Advanced** tab has every key and the raw file.


> **Common Mistake**
> Ctrl+Z with the pane in focus undoes the effect edit, not the level. Click the viewport first for Sandbox's own undo.


### It works if…

**It works if…**
- The preview looks close to the effect in Sandbox.
- The status bar says **Matches file on disk** after saving.
- The effect shows in the Asset Browser and plays in game.

*Every setting and node is on the next pages: "5.9 Simple Particle: in detail".*

## 5.9 Simple Particle: in detail
Simple Particle opens, edits and creates CRYENGINE particle effects (.pfx). It is a Sandbox pane, **Tools >** **Simple Particle**, and replaces the CryPfxGen exe. The **Simple** tab shows each component's settings in plain words next to a live preview; the **Advanced** tab is the full editor, with every key and the raw file.

| Step | Do this |
| --- | --- |
| 1 | Open **Tools > Simple Particle**. Dock it, or float it on a second screen. |
| 2 | Open an effect: pick it in **Project effects** (the open project's .pfx files), use **File > Open**, or make one with **File > New effect...**. |
| 3 | Pick a component in the **Components** list. Each component is one kind of particle. |
| 4 | Change values in the **Simple** tab. The preview follows. |
| 5 | Ctrl+S saves. The previous file is kept as .pfxgen.bak. |


### The Simple tab
The middle of the tab lists the selected component's features in groups, such as **How many**, **How long they** **live** and **How they look**. Each group says in one line what it covers, and its **Add** button adds a feature the component does not have yet.
Each feature starts with a header row: a tick box that switches it on or off, the same as Sandbox's checkbox, its plain name, what it does, and the real feature name in brackets, such as [SpawnRate]. Its settings are listed under it.

| On a settings row | What it does |
| --- | --- |
| Value box | Type the value. |
| Slider | Drags the same value. |
| Text on the right | What the setting does, in plain words. |
| Drop-down | Settings with fixed choices, such as Draw order and Facing. |
| Tick box | On/off settings, such as Stops by itself or Flip left-right. |
| Browse... | Picks a texture or material. The path is written from Assets, such as textures/Sprites/Fire/FireSpreadSheet.tif. |
| + changes over life | Shown where a value can change over each particle's life, such as Size. |


### How an effect is built
An effect is a list of components, and each component is one emitter: one kind of particle, such as flame, glow, smoke or a light. Each component is a stack of features, and each feature does one job.

| Feature | Its job |
| --- | --- |
| SpawnRate / SpawnCount | How many particles: a steady stream, or one burst. |
| LifeTime / LifeImmortal | How long each particle lives. |
| LocationSphere, LocationBox, LocationOffset | Where particles start. |
| VelocityDirectional, VelocityOmniDirectional | Which way and how fast they move. |
| MotionPhysics | Gravity, drag and wind. |
| FieldSize, FieldOpacity, FieldColor | How they look. Curves under them change the value over each particle's life. |
| RenderSprites, AppearanceMaterial | Draw them as flat sprites with a texture. |
| AppearanceTexture Tiling | Flipbook (animated) textures. |
| LightLight | Makes the particle a light instead of a sprite. |

So fire is a flame component (rising, shrinking, fading sprites), plus a glow component (big soft orange sprites), plus an optional light.

### The preview

| Control | What it does |
| --- | --- |
| Pause, Restart | Freeze the preview, or start the effect again from nothing. |
| Speed | Slower or faster. 1x is real time. |
| Fit | Zooms so the whole effect fits. |
| Show | What is drawn, such as Whole effect. |
| View | Which way you look. Side: X to the right, Z up, and the thick line is the ground. |
| Background | What is behind the effect, such as Dark. |
| The scale bar at the bottom shows 50 cm, and the line under the preview counts the particles alive. The preview is approximate, as that line says: check the final look in Sandbox. |  |
| The status bar shows the file, its text format (for example UTF-8, CRLF line endings, which saving keeps), and **Matches file on disk** while there is nothing unsaved. |  |


### The Advanced tab
• The tree lists components and their features; disabled features are grey, and repeats are numbered (#1,
#2). • Select anything to edit it in the box above the text: numbers, on/off values, colours (R G B A or **Pick...**), x/y/z values, textures (**Browse...**), and drop-downs for settings such as SortMode. • Select a feature to switch it on or off. Select a component to rename it. • **Edit > Undo / Redo** (Ctrl+Z, Ctrl+Y) work for both tabs.
An edit changes only that value's text; every other byte of the file stays exactly as Sandbox wrote it. Both tabs edit the same file. A control still showing a value the other tab has since changed does not write it back: its edit is dropped.

### New effects from presets
**File > New effect...** (Ctrl+N): pick a preset, set the texture, colour, size, amount, lifetime and speed, optionally add a light, and press **Create**. The effect opens unsaved; Ctrl+S asks where to save it.

| Preset | What you get |
| --- | --- |
| Fire | Flipbook flame rising and shrinking, an orange glow layer, and an optional light. |
| Smoke | Slow rising puffs that grow, fade in and out, and spin slowly. |
| Magic burst | One burst flying out in all directions, slowing, shrinking and fading, with an optional flash. |
| Sparks | Glowing sparks thrown upward that fall back under gravity. |
| Blank | One plain sprite emitter to build on. |
| Every feature a preset writes is copied from real Sandbox files, with the same settings in the same order. |  |


### Saving
Saving checks the result, writes it to a temporary file, reads it back, then swaps it in and keeps the previous file as .pfxgen.bak. Read-only files are refused.
A new effect needs a .cryasset file before Sandbox's Asset Browser shows it. Run CryMetaGen on the particles folder after saving (chapter 5.10).

### What the pane adds

| Change | What it means |
| --- | --- |
| Project effects | A drop-down of the open project's .pfx files. |
| Textures | Also looked up in the open project's Assets. Dialogs start there too (particles, textures). |
| Unsaved work | Kept when the pane is closed, and back the next time it opens. |
| Shortcuts | Ctrl+N, O, S, Z and Y belong to the pane while it has the focus. |

Simple Particle is a Sandbox plugin in the engine source (Code/Sandbox/Plugins/EditorSimpleParticle). Rebuild it with the engine solution, not the Code project (chapter 3.13).

