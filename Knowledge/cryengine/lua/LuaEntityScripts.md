# CRYENGINE Lua: entity scripts, events and engine functions
tags: lua, cryengine lua, entity script, scriptbind, OnInit, OnReset, OnUpdate, OnTimer, OnCollision, System, Script, SetTimer, entities.xml, GotoState, States, Client, Server
about: Which Lua events the engine calls, which functions really exist on self / System / Script, and how a script gets registered.
status: names read from the public CRYENGINE 5.x source (EntityScript.cpp, ScriptBind_Entity.cpp, ScriptBind_System.cpp, ScriptBind_Script.cpp, EntityClassRegistry.cpp). Check the user's own engine with search_code for anything not listed
---
**Lua version:** 5.1 style with the standard libraries. New work in 5.7 is normally C++ / Schematyc; Lua entity scripts still load.

**Registration:** the engine reads `entities.xml`: root `<Entities>`, one child per class with `Name` and `Script` (path from Assets). A .lua file that isn't listed does nothing.

**The entity table:** a global table with the class name. `Properties` = editor values. Events are functions on it (or in its `Server` / `Client` tables, then only there). `States = { "Opened", "Closed" }` names state tables with their own events; change with `self:GotoState("Opened")`, ask with `self:IsInState("Opened")` / `self:GetState()`.

**Events it calls:** OnSpawn, OnInit, OnDestroy, OnShutDown, OnReset, OnBeginState, OnEndState, OnUpdate(dt), OnTimer(timerId, ms), OnEvent, OnDamage, OnCollision, OnMove, OnBind, OnBindThis, OnUnBind, OnUnBindThis, OnAnimationEvent, OnPhysicsBreak, OnSoundDone, OnLevelLoaded, OnStartLevel, OnStartGame, OnHidden, OnUnHidden, OnTransformFromEditorDone, OnEnterArea, OnLeaveArea, OnEnterNearArea, OnLeaveNearArea, OnMoveNearArea.

**On self (ScriptBind_Entity):** GetPos, SetPos(vPos), GetWorldPos, SetWorldPos(vPos), GetAngles, SetAngles(vAngles), SetScale(fScale), GetName, SetName, Hide, IsHidden, Activate(bActive), SetScriptUpdateRate(ms), SetTimer(id, ms), KillTimer(id), LoadObject(slot, file), DrawSlot(slot, on), FreeSlot(slot), Physicalize(slot, type, params), DestroyPhysics, EnablePhysics(on), AddImpulse, GetVelocity, StartAnimation, SetMaterial, GetDistance, SetLocalBBox(min, max), RegisterForAreaEvents(on), ActivateOutput, GotoState, IsInState, GetState, DeleteThis.

**System:** Log, LogAlways, LogToConsole, Warning, Error, GetFrameTime, GetCurrTime, GetFrameID, GetEntity(id), GetEntityByName(name), GetEntityIdByName(name), GetEntitiesByClass(class), GetEntitiesInSphere(center, radius), GetEntitiesInSphereByClass, SpawnEntity(params), RemoveEntity(id), IsEditor, IsEditing, GetCVar, SetCVar, ExecuteCommand, ScanDirectory, DrawLabel.

**Script:** LoadScript, ReloadScript, ReloadScripts, UnloadScript, ReloadEntityScript(class), SetTimer(ms, function), SetTimerForFunction, KillTimer(id).

- A position is a table with x, y, z. Copy it field by field to keep it: `local p = { x = v.x, y = v.y, z = v.z }`.
- `OnUpdate` needs `self:Activate(1)`. Without it nothing moves, with no error.
- The two SetTimers differ: `self:SetTimer(id, ms)` calls `OnTimer`; `Script.SetTimer(ms, fn)` calls fn.
- Other names seen in old tutorials (Game.*, HUD.*, AI.*, BasicEntity, Script.ReloadScript of GameSDK files) come from Crytek's GameSDK: they aren't in a template project unless the user's own files have them.
