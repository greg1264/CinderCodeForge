# 3.21 Every graph node from code: Headers you no longer need to write
tags: every, graph, node, from, code, logic-in-code, svfire, manual, cryengine
about: Chapters 3.14 and 3.15 show small headers made by hand, to reach functions that had no declaration.
status: reference (svfire manual v48)
---
### Headers you no longer need to write
Chapters 3.14 and 3.15 show small headers made by hand, to reach functions that had no declaration. They still build, but GlobalNodes.h now declares the same calls:

| Chapter | Before | Now |
| --- | --- | --- |
| 3.14 | NamedSignalsAPI.h, then NamedSignalsDetail::SendSignalByName with all eleven arguments. | Nodes::NamedSignals::SendSignalByName("objective", "", 0, 0.0f, "Rogan", "elvin", "120", "80"); |
| 3.15 | SimpleAudioAPI.h, then SimpleAudio::GlobalPlaySound2D("click"). | Nodes::Audio::PlaySound2D("click"); |
| 3.15 | Declaring PlayerAbilitiesDetail::FindActive(), then calling the component. | Nodes::Abilities::UseAbility("Armor"); Nodes::Abilities::AddMana(25.0f); |
