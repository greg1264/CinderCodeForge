# 1.19 Voice chat: Flow Graph
tags: voice, chat, character, svfire, manual, cryengine
about: Flow Graph: Node, SimpleVoice:Mic, SimpleVoice:Settings, SimpleVoice:TalkKey, SimpleVoice:MicState, SimpleVoice:Speaker, SimpleVoice:LocalTest
status: reference (svfire manual v48)
---
### Flow Graph

| Node | Ports |
| --- | --- |
| SimpleVoice:Mic | Enable, Disable. Out: Success, DeviceName. |
| SimpleVoice:Settings | Set applies PushToTalk, Threshold, Gain, Loopback, Bitrate. Out: Done. |
| SimpleVoice:TalkKey | Press, Release. Wire from Input:ActionMaps or Debug:InputKey. |
| SimpleVoice:MicState | Start, Stop. Out every frame: Level, PacketBytes. Out on change: Talking, Started, Stopped. |
| SimpleVoice:Speaker | SpeakerId, Set (3D at the node's entity), Volume, Muted, Check. Out: Talking, True, False. |
| SimpleVoice:LocalTest | On, Off. |
| SimpleVoice:Udp | Host, Join, Disconnect, Check, Address, Port, VoiceId (0 keeps the current one). Out: Success, Connected, PeerCount, MyVoiceId. |
