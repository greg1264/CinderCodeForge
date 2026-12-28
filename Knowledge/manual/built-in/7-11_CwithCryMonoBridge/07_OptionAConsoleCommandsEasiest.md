# 7.11 C# with CryMonoBridge: Option A: console commands (easiest)
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: Each side registers a console command, and the other side runs it by name.
status: reference (svfire manual v48)
---
### Option A: console commands (easiest)
Each side registers a console command, and the other side runs it by name. You don't need any bridge internals. Use it for events, not every-frame data, because everything travels as text.
**C++ calls C#.** In C#, any public static method with this attribute becomes a command. The bridge scans your code for it on load.

```cpp
using CryEngine;
using CryEngine.Attributes;
```

```cpp
public static class MyCommands
{
    [ConsoleCommand("cs_hello", 0, "Handled in C#")]
    public static void Hello(params string[] args)
    {
        // args[0] is the command name, args[1] is the first argument
        Log.Always("C# got: " + (args.Length > 1 ? args[1] : "(none)"));
    }
}
```

```cpp
// Anywhere in your C++ plugin:
gEnv->pConsole->ExecuteString("cs_hello 42");
```
**C# calls C++.** Register a command in the plugin's Initialize; in svfire that is CGamePlugin::Initialize in GamePlugin.cpp (chapter 3.2):

```cpp
#include <CrySystem/IConsole.h>
#include <CrySystem/ConsoleRegistration.h>      // REGISTER_COMMAND
#include <CryGame/IGameFramework.h>
#include <CryGame/IGameTokens.h>
```

```cpp
static void CmdGtSet(IConsoleCmdArgs* pArgs)
{
    if (pArgs->GetArgCount() < 3) return;           // gt_set <token> <value>
    const float value = static_cast<float>(atof(pArgs->GetArg(2)));
    if (IGameTokenSystem* pTokens = gEnv->pGameFramework->GetIGameTokenSystem())
        pTokens->SetOrCreateToken(pArgs->GetArg(1), TFlowInputData(value));
}
```

```cpp
// in Initialize():
REGISTER_COMMAND("gt_set", CmdGtSet, VF_NULL, "gt_set <token> <value>");
```

```cpp
// From C#:
ConsoleCommand.Execute("gt_set Player.Health 75");
```
