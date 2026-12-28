# 7.11 C# with CryMonoBridge: Part 2: Game.dll and C# together
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: Part 2: Game.dll and C# together: Option, A. Console commands, B. Internal calls, C. Callback
status: reference (svfire manual v48)
---
### Part 2: Game.dll and C# together

| Option | How it works | Use it for |
| --- | --- | --- |
| A. Console commands | Each side registers a console command; the other runs it by name. | Events. Everything travels as text. |
| B. Internal calls | Game.dll hands Mono a list of plain C functions; C# declares matching extern methods. | C# calling C++ directly, with no text parsing, such as game tokens. |
| C. Callback | C# passes C++ a function pointer through an internal call; C++ stores it and calls it. | C++ telling C# that something happened. |
