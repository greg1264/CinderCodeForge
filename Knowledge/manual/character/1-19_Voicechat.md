# 1.19 Voice chat
tags: voice, chat, character, svfire, manual, cryengine
about: Players talk to each other: the mic, Opus packets, voices in 3D at a character, and a built-in UDP connection. All from global nodes in the 
status: reference (svfire manual v48)
---

# 1.19 Voice chat
Players talk to each other: the mic, Opus packets, voices in 3D at a character, and a built-in UDP connection. All from global nodes in the Voice group.

> **Quick start**
> 1. Unzip the Code zip into svfire, right-click Game.cryproject › **Open CMake GUI** (not Generate Solution), then build Game. New files, so CMake first.
> 2. In a graph that runs at start: **Voice::Set Voice Id** (a number per player, not 0), then **Voice::Set Mic** **Enabled** true.
> 3. One player: **Voice::Voice Host**, port 40400. The others: **Voice::Voice Join** with the host's IP address and the same port.
> 4. Push to talk: **Set Push To Talk** true, then a talk action wired to **Set Talk Key Down**: true on press, false on release.
> 5. Talk. **Audio::Set Group Volume** with group Voice sets everyone's volume.


> **Tip**
> Test alone first: **Set Voice Local Test** true sends your voice through the whole network path and back, no second computer needed. You hear yourself as speaker 0.


> **Common Mistake**
> Reading Voice Join's Success as connected. It only says the socket opened. **Is Voice Connected** says whether the host answered in the last 5 seconds.


### It works if…

**It works if…**
- Is Voice Connected is true on both computers.
- Get Mic Level moves when you talk.
- The other player hears you, and Is Speaker Talking is true on their side.

*Every setting and node is on the next pages: "1.19 Voice chat: in detail".*

## 1.19 Voice chat: in detail
Simple Voice is voice chat built on Simple Audio (chapter 5.13). It records the default microphone, packs each 20 ms into an Opus packet of about 60 bytes, sends it, and plays the voices that arrive. Every part is a global node in the Voice group, a Flow Graph node in SimpleVoice, and a C++ call (chapter 3.27).

| Part | What happens | Nodes |
| --- | --- | --- |
| Mic | The default microphone, 48 kHz mono. Sends only while the talk key is down (Push To Talk), or all the time. | Set Mic Enabled, Set Push To Talk, Set Talk Key Down, Get Mic Level, Is Talking |
| Opus | 20 ms per packet, 24 kbps unless set. With Push To Talk nothing is sent between presses. | Set Voice Bitrate, Get Voice Packet Size |
| Speakers | Each other player is a speaker with an id. Plays flat, or in 3D at an entity. | Set Speaker Entity / Volume / Muted, Is Speaker Talking |
| Network | Built-in UDP: one host, the rest join. Or your own network from C++. | Set Voice Id, Voice Host, Voice Join, Is Voice Connected |


### Building it
Simple Voice adds files (Components\SimpleVoice.cpp and .h, SimpleVoiceUdp.cpp) and the Opus 1.5.2 library in Code\ThirdParty\opus, which Code\CMakeLists.txt builds as svopus. So CMake runs before the build.

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox. |
| 2 | Unzip the Code zip into the svfire folder and say yes to replacing files. |
| 3 | Right-click Game.cryproject › Open CMake GUI. Not Generate Solution: it rewrites Code\CMakeLists.txt and drops the svopus .c files (chapter 8.8). |
| 4 | Open the project solution in Visual Studio and build Game. |
| 5 | Start Sandbox. The Voice group is in the Schematyc node list, SimpleVoice in Flow Graph's Add Node. |


### Hosting and joining
One computer hosts. Everyone sends their voice to the host, and the host plays it and passes it on to the others, so only the host's port has to be reachable. On a home network that is the host's IP address (ipconfig shows it). Over the internet, forward the UDP port on the host's router.

| Node and pins | What it does |
| --- | --- |
| **Set / Get Voice Id** ['m', 'In / Out: Voice Id'] | This player's id. The others hear them as the speaker with this id. Set it before Host or Join, not 0. Random if never set. Use a number the game already knows, like the player number. |
| **Voice Host** ['m', 'In: Port. Out: Success'] | Hosts on this UDP port, e.g. 40400. |
| **Voice Join** ['m', 'In: Address, Port. Out: Success'] | Joins the host at this IP address or name. Success: the socket opened. |
| **Voice Disconnect** | Leaves, or stops hosting. Also happens when game mode ends or the level unloads. |
| **Is Voice Connected** ['m', 'Out: Connected'] | Hosting, or the host answered in the last 5 seconds. |


| Node and pins | What it does |
| --- | --- |
| **Get Voice Peer Count** ['m', 'Out: Count'] | Host: how many have joined. Joiner: 1 while connected. |
| **Set / Is Voice Local Test** ['m', 'In / Out: On'] | Your voice goes the whole way and back as speaker 0, no network. Replaces the UDP connection while on. |


### The mic

| Node and pins | What it does |
| --- | --- |
| **Set Mic Enabled / Is Mic Enabled** ['m', 'In: Enabled. Out: Success'] | Opens or closes the default microphone, the one set in Windows sound settings. |
| **Set / Is Push To Talk** ['m', 'In / Out: On'] | On: sends only while the talk key is down. Off: always sends. |
| **Set Talk Key Down** ['m', 'In: Down'] | Wire the talk key: true on press, false on release. |
| **Get Mic Level** ['m', 'Out: Level'] | Mic meter, 0 to 1, after Mic Gain. For a HUD bar. |
| **Is Talking** ['m', 'Out: Talking'] | Sending and louder than Talk Threshold. Holds briefly between words. |
| **Set / Get Talk Threshold** ['m', 'In / Out: Threshold'] | Mic Level that counts as talking, 0 to 1. Default 0.05. |
| **Set / Get Mic Gain** ['m', 'In / Out: Gain'] | 1 = as is, 2 = twice as loud. |
| **Set / Is Mic Loopback** ['m', 'In / Out: On'] | Hear your own mic through Opus, as others would. Only while sending. |
| **Get Mic Device Name** ['m', 'Out: Name'] | The open microphone; empty when off. |
| **Set / Get Voice Bitrate** ['m', 'In / Out: Bits Per Second'] | 6000 to 64000. Default 24000; 16000 is fine for speech. |
| **Get Voice Packet Size** ['m', 'Out: Bytes'] | Bytes in the last 20 ms packet: what goes over the network. |


### Other players' voices

| Node and pins | What it does |
| --- | --- |
| **Set Speaker Entity** ['m', 'In: Speaker Id, Entity. Out: Done'] | That player's voice plays in 3D at the entity, e.g. their character. No entity: flat 2D. |
| **Set Speaker Volume** ['m', 'In: Speaker Id, Volume'] | One player's volume; 1 = normal. |
| **Set Speaker Muted** ['m', 'In: Speaker Id, Muted'] | Mutes or unmutes one player. |


| Node and pins | What it does |
| --- | --- |
| **Is Speaker Talking** ['m', 'In: Speaker Id. Out: Talking'] | True while that player's voice is arriving. For a talking icon. |

All voices play through the Simple Audio group **Voice**, so Audio::Set Group Volume with Voice turns every voice up or down. The mic and all speakers are cleared when game mode ends or the level unloads.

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


### When it does not work

| Problem | Fix |
| --- | --- |
| Join succeeds but never connects | The host is not hosting, the address or port is wrong, or Windows Firewall blocks UDP on the host. Allow Sandbox and the GameLauncher through it. |
| Connected, but no one hears you | The mic is not enabled, or Push To Talk is on with no talk key wired. Get Mic Level stuck at 0: pick the right default mic in Windows. |
| Two players sound like one | Both have the same Voice Id. Give each their own. |
| Too quiet | Set Mic Gain 2, or Audio::Set Group Volume on Voice. |


