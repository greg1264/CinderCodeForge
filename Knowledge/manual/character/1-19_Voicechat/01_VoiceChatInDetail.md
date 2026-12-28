# 1.19 Voice chat: Voice chat: in detail
tags: voice, chat, character, svfire, manual, cryengine
about: Simple Voice is voice chat built on Simple Audio (chapter 5.13).
status: reference (svfire manual v48)
---
## 1.19 Voice chat: in detail
Simple Voice is voice chat built on Simple Audio (chapter 5.13). It records the default microphone, packs each 20 ms into an Opus packet of about 60 bytes, sends it, and plays the voices that arrive. Every part is a global node in the Voice group, a Flow Graph node in SimpleVoice, and a C++ call (chapter 3.27).

| Part | What happens | Nodes |
| --- | --- | --- |
| Mic | The default microphone, 48 kHz mono. Sends only while the talk key is down (Push To Talk), or all the time. | Set Mic Enabled, Set Push To Talk, Set Talk Key Down, Get Mic Level, Is Talking |
| Opus | 20 ms per packet, 24 kbps unless set. With Push To Talk nothing is sent between presses. | Set Voice Bitrate, Get Voice Packet Size |
| Speakers | Each other player is a speaker with an id. Plays flat, or in 3D at an entity. | Set Speaker Entity / Volume / Muted, Is Speaker Talking |
| Network | Built-in UDP: one host, the rest join. Or your own network from C++. | Set Voice Id, Voice Host, Voice Join, Is Voice Connected |
