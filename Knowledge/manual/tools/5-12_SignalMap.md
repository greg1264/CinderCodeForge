# 5.12 Signal Map
tags: signal, map, tools, svfire, manual, cryengine
about: Every signal by name: who sends it, who hears it, and what looks wrong.
status: reference (svfire manual v48)
---

# 5.12 Signal Map
Every signal by name: who sends it, who hears it, and what looks wrong.

> **Quick start**
> 1. **Tools > Signal Map**. The folder starts at the open project's Assets.
> 2. Save your graphs in Schematyc, then press **Scan**.
> 3. Read the **Status** column. Orange rows need a look.
> 4. Click a row: the list below shows every node behind it.
> 5. **New signal...** adds a name. Then rebuild Game.dll and restart Sandbox.


> **Tip**
> Type what each signal is for in **What it's for**. Notes stay in the project's signalmap.json.


> **Common Mistake**
> A new signal is in no graph's node list until Game.dll is rebuilt and Sandbox restarted.


### It works if…

**It works if…**
- Every Status says OK, or you know why not.
- No Game.dll banner at the top of the pane.

*Every setting and node is on the next pages: "5.12 Signal Map: in detail".*

## 5.12 Signal Map: in detail
Signal Map reads every saved graph under a folder and lists each signal by name with who sends it and who hears it. It is a Sandbox pane; it replaces the CrySignalMap exe and uses the same signalmap.json, so notes carry over.

### The top rows

| Control | What it does |
| --- | --- |
| Folder, Browse... | The folder scanned. Starts at the open project's Assets. |
| Open project's Assets, Other project... | Go back to this project's Assets, or scan another project. |
| Scan | Reads every saved graph file under the folder. |
| Include subfolders | Scan the whole tree, not just the folder itself. |
| Only show signals in use (or described) | Hides names no graph uses and nobody has written a note for. |
| New signal..., Rename..., Delete..., Undo last change... | Change the list in NamedSignals.cpp (next pages). |
| Find NamedSignals.cpp... | Pick the file by hand if it is not found. The line beside it shows the file in use and how many names it holds. |


### The table

| Column | Meaning |
| --- | --- |
| Signal | The receiver node's label, for example Raycast Signal. |
| Name to type | What a sender types into Name on Send Signal By Name (chapter 4.4). |
| What it's for | Your note. Type in the cell, or in Note for this signal at the bottom. |
| Sent by | Every entity / graph that sends it. |
| Heard by | Every entity / graph with its receiver. |
| Status | OK, or what looks wrong. Orange rows need a look. |


### Status messages

| Status | What to check |
| --- | --- |
| OK | Sent somewhere and heard somewhere. |
| Sent, but nothing listens | Add the receiver where it should be heard, or remove the send. |
| <entity / graph> reads Entity, but no sender fills it in | That receiver uses a pin the senders leave empty. Fill it in on the send node. |
| Senders fill in different values - check they mean the same thing | Two senders use the pins differently. Fine if the receiver tells them apart, for example with a Switch on Type. |


### Below the table
• **Node list:** click a signal to list every node behind it: Entity, Graph, the Values it fills in or reads, and the
File. Double-click a row to open that entity in Schematyc. • **Note for this signal:** the same note as What it's for. • **Export CSV... / Copy as text:** the whole table, for a spreadsheet or a chat. • **The count line:** files read, sends, receivers, signals in use and how many to check. It reads saved graphs, so save in Schematyc first.

### Adding a signal

| Step | Where | What happens |
| --- | --- | --- |
| 1 | Signal Map | **New signal...** and type the name, for example levels. A line with a new GUID is added at the end of SIGNAL_BY_NAME_LIST in NamedSignals.cpp. |
| 2 | Sandbox | Save, then close Sandbox. Game.dll is in use while it runs. |
| 3 | Visual Studio | Build the project's Code solution (chapter 3.1). Game.dll now has the new receiver. |
| 4 | Sandbox | Open the project again. The banner is gone and the receiver is in the node list. |
| 5 | Schematyc | Add the receiver where it is heard, and Send Signal By Name with levels where it happens. |
| Layouts, notes and graphs are files the game reads while it runs. A signal by name is code: each one is a line in NamedSignals.cpp that becomes a receiver node in Game.dll. Rename and Delete change the same list, so they need the same rebuild. |  |  |
| **TIP** |  |  |
| The banner at the top shows while the running Game.dll and NamedSignals.cpp hold different names. |  |  |


> **Tip**


### Rename, Delete and Undo
• They first scan the whole Assets folder, then list everything the change touches. Cancel has the focus. • Then you type the signal's name (or undo) to unlock the button. • Delete is blocked while any graph still has that signal's node. Undo is blocked if it would remove one a
graph uses. • **Undo last change** puts NamedSignals.cpp back to the copy from before the last change, and warns if the file was edited since. • Every change first copies NamedSignals.cpp into CrySignalMap_backups in the project folder, with a journal.json. Backups are never deleted. • Only the lines of SIGNAL_BY_NAME_LIST change, and the file keeps its line endings. If the file changed on disk since it was read, nothing is written.
Signal Map and SimpleUI are Sandbox plugins in the engine source (Code/Sandbox/Plugins/EditorSignalMap and EditorSimpleUI). Rebuild them with the engine solution, not the Code project (chapter 3.13).

## 5.12 Signal Map: reading the table

| Status | Means |
| --- | --- |
| OK | Sent and heard. |
| Sent, but nothing listens | A sender with no receiver. |
| Listened for, but never sent | A receiver nobody fires. |
| Senders fill in different values | Check they mean the same thing. |

Notes you type go to signalmap.json in the project. Graphs are read as saved: save in Schematyc first, then Scan.

