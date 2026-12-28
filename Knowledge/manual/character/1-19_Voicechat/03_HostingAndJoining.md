# 1.19 Voice chat: Hosting and joining
tags: voice, chat, character, svfire, manual, cryengine
about: One computer hosts. Everyone sends their voice to the host, and the host plays it and passes it on to the others, so only the host's port has to be reachable.
status: reference (svfire manual v48)
---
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
