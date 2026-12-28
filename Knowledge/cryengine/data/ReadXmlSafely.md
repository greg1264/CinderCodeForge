# Read XML without trusting it
tags: xml, loadxmlfromfile, getattr, findchild, xmlnoderef, parse, missing attribute, config file, layout file
about: Read a settings file so that missing or broken entries keep their defaults.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
XmlNodeRef root = gEnv->pSystem->LoadXmlFromFile(szPath);
if (!root)
{
	CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Waves] can't read %s", szPath);
	return false;
}

for (int i = 0; i < root->getChildCount(); ++i)
{
	XmlNodeRef node = root->getChild(i);
	if (!node->isTag("Wave")) continue;                    // skip what you don't know
	SWave wave;                                             // has sensible defaults
	node->getAttr("count", wave.count);                     // leaves it alone when missing
	node->getAttr("delay", wave.delay);
	wave.name = node->getAttr("name");                      // "" when missing, never null
	wave.count = clamp_tpl(wave.count, 1, 200);             // people edit files by hand
	m_waves.push_back(wave);
}
```

- getAttr with a variable returns false and doesn't touch the variable when the attribute is missing.
- Read into a new list and swap it in at the end. A broken file then doesn't leave half a list.
- `root->findChild("Settings")` can be empty. Check it like a pointer.
- An attribute added in a later version must have a default that behaves like before.
