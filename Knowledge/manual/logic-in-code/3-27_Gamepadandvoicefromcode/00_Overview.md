# 3.27 Gamepad and voice from code
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: Bind pad keys, read the sticks and run voice chat from C++, with no graph.
status: reference (svfire manual v48)
---
# 3.27 Gamepad and voice from code
Bind pad keys, read the sticks and run voice chat from C++, with no graph.

> **Quick start**
> 1. Keys: **RegisterAction** once per name on CInputComponent, then **BindAction** once per key, keyboard and pad.
> 2. A stick as a value: bind **eKI_XI_ThumbLY** to its own name. The callback's value is -1 to 1.
> 3. Stick look settings: **CPlayerMouseYawComponent::SetStickLook** and the rest.
> 4. Voice: call **Nodes::Voice::...** from Components/GlobalNodes.h, named like the nodes.
> 5. Your own network: implement **SimpleVoice::ISimpleVoiceTransport** and install it with SimpleVoice::SetTransport.


> **Tip**
> Graphs and C++ share one action map. A graph can register walkforward for the keyboard, and code can bind the pad to the same name.


> **Common Mistake**
> Calling ReceiveVoicePacket from a network thread. Every Simple Voice call belongs on the game thread: queue packets there and hand them over in an update.


### It works if…

**It works if…**
- The callback runs for both W and the left stick.
- Nodes::Voice::IsVoiceConnected() is true after VoiceJoin.
- Your SendVoicePacket runs about 50 times a second while talking.

*Every setting and node is on the next pages: "3.27 Gamepad and voice from code: in detail".*
