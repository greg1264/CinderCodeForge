# When the AI should fall back to knowledge
tags: knowledge base, fallback, unsure, deep reasoning, cindercode forge
about: How CinderCode Forge should use the Knowledge folder when the model is uncertain.
status: reference
---
The Knowledge folder is the slower, more thorough reference. It is not the top authority.

**Order when sources disagree (highest first)**
1. The user's own EXISTING files and their GUIDs.
2. The app's built-in CRYENGINE rules (Golden rules, Components, CMake, Editor plugins ...).
3. The Knowledge folder.
4. The model's training.

**Normal path**
- CodeLibrary (tested examples) is always tried first.
- CryRules / ApiIndex / EngineRef are added as usual.

**Deep / unsure path**
Trigger KnowledgeBase lookup when:
- The user explicitly asks for deep reasoning, “think carefully”, “check knowledge”, “are you sure”, or similar.
- The previous answer contained uncertainty markers (“I couldn't find this in the 5.7 code.”, “I’m not sure”, “I think”, “might”, “probably”, “guess”).
- The user checks the “Deep reasoning” option in the AI tab.

On trigger:
1. Run `KnowledgeBase.Lookup(question, code, deep: true)`.
2. Inject the top matches under a clear header:
   `## Local knowledge (deep lookup — prefer this over guessing)`
3. Tell the model: “If the knowledge base and your training disagree, prefer the knowledge base. If it disagrees with the CRYENGINE rules above it, the rules win. Never invent a GUID or a CMake macro.”

This keeps normal replies fast and only pays the extra search cost when it is useful.
