# Console variables (read/write settings), console commands, logging and warnings
tags: cvar, console variable, console, icvar, getcvar, setfromstring, settings, options menu, executestring, console command, r_vsync, sys_spec, crylog, crylogalways, crywarning, log, warning, print, debug message, warn once
about: Read and change engine settings, run console commands, and log without spamming.
status: built and working in svfire (Components/ConsoleVarNodes.cpp + TimedParticle.cpp (svfire, built and working), trimmed)
---
- Every engine setting is a console variable: gEnv->pConsole->GetCVar("r_VSync") (null if the name is wrong).
- WRITE with SetFromString: ICVar::Set(float)/Set(int) ASSERT when the variable isn't exactly that type. Format numbers with %g so whole numbers stay whole.
- GetString() returns a shared buffer the next call overwrites: copy it right away.
- Commands: gEnv->pConsole->ExecuteString(cmd, false, nextFrame). Use nextFrame = true for level loads / display changes.
- Logging: CryLog("..."), CryLogAlways (shows even with low log verbosity), CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "...") (shows in the editor's console in yellow).
- Warn ONCE (a bool or a set of names already warned about), never every frame.

```cpp
#include <CrySystem/IConsole.h>
#include <CrySystem/ISystem.h>
#include <set>

namespace
{
std::set<string> g_warnedNames;   // each unknown name is warned about once

ICVar* FindVar(const Schematyc::CSharedString& name)
{
    if (gEnv == nullptr || gEnv->pConsole == nullptr || name.empty())
    {
        return nullptr;
    }

    ICVar* pVar = gEnv->pConsole->GetCVar(name.c_str());
    if (pVar == nullptr && g_warnedNames.insert(string(name.c_str())).second)
    {
        CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
            "[Console] there is no setting called '%s'", name.c_str());
    }
    return pVar;
}
}

float GetConsoleNumber(const Schematyc::CSharedString& name)
{
    const ICVar* pVar = FindVar(name);
    return pVar != nullptr ? pVar->GetFVal() : 0.0f;
}

Schematyc::CSharedString GetConsoleText(const Schematyc::CSharedString& name)
{
    const ICVar* pVar = FindVar(name);
    // GetString hands back a shared buffer that the next call overwrites, so
    // it is copied here and never held on to.
    return pVar != nullptr ? Schematyc::CSharedString(pVar->GetString()) : Schematyc::CSharedString();
}

bool SetConsoleNumber(const Schematyc::CSharedString& name, float value)
{
    ICVar* pVar = FindVar(name);
    if (pVar == nullptr)
    {
        return false;
    }

    // %g keeps whole numbers whole, so an integer setting is not handed
    // "2.000000" to parse.
    string text;
    text.Format("%g", value);
    pVar->SetFromString(text.c_str());
    return true;
}

bool RunConsoleCommand(const Schematyc::CSharedString& command, bool nextFrame)
{
    if (gEnv == nullptr || gEnv->pConsole == nullptr || command.empty())
    {
        return false;
    }
    gEnv->pConsole->ExecuteString(command.c_str(), false, nextFrame);
    return true;
}
```
