# 3.26 Every setting from code
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Read and change any Properties setting in C++, and have it put back when game mode ends.
status: reference (svfire manual v48)
---

# 3.26 Every setting from code
Read and change any Properties setting in C++, and have it put back when game mode ends.

> **Quick start**
> 1. Include the component's header, such as **Components/AimZoom.h**.
> 2. Get the component from its entity: **GetComponent<CAimZoomComponent>()**, and check it is not nullptr.
> 3. Change a setting with Set and its Properties name without spaces: **SetZoomFov(15.0f)**.
> 4. Read it with Get: **GetZoomFov()**.
> 5. Leave game mode. Every value you Set is back to its Properties value.


> **Tip**
> Text settings take a plain **"..."**: it turns into a Schematyc::CSharedString by itself, so **SetKeys("use")** just works.


> **Common Mistake**
> Writing the member, **pZoom->m_zoomFov = 15.0f**. It compiles, but nothing remembers the Properties value, so the change outlives the play session and can be saved into the level.


### It works if…

**It works if…**
- The Get returns the value you just Set.
- The change shows in game: a narrower zoom, a faster door.
- After leaving game mode, the Properties panel shows the original value.

*Every setting and node is on the next pages: "3.26 Every setting from code: in detail".*

## 3.26 Every setting from code: in detail
Every Properties setting of the components below has a Set and a Get on the component class. They are the code side of the Set and Get nodes (chapter 4.12). Set > Components (chapter 3.17) writes the property directly and may leave it changed after Esc; these setters always put it back.

```cpp
#include "Components/AimZoom.h"
#include "Components/GlobalNodes.h"
```

```cpp
IEntity* pPlayer = gEnv->pEntitySystem->GetEntity(Nodes::Players::GetLocalPlayer());
CAimZoomComponent* pZoom = pPlayer
    ? pPlayer->GetComponent<CAimZoomComponent>() : nullptr;
if (pZoom != nullptr)
{
    pZoom->SetZoomFov(15.0f);                 // = Set Zoom FOV
    pZoom->SetUseScopeOverlay(false);
    pZoom->SetSightOffset(Vec3(0, 0, 0.1f));
    const float fov = pZoom->GetZoomFov();    // 15 until game mode ends
}
```
An entity that is not the player is found by name: **gEnv->pEntitySystem->FindEntityByName("door1")**.

### How a setting goes back

| Kind of value | How |
| --- | --- |
| Number, bool, enum | CTuningRestore: the first Set remembers the Properties value (chapter 3.16). |
| Text, file name, Vec3 | The component keeps its own copy and a changed flag, put back on the same Reset. |
| Character Select slot | A copy of the whole slot, one per slot number. |


### Names

| Rule | Example |
| --- | --- |
| Set / Get + the Properties name without spaces | Zoom Speed: SetZoomSpeed, GetZoomSpeed |
| A name an action node already uses gets a longer one | Door Locked: SetStartLocked. SetDoorLocked still locks the door now. |
| Enabled gets the component's name | SetZoneEnabled, SetStartEnabled |
| Numbered slots take the number, 1 to 8 | SetSlotTypes(1, "container"), SetCharacterSlot(2, slot) |
| Values out of range are held in it | A negative range or time becomes 0 |
| In the tables, text means Schematyc::CSharedString | Pass "use" or a CSharedString |


### When a change shows

| When | Settings |
| --- | --- |
| Next frame or next check | Most of them: Aim Zoom, Door movement, Debug Log, In Range, Interactive Models (next raycast hit). |
| Next time it is used | Simple UI Menu look and input block (next open), Timed Particle (next Play Particle), AI Spawn Zone spawn settings (next spawn), Simple Audio Sounds File (next play). |
| Only when the game starts | Door Start Open and Locked, In Range Enabled, Character Select Start Character and Load Saved, Skill Points Skills, Start Points and Load Saved, Simple UI Menu Open On Start, Simple Audio Start Sound. |


### Elsewhere
Climber and Climb Point have their Set and Get in chapter 3.25. The components declared in GameTokenSchematyc.h (Simple HUD, Player Abilities, the weapons, the AI and the vehicles) do not all have a Set and Get for every setting yet; chapter 6 lists the ones they have.

### Aim Zoom
All read live: the next frame or the next right-mouse press. **CAimZoomComponent** in **Components/AimZoom.h**.

| Setting | Set | Get |
| --- | --- | --- |
| Zoom FOV | `SetZoomFov(float)` | `GetZoomFov()` |
| Zoom Speed | `SetZoomSpeed(float)` | `GetZoomSpeed()` |
| Automatic Input | `SetAutomaticInput(bool)` | `GetAutomaticInput()` |
| Hold To Zoom | `SetHoldToZoom(bool)` | `GetHoldToZoom()` |
| Camera On Weapon | `SetCameraOnWeapon(bool)` | `GetCameraOnWeapon()` |
| Sight Offset | `SetSightOffset(Vec3)` | `GetSightOffset()` |
| Scale Sensitivity | `SetScaleSensitivity(bool)` | `GetScaleSensitivity()` |
| Use Scope Overlay | `SetUseScopeOverlay(bool)` | `GetUseScopeOverlay()` |
| Boost Detail | `SetBoostDetail(bool)` | `GetBoostDetail()` |
| Action Map | `SetActionMap(text)` | `GetActionMap()` |


### Door
Kind, angle, offsets and time act on the next movement frame. Start Open and Locked are read only when the game starts; during play call OpenDoor() and SetDoorLocked() instead. **CDoorComponent** in **Components/Door.h**.

```cpp
IEntity* pEntity = gEnv->pEntitySystem->FindEntityByName("door1");
if (CDoorComponent* pDoor = pEntity ? pEntity->GetComponent<CDoorComponent>() : nullptr)
{
    pDoor->SetOpenAngle(-110.0f);    // swing the other way
    pDoor->SetOpenTime(0.5f);
    pDoor->SetKeys("use,e");
    pDoor->OpenDoor();
}
```

| Setting | Set | Get |
| --- | --- | --- |
| Door Kind | `SetDoorKind(EDoorKind)` | `GetDoorKind()` |
| Open Angle | `SetOpenAngle(float)` | `GetOpenAngle()` |
| Hinge Offset | `SetHingeOffset(Vec3)` | `GetHingeOffset()` |
| Slide Offset | `SetSlideOffset(Vec3)` | `GetSlideOffset()` |
| Open Time | `SetOpenTime(float)` | `GetOpenTime()` |
| Start Open | `SetStartOpen(bool)` | `GetStartOpen()` |
| Locked | `SetStartLocked(bool)` | `GetStartLocked()` |
| Auto Close | `SetAutoClose(float)` | `GetAutoClose()` |
| Listen To Raycast | `SetListenToRaycast(bool)` | `GetListenToRaycast()` |
| Auto Toggle | `SetAutoToggle(bool)` | `GetAutoToggle()` |
| Raycast Name | `SetRaycastName(text)` | `GetRaycastName()` |
| Keys | `SetKeys(text)` | `GetKeys()` |
| Range Target | `SetRangeTarget(text)` | `GetRangeTarget()` |
| Use Range | `SetUseRange(float)` | `GetUseRange()` |
| Locked right now | `SetDoorLocked(bool)` | `IsDoorLocked()` |


### Entity Type and Interactive Models
Interactive Models takes the slot number, 1 to 8; a wrong number logs a warning and changes nothing. A change counts from the next raycast hit. **CEntityTypeComponent, CInteractiveModelsComponent** in **Components/EntityType.h**.

```cpp
pModels->SetSlotModels(1, "chest_small,chest_big");
pModels->SetSlotTypes(1, "container");
Schematyc::CSharedString types = pModels->GetSlotTypes(1);
```

| Setting | Set | Get |
| --- | --- | --- |
| Types | `SetTypes(text)` | `GetTypes()` |
| Models 1 to 8 | `SetSlotModels(slot, text)` | `GetSlotModels(slot)` |
| Types 1 to 8 | `SetSlotTypes(slot, text)` | `GetSlotTypes(slot)` |


### Character Select
A character slot is Set and Got whole: get it, change its fields, Set it back. Changing the slot being worn shows on the next Apply Character. **CCharacterSelectComponent** in **Components/CharacterSelect.h**.

```cpp
SCharacterSlot knight = pSelect->GetCharacterSlot(2);
knight.health = 150.0f;
knight.folderTo = "knight";
pSelect->SetCharacterSlot(2, knight);
pSelect->ApplyCharacterIndex(2);
```

| Setting | Set | Get |
| --- | --- | --- |
| Character 1 to 8 | `SetCharacterSlot(index,` `SCharacterSlot)` | `GetCharacterSlot(index)` |
| Start Character | `SetStartCharacter(text)` | `GetStartCharacter()` |
| Save Token | `SetSaveToken(text)` | `GetSaveToken()` |
| Load Saved At Start | `SetLoadSavedAtStart(bool)` | `GetLoadSavedAtStart()` |


### Simple UI Menu
Layout and atlas swap on the next frame, Toggle Key and Keyboard Navigation on the next key, the rest when the menu next opens. **CSimpleUIMenuComponent** in **Components/SimpleUIMenu.h**.

```cpp
pMenu->SetLayoutFile("Textures/UI/pause.menu.xml");
pMenu->SetBlurBackground(true);
pMenu->SetBlurAmount(0.8f);           // held to 0..1
pMenu->ShowMenu();
```

| Setting | Set | Get |
| --- | --- | --- |
| Layout File | `SetLayoutFile(text)` | `GetLayoutFile()` |
| Atlas File | `SetAtlasFile(text)` | `GetAtlasFile()` |
| Toggle Key | `SetToggleKey(text)` | `GetToggleKey()` |
| Open On Start | `SetOpenOnStart(bool)` | `GetOpenOnStart()` |
| Keyboard Navigation | `SetKeyboardNavigation(bool)` | `GetKeyboardNavigation()` |
| Show Cursor | `SetShowCursor(bool)` | `GetShowCursor()` |
| Block Player Input | `SetBlockPlayerInput(bool)` | `GetBlockPlayerInput()` |
| Input Action Map | `SetInputActionMap(text)` | `GetInputActionMap()` |
| Second Input Action Map | `SetSecondInputActionMap(` `text)` | `GetSecondInputActionMap()` |
| Hide HUD While Open | `SetHideHUDWhileOpen(bool)` | `GetHideHUDWhileOpen()` |
| Blur Background | `SetBlurBackground(bool)` | `GetBlurBackground()` |
| Blur Amount | `SetBlurAmount(float)` | `GetBlurAmount()` |
| Color Look | `SetColorLook(bool)` | `GetColorLook()` |
| Look Brightness | `SetLookBrightness(float)` | `GetLookBrightness()` |
| Look Contrast | `SetLookContrast(float)` | `GetLookContrast()` |
| Look Saturation | `SetLookSaturation(float)` | `GetLookSaturation()` |


### Debug Log
All picked up on the next frame. Set Position and Set Text Size now go back at Esc as well. **CDebugLogComponent** in **Components/UIDebugLog.h**.

```cpp
pLog->SetVisibleLines(20);
pLog->SetLineLifetime(5.0f);
pLog->SetColor(ColorF(0.4f, 1.0f, 0.4f, 1.0f));   // R, G, B and A at once
```

| Setting | Set | Get |
| --- | --- | --- |
| Position X, Position Y | `SetPositionX(float)` `SetPositionY(float)` `SetPosition(x, y)` | `GetPositionX()` `GetPositionY()` |
| Text Size | `SetTextSize(float)` | `GetTextSize()` |
| Line Spacing | `SetLineSpacing(float)` | `GetLineSpacing()` |
| Visible Lines | `SetVisibleLines(int)` | `GetVisibleLines()` |
| Max Lines | `SetMaxLines(int)` | `GetMaxLines()` |
| Scroll Speed | `SetScrollSpeed(float)` | `GetScrollSpeed()` |
| Line Lifetime | `SetLineLifetime(float)` | `GetLineLifetime()` |
| Collapse Repeats | `SetCollapseRepeats(bool)` | `GetCollapseRepeats()` |
| Fade Old Lines | `SetFadeOldLines(bool)` | `GetFadeOldLines()` |
| Show Background | `SetShowBackground(bool)` | `GetShowBackground()` |
| Draw In Editor | `SetDrawInEditor(bool)` | `GetDrawInEditor()` |
| Color R, G, B, A | `SetColorR(float) ...` `SetColor(ColorF)` | `GetColorR() ...` `GetColor()` |


### AI Spawn Zone
Spawn settings count from the next spawn; a group already out keeps what it has. Claim Radius counts the next time an AI looks for its team. **CAISpawnZoneComponent** in **Components/AISpawnZone.h**.

```cpp
pZone->SetAIClass("BasicAI");
pZone->SetSpawnCount(6);
pZone->SetZoneTeam(EGameplayTeam::Team2);
pZone->SpawnAIGroup();
```

| Setting | Set | Get |
| --- | --- | --- |
| Enabled | `SetZoneEnabled(bool)` | `GetZoneEnabled()` |
| Team | `SetZoneTeam(EGameplayTeam)` | `GetZoneTeam()` |
| Claim Radius | `SetClaimRadius(float)` | `GetClaimRadius()` |
| AI Class | `SetAIClass(const char*)` | `GetAIClass()` |
| Count | `SetSpawnCount(int)` | `GetSpawnCount()` |
| Spawn Radius | `SetSpawnRadius(float)` | `GetSpawnRadius()` |
| Spawn Distance | `SetSpawnDistance(float)` | `GetSpawnDistance()` |
| Despawn Distance | `SetDespawnDistance(float)` | `GetDespawnDistance()` |
| Debug Logging | `SetDebugLogging(bool)` | `GetDebugLogging()` |


### In Range
All read on the next check. Enabled is only the starting value; SetInRangeEnabled turns checks on and off during play. **CInRangeComponent** in **Components/InRange.h**.

```cpp
pRange->SetRange(4.0f);
pRange->SetLineOfSight(true);
float distance = pRange->GetDistance();
```

| Setting | Set | Get |
| --- | --- | --- |
| Target Name | `SetTargetName(text)` | `GetTargetName()` |
| Range | `SetRange(float)` | `GetRange()` |
| Check Interval | `SetCheckInterval(float)` | `GetCheckInterval()` |
| Line Of Sight | `SetLineOfSight(bool)` | `GetLineOfSight()` |
| Eye Height | `SetEyeHeight(float)` | `GetEyeHeight()` |
| Target Height | `SetTargetHeight(float)` | `GetTargetHeight()` |
| Max Look Angle | `SetMaxLookAngle(float)` | `GetMaxLookAngle()` |
| Enabled | `SetStartEnabled(bool)` | `GetStartEnabled()` |
| Checking right now | `SetInRangeEnabled(bool)` | `IsInRangeEnabled()` |


### Skill Points
Skills, Start Points and Load Saved At Start are read when a game starts; Max Per Skill on the next Spend Point; Save To Tokens and Token Prefix on the next change. **CSkillPointsComponent** in **Components/SkillPoints.h**.

| Setting | Set | Get |
| --- | --- | --- |
| Skills | `SetSkills(text)` | `GetSkills()` |
| Start Points | `SetStartPoints(int)` | `GetStartPoints()` |
| Max Per Skill | `SetMaxPerSkill(int)` | `GetMaxPerSkill()` |
| Save To Tokens | `SetSaveToTokens(bool)` | `GetSaveToTokens()` |
| Load Saved At Start | `SetLoadSavedAtStart(bool)` | `GetLoadSavedAtStart()` |
| Token Prefix | `SetTokenPrefix(text)` | `GetTokenPrefix()` |


### Timed Particle and Simple Audio
Timed Particle changes count from the next Play Particle; copies already playing keep theirs. Sounds File is used by the next play; Start Sound only when gameplay starts. **CTimedParticleComponent,** **CSimpleAudioComponent** in **Components/TimedParticle.h, SimpleAudio.h**.

```cpp
pFlash->SetEffect("particles/rifle_flash.pfx");   // your effect
pFlash->SetOffset(Vec3(0, 1.2f, 0.05f));
pFlash->PlayParticle();
```

| Setting | Set | Get |
| --- | --- | --- |
| Effect | `SetEffect(const char*)` | `GetEffect()` |
| Duration | `SetDuration(float)` | `GetDuration()` |
| Offset | `SetOffset(Vec3)` | `GetOffset()` |
| Follow Entity | `SetFollowEntity(bool)` | `GetFollowEntity()` |
| Sounds File | `SetSoundsFile(text)` | `GetSoundsFile()` |
| Start Sound | `SetStartSound(text)` | `GetStartSound()` |


