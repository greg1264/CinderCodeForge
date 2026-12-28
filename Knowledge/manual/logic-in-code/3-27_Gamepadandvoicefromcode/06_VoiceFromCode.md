# 3.27 Gamepad and voice from code: Voice from code
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: Every Voice node is a function in Nodes::Voice, in Components/GlobalNodes.h, named like the node.
status: reference (svfire manual v48)
---
### Voice from code
Every Voice node is a function in **Nodes::Voice**, in Components/GlobalNodes.h, named like the node.

| Graph | C++ (namespace Nodes::Voice) |
| --- | --- |
| Set Mic Enabled | `bool SetMicEnabled(bool enabled); bool IsMicEnabled();` |
| Set Push To Talk | `void SetPushToTalk(bool on); bool IsPushToTalk();` |
| Set Talk Key Down | `void SetTalkKeyDown(bool down);` |


| Graph | C++ (namespace Nodes::Voice) |
| --- | --- |
| Get Mic Level, Is Talking | `float GetMicLevel(); bool IsTalking();` |
| Talk Threshold, Mic Gain | `void SetTalkThreshold(float t); void SetMicGain(float g);` `(and GetTalkThreshold, GetMicGain)` |
| Mic Loopback, device | `bool SetMicLoopback(bool on); string GetMicDeviceName();` |
| Voice Bitrate, packet | `void SetVoiceBitrate(int32 bps); int32 GetVoicePacketSize();` |
| Speakers | `bool SetSpeakerEntity(int32 speakerId, EntityId entity);` `void SetSpeakerVolume(int32 speakerId, float volume);` `void SetSpeakerMuted(int32 speakerId, bool muted);` `bool IsSpeakerTalking(int32 speakerId);` |
| Local test | `void SetVoiceLocalTest(bool on); bool IsVoiceLocalTest();` |
| Built-in UDP | `void SetVoiceId(int32 id); int32 GetVoiceId();` `bool VoiceHost(int32 port);` `bool VoiceJoin(const char* address, int32 port);` `void VoiceDisconnect(); bool IsVoiceConnected();` `int32 GetVoicePeerCount();` |
