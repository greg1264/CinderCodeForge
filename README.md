# CinderCode Forge

A Windows code editor for learning and writing C++ (mostly for CRYENGINE), C#, Lua and small web pages (HTML + JavaScript), with an AI helper that runs on your own PC.

## What it does

- **Editor** with tabs, colouring, a snippets panel and a problems list.
- **AI helper** that runs locally through llama.cpp. As an agent it reads your engine and game code, looks things up, writes files
  and checks its own work. It shows a preview before it changes a file.
- **Build & fix** runs the real build and gives the compiler errors back to the agent. A web page is opened in a browser window, tested with keys
  and clicks, and the browser's errors go back.
- **Diagrams** of code, drawn offline.
- **Code Puzzles** for C++, C# and Lua: put the blocks of a real file in the right order, or play Broken Build.

## Broken Build

![A robot with a hammer facing three enemies in a forge](docs/broken-build.jpg)

A 3D side scroller inside the editor (Code Puzzles > Broken Build). The forge crashed and every machine in it lost a line of code.
You run to a terminal, type the fix, then use what you fixed. 32 objectives, each in **C++, C# or Lua**: moving, doors, ladders, a hammer, a pistol, a raycast,
simple enemy AI and a boss.

- **Easy** shows you what to type. **Hard** shows only the goal and the compiler errors.
- What you type is really parsed and run, so every correct way of writing a line counts. The error messages are the ones of
  Visual C++, the C# compiler and Lua 5.1.

To change or add objectives, start with `Game/objectives.js` (C++), `objectives-cs.js` or `objectives-lua.js` (the code) and `Game/levels.js` (the level around it).

## Build it

You need Windows 10 or 11 and Visual Studio 2026 with the ".NET desktop development" workload (.NET 10).

1. Open `CppSnippetPad.sln`.
2. Build and run. Visual Studio downloads the NuGet packages the first time.

AI models are not included. Pick and download one inside the program. Everything except the AI helper works without one.
Some features read a CRYENGINE source tree. That is not included either; you point the program at your own copy.

## License

Copyright (C) 2026 Gform. CinderCode Forge is free software under the GNU General Public License, version 3 or later
(see [LICENSE](LICENSE)), with two extra terms in [NOTICE.md](NOTICE.md): keep the credit, and mark changed versions as changed.
The examples in `Library` and `Knowledge` may also be used under MIT-0, so you can copy them into your own project.

Work by other people keeps its own license: see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

CinderCode Forge is not made or endorsed by Crytek. CRYENGINE is a trademark of Crytek.
