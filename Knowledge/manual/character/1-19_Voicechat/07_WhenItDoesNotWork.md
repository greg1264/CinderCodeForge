# 1.19 Voice chat: When it does not work
tags: voice, chat, character, svfire, manual, cryengine
about: When it does not work: Problem, Join succeeds but never connects, Connected, but no one hears you, Two players sound like one, Too quiet
status: reference (svfire manual v48)
---
### When it does not work

| Problem | Fix |
| --- | --- |
| Join succeeds but never connects | The host is not hosting, the address or port is wrong, or Windows Firewall blocks UDP on the host. Allow Sandbox and the GameLauncher through it. |
| Connected, but no one hears you | The mic is not enabled, or Push To Talk is on with no talk key wired. Get Mic Level stuck at 0: pick the right default mic in Windows. |
| Two players sound like one | Both have the same Voice Id. Give each their own. |
| Too quiet | Set Mic Gain 2, or Audio::Set Group Volume on Voice. |
