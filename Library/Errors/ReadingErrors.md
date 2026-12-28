# Reading Visual Studio errors: which one to fix first
tags: errors, build errors, error list, output window, first error, fix first, which error, build failed, many errors, f1, error code, compiler error, linker error, warning, how to read errors
about: Where to find the real error, which one to fix first, and what the letters in the code mean.
status: reference (explanation of the Visual Studio message, not compiled code)
---
- Fix the FIRST error first, then build again. One mistake (a missing `;` or include) can cause dozens of later errors that disappear by themselves.
- The Error List window sorts and can hide the first error; the Output window (View > Output, "Show output from: Build") shows them in the real order with the file and line.
- Click an error code (like C2065) in the Output window and press F1 to open Microsoft's page for it.
- The line shown is where the compiler NOTICED the problem. For syntax errors the real mistake is often a line or two above (or at the end of the previous class/header).

What the letters mean:
- `C1xxx` fatal compiler error: the compiler stopped (include not found, precompiled header, end of file).
- `C2xxx`-`C3xxx`, `C7xxx` compiler errors: your C++ code (names, types, syntax).
- `C4xxx`-`C5xxx` compiler warnings: it builds, but something looks wrong (C4430 is the exception: it's an error).
- `LNKxxxx` linker: everything compiled, but pieces don't fit together (missing function bodies, locked .dll, wrong libraries).
- `MSBxxxx` MSBuild: the build system itself (toolset not installed, a custom command failed, a file locked).
- `CSxxxx` C# compiler errors (your WinForms / tool projects).

Compiled fine but the LINKER fails? Look for: a function declared but never written, a .cpp missing from CMakeLists.txt, or the Sandbox editor still holding your .dll (LNK1168).
