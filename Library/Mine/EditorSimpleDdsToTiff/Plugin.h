// Plugin.h
#pragma once
#include "IPlugin.h"
#if defined(EditorSimpleDdsToTiff_EXPORTS)
#define DDS_TO_TIFF_PLUGIN_API DLL_EXPORT
#else
#define DDS_TO_TIFF_PLUGIN_API DLL_IMPORT
#endif
class DDS_TO_TIFF_PLUGIN_API CDdsToTiffPlugin : public IPlugin
{
public:
    int32       GetPluginVersion() override     { return 1; }
    const char* GetPluginName() override        { return "DdsToTiff"; }
    const char* GetPluginDescription() override { return "Converts .dds textures to .tif with texconv."; }
};
