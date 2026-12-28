# Save settings in an XML file
tags: xml, save file, load, xmlnoderef, createxmlnode, savetofile, loadxmlfromfile, %user%, settings, options
about: Write and read a small file in the user folder.
status: from the user's own working code (Components/ConsoleVarNodes.cpp)
---
```cpp
const char* const kSavePath = "%USER%/GraphicsSettings.xml";

XmlNodeRef root = gEnv->pSystem->CreateXmlNode("GraphicsSettings");
root->setAttr("version", 1);
XmlNodeRef node = root->newChild("Setting");
node->setAttr("name", "Volume");
node->setAttr("value", 0.5f);
const bool saved = root->saveToFile(kSavePath);          // false: warn

XmlNodeRef loaded = gEnv->pSystem->LoadXmlFromFile(kSavePath);
if (loaded)                                               // no file yet is normal
{
	for (int i = 0; i < loaded->getChildCount(); ++i)
	{
		XmlNodeRef child = loaded->getChild(i);
		const char* szName = nullptr;
		child->getAttr("name", &szName);
		float value = 0.0f;
		child->getAttr("value", value);                   // leaves value alone when it is missing
	}
}
```

- %USER% is the player's own folder. Don't write into Assets: that is the game's data.
- Everything read from a file is checked and clamped before use: people edit it.
- Only write when something was changed or applied, not on every slider step.
