# 4.19 Sound and voice in a graph
tags: sound, and, voice, graph, logic-in-schematyc, svfire, manual, cryengine
about: Play sounds, set volumes and run voice chat from Schematyc, and the same from Flow Graph.
status: reference (svfire manual v48)
---

# 4.19 Sound and voice in a graph
Play sounds, set volumes and run voice chat from Schematyc, and the same from Flow Graph.

> **Quick start**
> 1. Put **Simple Audio** on the entity and call **Simple Audio::Play Sound** with a name from the sounds file (chapter 1.9).
> 2. At a point, like a hit: **Play Sound At Position** with that Position.
> 3. Everything louder or quieter: the global **Set Master Volume**. One group: **Set Group Volume**.
> 4. Voice: the global **Voice** group. Set Voice Id, then Voice Host or Voice Join (chapter 1.19).
> 5. Flow Graph has the same nodes under **SimpleAudio** and **SimpleVoice**.


> **Tip**
> Chain the next sound off **Sound Finished**, not a Delay: it fires when the sound really ended, whatever its length.


> **Common Mistake**
> Setting **Start Sound** while playing. It only plays when gameplay starts, so the change waits for the next start. Use Play Sound instead.


### It works if…

**It works if…**
- Play Sound is heard, and Played is true.
- Sound Finished arrives with the sound's name.
- Is Voice Connected is true after Voice Join.

*Every setting and node is on the next pages: "4.19 Sound and voice in a graph: in detail".*

## 4.19 Sound and voice in a graph: in detail
Sound has two kinds of node. Simple Audio component nodes play from the entity they are on; global Audio and Voice nodes work from any graph.
Play Sound Play Sound At Position Sound Finished (signal)
Get Master Volume (global) Set on a property Set on a property

| Node | What it does |
| --- | --- |
| Simple Audio::Play Sound | Plays the sound from this entity. Played is false when the name is not in the sounds file. |
| Simple Audio::Play Sound At Position | Plays it at a point, and it stays there rather than following the entity. |
| Simple Audio::Sound Finished | One of this entity's sounds played to its end; Sound Name says which. Not for looping sounds or Stop Sound. |
| Get / Set Master Volume | Global. Everything: 1 is normal, 0 silent. Set Group Volume does one group, e.g. Music or Voice. |
| Set [Simple Audio.Sounds File] | Engine Set on the property (chapter 3.17). Used from the next play. |
| Set [Simple Audio.Start Sound] | Engine Set. Only read when gameplay starts. |


### Voice nodes
Set Voice Id Voice Host Voice Join Set Push To Talk
A working order: at start, **Set Voice Id** and **Set Mic Enabled** true. Then **Voice Host** on one computer and **Voice Join** on the others, from a key or a menu button. With **Set Push To Talk** on, wire a talk action into Set Talk Key Down: true from On Action Pressed, false from On Action Released. Every Voice node is listed in chapter 1.19.

### The same in Flow Graph
SimpleAudio:Play2D SimpleAudio:PlayAtPosition SimpleAudio:MasterVolume SimpleVoice:Mic
SimpleVoice:Settings SimpleVoice:Udp

| Flow node | Same as |
| --- | --- |
| SimpleAudio:Play2D | Play Sound 2D: Play with Sound = the name. Done when started. |
| SimpleAudio:PlayAtPosition | Play Sound At Position, with Pos. |
| SimpleAudio:MasterVolume | Set and Get Master Volume. |
| SimpleVoice:Mic, Settings, TalkKey | Set Mic Enabled; Push To Talk, Threshold, Gain, Loopback and Bitrate in one; Set Talk Key Down. |
| SimpleVoice:Udp | Set Voice Id, Voice Host, Voice Join, Disconnect, and a Check for Connected and Peer Count. |


