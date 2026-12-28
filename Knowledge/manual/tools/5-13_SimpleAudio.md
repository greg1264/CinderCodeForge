# 5.13 Simple Audio
tags: simple, audio, tools, svfire, manual, cryengine
about: Set up every sound the game plays: its name, file, group, volume, and 2D or 3D.
status: reference (svfire manual v48)
---

# 5.13 Simple Audio
Set up every sound the game plays: its name, file, group, volume, and 2D or 3D.

> **Quick start**
> 1. **Tools > Simple Audio**. Pick a file in **Project sounds files**.
> 2. Drag sound files onto the list, or press **Add Files...**.
> 3. Give each sound a short **Name**, like shot.
> 4. Set **Group**, **Volume** and **3D** on the right. **Play** to hear it.
> 5. Save with **File > Save**.


> **Tip**
> Save while the game is running. The game hears the change within a second.


> **Common Mistake**
> A graph's **Sound Name** must match the **Name** here exactly. Otherwise the console says [Audio] no sound named ... once.


### It works if…

**It works if…**
- **Play** plays the selected sound in the pane.
- Play Sound in a graph plays it by name.
- The console has no [Audio] warnings.

*Every setting and node is on the next pages: "5.13 Simple Audio: in detail".*

## 5.13 Simple Audio: in detail
Simple Audio edits the sounds file that the Simple Audio component and the Audio nodes read (chapter 1.9). It is a Sandbox pane, **Tools > Simple Audio**, and replaces the CryAudioGen exe. It writes the same sounds.audio.xml, byte for byte.

| Top rows | What they do |
| --- | --- |
| Project sounds files | Every sounds file in the open project. Pick one to open it. |
| Assets folder | Where the sounds' file paths start: the open project's Assets. Shown in orange when the file belongs to another project, whose Assets is then used. |


| Sounds list | What it does |
| --- | --- |
| Name, Group, Type, Loop, Length, File | One row per sound. Type is 2D or 3D. Drag sound files onto the list to add them. |
| Add Files..., Add Empty | Add sounds from files, or one with no file yet. |
| Duplicate, Remove | Copy or delete the selected sounds. |
| Play | Plays the selected sound, as the game would. |


### The selected sound
Select several sounds to change them together. A setting where they differ shows (mixed). Click a setting and the box at the bottom says what it does.

| Setting | What it does |
| --- | --- |
| Name | What a graph types into Sound Name. Only editable with one sound selected. |
| File | The sound file, as an asset path such as Sounds/test.wav. WAV, OGG, MP3 and FLAC all play. |
| Group | The group it is mixed in, such as Music, SFX or UI. |
| Volume, Volume Random | How loud, 1 as recorded, and how much that changes at random each time it plays. |
| Pitch, Pitch Random | How high, 1 as recorded, and how much that changes at random each time it plays. |
| Loop | Plays again from the start until it is stopped. |
| Stream | Read from disk while it plays, instead of loaded when gameplay starts. For long music. |
| Fade In, Fade Out (s) | Seconds to fade in at the start, and out when Stop Sound stops it. |
| Max Copies | A limit on how many of this sound play at once, such as 4 for a fast gun. |
| 3D, Min Distance, Max Distance | Plays at the entity and follows it, quieter with distance between the two (chapter 1.9). |


### Groups
Each group has a **Mix Volume** from 0 to 1. **Add Group** and **Remove Group** change the list. The Set Group Volume node multiplies with it: Music mixed at 0.8 and set to 0.5 plays at 0.4.

### Good to know
• While the sounds list has the focus, **Delete** removes, **Space** plays and **Ctrl+A** selects all. Click elsewhere
and Sandbox has its keys back. • Unsaved work is kept when the pane is closed, and is back the next time it opens. • The file is written as the exe wrote it: UTF-8 with a BOM, CRLF line endings. Files from the exe open as they are. • The pane plays sounds with miniaudio, the same library the game uses, so what you hear is what the game plays.
Simple Audio is a Sandbox plugin in the engine source (Code/Sandbox/Plugins/EditorSimpleAudio). Rebuild it with the engine solution, not the Code project (chapter 3.13).

