# 4.11 Comment boxes
tags: comment, boxes, logic-in-schematyc, svfire, manual, cryengine
about: Label groups of nodes, like Flow Graph. Needs the source-built engine.
status: reference (svfire manual v48)
---

# 4.11 Comment boxes
Label groups of nodes, like Flow Graph. Needs the source-built engine.

> **Quick start**
> 1. Select the nodes that belong together.
> 2. Right-click one: **Add Comment Box**.
> 3. Click the box's title bar. Change its **Title** in Properties.
> 4. Save the graph.


> **Tip**
> Move the box and the nodes inside move with it.


> **Common Mistake**
> Save graphs with boxes only from the source-built Sandbox. The launcher Sandbox can lose them.


### It works if…

**It works if…**
- The box and its title are still there after reopening the graph.

*Every setting and node is on the next pages: "4.11 Comment boxes: in detail".*

## 4.11 Comment boxes: in detail
Flow Graph had comment boxes and Schematyc in 5.7.1 does not. The source-built engine from chapter 3.13 adds them.

| Step | Do this |
| --- | --- |
| 1 | Select the nodes that belong together. |
| 2 | Right-click one of them and choose **Add Comment Box**. A box titled Comment is drawn around them, with room for its title. |
| 3 | Click the box's title bar and change its Title in the Properties panel. |
| 4 | Save the graph. The boxes are saved in the .schematyc_ent with it. |

Figure 4.8. A comment box titled menu button receiver around the menu's button Switch.

| Doing this | Does this |
| --- | --- |
| Moving the box | The nodes inside move with it. |
| Deleting the box | Click its title bar and press Delete. Only the box goes; the nodes stay. Undo may not bring it back, so save first. |
| Ctrl+C | Copies the nodes, not the box. |
| A node already in a box | Stays in the first box. |

The launcher Sandbox knows nothing about comment boxes. Save graphs that have them from the source-built Sandbox only, or the boxes can be lost. The nodes are never affected.

### Fixes in the editor code
The boxes are built on Sandbox's group box, which had bugs of its own. Before the fixes, a box with nodes in it caused an **Item already attached to group** assert when nodes were dropped into it, a crash with **Pure** **function call** when the graph was saved, another entity was opened or the editor was closed, and a box could not be deleted at all.

| Stock bug | Fix |
| --- | --- |
| The assert at NodeGraphView.cpp line 982 was written backwards, so it fired on every normal drop. | Removed. The check after it still runs. |
| Clearing a graph deleted a box once for every node inside it, and the title bar again each time. | Each box is deleted exactly once, empty boxes included. |
| A box's outline widget sat in the scene on its own, so clearing the scene freed it separately. | The box takes its outline out of the scene first. |
| A box unhooked from its item only when finally destroyed, after the model had already been deleted, and one signal from the wrong object. | It unhooks straight away, from the right object, the way nodes already did. |
| Delete had no case for comment boxes. | Delete on a selected box removes it. |

The fixes are in **NodeGraphView.cpp** and **GroupWidget.cpp** in Code\Sandbox\Plugins\EditorCommon\NodeGraph, each marked **[svfire fix]**. After changing them, close Sandbox and build only the **EditorCommon** project in the engine solution (chapter 3.13): right-click it in Solution Explorer and choose Build.

