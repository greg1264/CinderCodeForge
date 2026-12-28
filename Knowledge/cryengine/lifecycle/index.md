# Index: cryengine/lifecycle
- cryengine/lifecycle/BeginAndEnd - Where a component starts when play begins and puts things back when it ends, in Sandbox and in the game .exe.
- cryengine/lifecycle/SafeAtShutdown - Why static lists of components are never freed, and what a destructor may touch.
- cryengine/lifecycle/SetNodesUndoThemselves - A value changed by a node during play must go back when game mode ends, or it gets saved into the level.
- cryengine/lifecycle/StartSignalBeforeReset - Why something a Start signal just made disappears at once, and the rule that prevents it.
