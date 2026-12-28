# 8.10 Keeping your engine changes safe
tags: keeping, your, engine, changes, safe, engine-from-source, svfire, manual, cryengine
about: Your engine changes live only in your engine folder. Keep them findable.
status: reference (svfire manual v48)
---

# 8.10 Keeping your engine changes safe
Your engine changes live only in your engine folder. Keep them findable.

> **Quick start**
> 1. In GitHub Desktop: **Current branch**, **New branch**, name it **svfire-changes**.
> 2. After each working engine change: tick the files, write a summary, **Commit**.
> 3. Before risky work: zip the changed files, or the whole Code folder.


> **Tip**
> The History tab in GitHub Desktop shows every engine change with its files. That is your list to redo them.


> **Common Mistake**
> Pulling Crytek updates over uncommitted changes. Commit first, so nothing is overwritten unseen.


### It works if…
GitHub Desktop shows **No local changes** after you commit, and History lists your engine changes.
*Every setting and step is on the next pages: "8.10 Keeping your engine changes safe: in detail".*

## 8.10 Keeping your engine changes safe: in detail
The engine changes in this manual (the "Engine change" chapters) are edits to Crytek's files. Git already tracks them: committing them on your own branch costs nothing and means a fresh clone can get them back.

### Commits stay on your PC
- You cannot push to CRYTEK/CRYENGINE_Source. Commits stay in your local copy, which is fine.
- Copy the engine folder, or zip the changed files, to another drive now and then.
- Do not upload the engine source anywhere public: it is under the CRYENGINE license, not open source.


### Updates from Crytek
- 5.7 LTS changes rarely. Only update when a fix you need is listed.
- Commit your changes, then Fetch and Pull. GitHub Desktop shows conflicts file by file.
- After an update: CMake (8.6), full build (8.7), rebuild Game.


## 8.10 CryPatchStudio: making the installer
1. Stock Code folder = the untouched copy, Modified = yours.
2. **1. Scan for changes**, **2. Find dependencies**.
3. Group files into features, tick Required / Ticked by default.
4. **3. Build installer…**, zip the output, upload it (chapter 11.4).


