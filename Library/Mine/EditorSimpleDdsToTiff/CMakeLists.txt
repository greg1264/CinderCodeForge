# CMakeLists.txt
start_sources()
sources_platform(ALL)
add_sources("NoUberFile"
    SOURCE_GROUP "Plugin"
        "StdAfx.cpp"
        "StdAfx.h"
        "Plugin.cpp"
        "Plugin.h"
        "DdsToTiffPane.cpp"
        "DdsToTiffPane.h"
)
end_sources()
CryEditorPlugin(EditorSimpleDdsToTiff PCH "StdAfx.cpp" SOLUTION_FOLDER "Sandbox/Plugins")
