# Index: cryengine/plugins
- cryengine/plugins/CMakeFilesNotListed - What the checker looks for and how a missing .h/.cpp is added to the game's CMakeLists.txt.
- cryengine/plugins/DdsLoadAndWrite - DDS in editor tools: converting files = texconv.exe; LoadDds only for pixels inside EditorSimpleUI itself.
- cryengine/plugins/DoNotIncludeOtherPluginHeaders - LoadDds / WritePng live inside EditorSimpleUI and are not exported. Another plugin cannot #include them.
- cryengine/plugins/EditorPluginSkeleton - The 7 files of an EditorSimple* Sandbox plugin (Tools menu, dockable pane), matching the app's editor plugin rules.
- cryengine/plugins/EditorVsGamePlugin - When to make an Editor plugin (Sandbox tool) versus a game plugin (IEntityComponent / Schematyc).
- cryengine/plugins/PluginCMake - The game project has ONE CMakeLists.txt in the Code folder. Files are added only inside add_sources blocks; nothing else is tou...
