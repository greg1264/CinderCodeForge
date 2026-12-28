# 1.19 Voice chat: The mic
tags: voice, chat, character, svfire, manual, cryengine
about: The mic: Node and pins, Set Mic Enabled / Is Mic Enabled, Set / Is Push To Talk, **Set Talk Key Down** ['m', 'In: Down'], **Get Mic Level** ['m', 'Out: Level'], **Is Talking** ['m', 'Out: Talking'], Set / Get Talk Threshold
status: reference (svfire manual v48)
---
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
