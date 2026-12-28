# 5.11 Engine change: Batch animation import
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: Many Mixamo FBX animations at once, named for the Animation Sets and listed on one skeleton. Needs the engine built from source.
status: reference (svfire manual v48)
---

# 5.11 Engine change: Batch animation import
Many Mixamo FBX animations at once, named for the Animation Sets and listed on one skeleton. Needs the engine built from source.

> **Quick start**
> 1. Close Sandbox. Unzip MeshImporter_BatchImport.zip into **Code\Sandbox\Plugins** of the engine source, replacing files. In the engine's solution, right-click **MeshImporter** and pick Build.
> 2. First, one character: import its FBX in the Asset Browser with **all 4** ticked (Mesh, Skeleton, Skinned Mesh, Animation). That makes its .chr, .skin, .cdf and .chrparams.
> 3. Tools > FBX Import > Animation, then **Batch import** on its toolbar.
> 4. Add FBX files... and type each **Clip name**, such as pistol_idle.
> 5. Set Save clips to, pick the .chr as Skeleton and press Import. A Mixamo pack also needs **Skin** **from**: the pack's character FBX.


> **Tip**
> Mixamo packs have no With Skin and no In Place option. Skin from and In place do both, on temporary copies; the pack's files stay as they are.


> **Common Mistake**
> Unzipping into svfire's Code folder. MeshImporter is part of Sandbox, not Game.dll: the zip goes into the engine source, where the other Sandbox plugins are.


### It works if…

**It works if…**
- Batch import is on the Import Animation toolbar.
- Each FBX gives one clip, called exactly its Clip name, and no skeleton, mesh or material.
- The skeleton's .chrparams, named like the .chr, lists the folder.

*Every setting and node is on the next pages: "5.11 Engine change: Batch animation import: in detail".*

## 5.11 Engine change: Batch animation import: in detail
Sandbox's Import Animation window takes one FBX at a time. The Asset Browser's FBX import takes more, but from a Mixamo file it also makes a skeleton, a mesh and a material unless each is unticked, every time. Batch import runs the Asset Browser's own FBX importer on many files with only Animation ticked, names each clip the way the Animation Sets look for it, puts them in one folder, and adds that folder to one skeleton's .chrparams. No Blender or other DCC tool is needed.

### Where the zip goes
MeshImporter_BatchImport.zip holds one folder, MeshImporter: the whole Sandbox plugin with the change in it. It replaces that plugin in the engine source. Nothing in svfire changes, and Game.dll does not need building for it.

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox. |
| 2 | Open the engine source folder, the one built in Visual Studio, for example D:\CRYENGINE_Source-5.7.1broken. Go into **Code\Sandbox\Plugins**. It already has a MeshImporter folder. |
| 3 | Unzip MeshImporter_BatchImport.zip right there and say yes to replacing files. Check: Code\Sandbox\Plugins\MeshImporter\BatchAnimationImport.cpp exists, and there is no MeshImporter folder inside MeshImporter. |
| 4 | Open the engine's solution in Visual Studio. Type MeshImporter in Solution Explorer's search box, right-click the MeshImporter project and pick Build. |
| 5 | Start Sandbox from the engine build, as before. |

The zip's CMakeLists.txt lists the two new files, so Visual Studio re-runs CMake by itself before the build. If BatchAnimationImport.cpp is still missing from the project after that, run CMake again the way the solution was first made, then build.

### First: one character with all 4 ticked
Batch import only adds animations; it needs a skeleton to put them on. Make that the usual way, once per character: import the character's own FBX in the Asset Browser with all four types ticked. svfire's characters each get this first import, then their own batches onto their own .chr.

| File | Comes from | On a re-import |
| --- | --- | --- |
| .cgf | Mesh: the static mesh. | Replaced. |
| .chr | Skeleton. Batch import's Skeleton box points at this file. | Replaced. |
| .skin and .mtl | Skinned Mesh: the body on that skeleton, and its material. | Replaced. |
| .cdf | The skeleton with its skins. This is what Character Select and the Animated Mesh load, and what the character pickers list. | Kept, with any attachments. |


| File | Comes from | On a re-import |
| --- | --- | --- |
| .chrparams | The skeleton's animation list, named like the .chr and listing the import folder. Batch import adds folders to it. | Kept, with every folder in it. |
| The engine change also fixed three ways a character could lose its animations. The .cdf used to be written only with Animation ticked too, so a character imported without it could not be picked. A re-import wrote a new .chrparams over the old one. And a .chrparams the skeleton's asset did not list stayed behind, under its old name, when the skeleton was renamed. Now every skeleton gets its .cdf, an existing .chrparams is kept, and the .chrparams is listed in the skeleton's asset. |  |  |
| The engine finds the list by name: demon.chr reads demon.chrparams and nothing else. Rename characters in the Asset Browser, which moves the listed .chrparams along, not in Explorer. A character made before this change may still need its .chrparams renamed to match, or a .cdf written: a Model line for the .chr and a CA_SKIN attachment for the .skin. |  |  |


### Opening it
The button is on the Import Animation window only, not on Mesh or Skeleton. Batch import opens its own window over it.

### The window

| Control | What it does |
| --- | --- |
| File list: FBX file, Clip name | One row per file. Clip name starts as the FBX's own name; double-click it to type the name the clip should have. Add FBX files... takes many at once; Remove selected and Clear tidy the list. |
| Save clips to | The asset folder every clip goes into, for example objects/Characters/demon/pistol. It must be inside the project's Assets folder. |
| Skeleton | Optional. The .chr whose .chrparams should list the folder. Left empty, no .chrparams is touched. |
| Skin from | Optional. A character FBX whose skin files without one borrow: for a Mixamo pack, the pack's own character. |
| Skip Mixamo's empty "Take 001" clip | On at first. A Mixamo file with a skin has an empty Take 001 next to its real take. It is skipped only when the file has another take. |
| Clip name exactly as typed | On at first: the clip is called the Clip name, pistol_idle.caf. Off: Mixamo's take is added, pistol_idle_mixamo_com.caf. |
| In place | Off at first. Holds the hips where they start, below. |
| Replace clips that already exist | Off at first: a clip whose name is taken is left as it is. On: it is imported again over the old one. |
| Import, Close | Import runs the files in turn, with a Stop button, then shows a summary. The console logs it under [Batch Animation Import]. |


### Clip names
An Animation Set finds a clip by **<group>_<slot>.caf** in its folder (chapter 1.6), and every character's folders use the same names (chapter 1.14). Type those names in the Clip name column, so nothing needs renaming afterwards:

| FBX file | Clip name | Clip |
| --- | --- | --- |
| pistol idle.fbx | pistol_idle | pistol_idle.caf |
| pistol walk.fbx | pistol_walkforward | pistol_walkforward.caf |
| pistol walk backward.fbx | pistol_walkbackward | pistol_walkbackward.caf |
| pistol run.fbx | pistol_runforward | pistol_runforward.caf |
| Use the underscore: pistol idle.caf, with a space, is a different file to the engine. Two rows may not share a Clip name, and \ / : * ? " < > \| are refused. A file with more than one take keeps the take in each clip's name, so the clips stay apart. |  |  |


### Mixamo packs: Skin from and In place
A pack, such as the Pro Longbow Pack, is one character FBX with its skin plus animation files with no skin. The engine's converter makes no clip from a file with no skin, and packs have no With Skin download. Nor do they have In Place, so a walk carries the hips forward, 139 cm in standing walk forward.

| Setting | What happens to each file |
| --- | --- |
| Skin from | A file with no skin is copied, with the Skin from character's skin added and this file's motion on its bones, matched by name. The clip is made from the copy. |
| In place | On each level axis where the hips end more than 10 cm from where they started, they are held at their first position. Axes without travel keep their sway, and idles are left alone. |
| Both work on temporary copies; the pack's files are never changed, and the original small FBX is the one kept next to the clip. Lunges such as standing dive forward stay on the spot too, which is what a game that moves the character itself wants. |  |


### What it makes

| File | What it is |
| --- | --- |
| <Clip name>.caf | The clip, with the name typed in the Clip name column. |
| .caf.cryasset and the .fbx | The metadata the Asset Browser needs, and a copy of the source FBX under the clip's name. |
| <skeleton>.chrparams | The folder is added to its AnimationList, below, and the .chrparams is listed in the skeleton's asset. The old file is kept as .chrparams.bak. A folder it already lists is left alone. |


```cpp
<AnimationList>
  ...
  <Animation name="#filepath" path="objects/Characters/demon/pistol"/>
  <Animation name="*" path="*/*.caf"/>
</AnimationList>
```
Two folders on one skeleton must not hold clips with the same name: the second is skipped, with Duplicate animation reference in the console. Keep each weapon's clips in its own folder only. If the new clips do not show on the character yet, reopen the level.

### What changed in the engine

| File | Change |
| --- | --- |
| BatchAnimationImport.h, .cpp | New: the window, Clip name, Skin from and In place (through the FBX SDK), the import loop and the .chrparams edit. |
| MeshImporterEditor.cpp | The Batch import toolbar button, on Import Animation only. |
| AssetImporterFBX.h, .cpp | SetSkipExtraTakes and SetClipNameIsFileName, on only while a batch runs. A .cdf for every skeleton; an existing .chrparams and .cdf kept; the .chrparams listed in the skeleton's asset. |
| CMakeLists.txt, meshimporter.waf_files | List the two new files. |
| Every change is marked [svfire]; search for it to find them. A fresh engine download does not have the change: unzip again and build MeshImporter again. |  |


