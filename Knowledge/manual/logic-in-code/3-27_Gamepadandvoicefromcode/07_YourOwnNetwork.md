# 3.27 Gamepad and voice from code: Your own network
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: Simple Voice does all the audio; your code only moves bytes: one packet per 20 ms while sending, about 60 bytes at 24 kbps.
status: reference (svfire manual v48)
---
### Your own network
Simple Voice does all the audio; your code only moves bytes: one packet per 20 ms while sending, about 60 bytes at 24 kbps. The speaker id is any number your network uses for a player, and the first packet makes the speaker. The built-in UDP is itself one of these transports (Components/SimpleVoiceUdp.cpp), so it doubles as an example.

```cpp
#include "Components/SimpleVoice.h"
```

```cpp
class CMyVoiceTransport : public SimpleVoice::ISimpleVoiceTransport
{
public:
    void SendVoicePacket(const uint8* pData, int size) override
    {
        // Send these bytes to the other players as they are, tagged
        // with this player's id. Unreliable / unordered is best.
    }
    void Update() override {}    // optional: poll your network here
};
```

```cpp
SimpleVoice::SetTransport(&m_transport);    // once; not owned
```

```cpp
// Bytes from another player arrived (game thread):
SimpleVoice::ReceiveVoicePacket(theirId, pData, size);
// Optional, 3D at their character:
Nodes::Voice::SetSpeakerEntity(theirId, characterEntityId);
```
When game mode ends the plugin runs SimpleVoice::Reset: mic off, speakers removed, transport kept. Update, Reset and Shutdown are the plugin's to call (GamePlugin.cpp), not yours.
