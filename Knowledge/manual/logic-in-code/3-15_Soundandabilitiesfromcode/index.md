# Index: manual/logic-in-code/3-15_Soundandabilitiesfromcode
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/00_Overview - Play sounds and use abilities from C++.
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/01_SoundAndAbilitiesFromCodeInDetail - Simple Audio and Player Abilities from chapters 1.8 and 1.9 are C++ classes like the rest, and the functions behind their nodes...
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/02_HowTheSoundLibraryIsBuiltIn - miniaudio is a single header, public domain, and needs no DLL.
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/03_HookedIntoThePlugin - Simple Audio needs a tick every frame even when no component is updating, so the plugin drives it (chapter 3.2): CRYENGINE is Z...
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/04_PlayingSoundsFromAComponent - The function is PlayNamedSound, not PlaySound: windows.h turns PlaySound into PlaySoundA, and the build fails with an error tha...
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/05_TheGlobalAudioFunctions - The functions behind the Audio nodes are in the SimpleAudio namespace in SimpleAudio.cpp, which has no header for them.
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/06_ReachingPlayerAbilities - Player Abilities is on its own entity (chapter 1.8), so GetComponent on the player returns nullptr.
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/07_HowPlayerAbilitiesKeepsOutOfTrouble - How Player Abilities keeps out of trouble: What it does
- manual/logic-in-code/3-15_Soundandabilitiesfromcode/08_WhatCodeCannotDoYet - What code cannot do yet: Graph side, Changing an ability slot
