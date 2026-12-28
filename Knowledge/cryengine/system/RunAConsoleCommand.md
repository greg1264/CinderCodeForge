# Run a console command from code
tags: console command, executestring, map, quit, cvar, addcommand, load level, exec, r_ command, another level, change level from code
about: Do what typing into the console does, and add your own commands.
status: names checked against the CRYENGINE 5.7 headers (IConsole.h); written for this note, not run in a game
---
```cpp
gEnv->pConsole->ExecuteString("map MyLevel s", false, true);     // silent, deferred to the next frame
gEnv->pConsole->ExecuteString("quit", false, true);

static void CmdGiveAmmo(IConsoleCmdArgs* pArgs)
{
	const int amount = pArgs->GetArgCount() > 1 ? atoi(pArgs->GetArg(1)) : 10;   // GetArg(0) is the command
	CryLogAlways("ammo +%d", amount);
}
REGISTER_COMMAND("give_ammo", CmdGiveAmmo, VF_NULL, "give_ammo [amount]");        // once, e.g. in the plugin's Initialize
gEnv->pConsole->RemoveCommand("give_ammo");                                        // when the plugin goes
```

- `map` and `quit` from inside a component always deferred (third argument true). Otherwise the level goes away while your function is still running in it.
- In Sandbox `map` doesn't do what it does in the game .exe. Check `gEnv->IsEditor()` first.
- A command registered twice gives a warning, one left behind after the plugin is gone crashes when typed.
- For reading and setting values see cryengine/data/ConsoleVariables.
