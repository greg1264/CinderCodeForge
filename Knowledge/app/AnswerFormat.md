# Answer format the app expects
tags: answer format, code block, file name comment, csproj, open file, folder, cindercode forge
about: How the AI must format answers so CinderCode Forge can insert, save, and open the files.
status: reference
---
**Code blocks**
- Put C++ code in ` ```cpp ` blocks and C# code in ` ```csharp ` blocks.
- The **first line** of every code block must be a file-name comment:
  - `// Name.cpp`
  - `// Name.h`
  - `// Name.cs`
  - `// Name.csproj`
- One file per block. Do not put multiple files in one block.
- Do not put a `.csproj` inside a `.cs` file.

**C# apps**
- Always include a `.csproj` in its own ` ```xml ` (or ` ```csharp `) block whose first line is `// HiApp.csproj` (or the real project name).
- After the blocks, write action lines the app understands:
  ```
  FOLDER: HiApp
  OPEN FILE: Program.cs
  OPEN FILE: HiApp.csproj
  ```

**C++ / CryEngine**
- Use `{NEW-GUID}` wherever a GUID is required. The app replaces it with a fresh GUID.
- Prefer `FOLDER: game/Components` (or the real target) when creating components.
- Action lines (`SAVE FILES`, `OPEN FILE`, `ADD TO CMAKE`, `MAKE FOLDER`) must appear **outside** code blocks.

**General**
- When changing a file I sent as EXISTING, never send it whole. Use `EDIT FILE: Name.h` followed by `<<<<<<< SEARCH` / `=======` / `>>>>>>> REPLACE` edits, then one short line saying what was wrong.
- New files (not sent by me) still go in full, one per code block.
- `CMakeLists.txt` is only ever changed with EDIT FILE edits that add or remove file lines.
- Never invent a GUID, a CMake macro, or a file that already exists and was sent as EXISTING.
