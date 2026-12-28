# 3.25 Climbing from code
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: The same climbing in C++: grab, move, let go, change settings, and hear every signal.
status: reference (svfire manual v48)
---

# 3.25 Climbing from code
The same climbing in C++: grab, move, let go, change settings, and hear every signal.

> **Quick start**
> 1. Include **Components/Climb.h**.
> 2. Get the Climber from the player: **GetComponent<CClimberComponent>()**, and check it is not nullptr.
> 3. Call **TryGrab()**, **PullUp()**, **Drop()** or **ClimbMove(right, up)**, the same as the nodes.
> 4. Change a setting with its setter, such as **SetGrabDistance(1.2f)**. It goes back when game mode ends.
> 5. Hear the signals: derive from **IClimbListener**, override the ones you need, and call **ClimbSignals::AddListener(this)**.


> **Tip**
> **CClimbPointComponent::GetAll()** lists every Climb Point in the level, and **Find(id)** gets the one on an entity: no entity search needed.


> **Common Mistake**
> Forgetting **ClimbSignals::RemoveListener(this)** in the destructor. The list keeps the pointer, so the next climb signal calls an object that is gone and the game crashes.


### It works if…

**It works if…**
- TryGrab() returns true and your OnLedgeGrabbed() runs on the next frame.
- IsClimbing() stays true until OnPullUpDone(), OnLadderExited() or OnClimbDropped().
- A value you Set is back to its Properties value after leaving game mode.

*Every setting and node is on the next pages: "3.25 Climbing from code: in detail".*

## 3.25 Climbing from code: in detail
Every graph piece of chapter 1.17 has a C++ call, on CClimberComponent or CClimbPointComponent in Components/Climb.h. Chapter 6.11 lists every node with its full signature.

| Graph | C++ |
| --- | --- |
| Try Grab | `bool CClimberComponent::TryGrab();` |
| Pull Up | `bool CClimberComponent::PullUp();` |
| Drop | `bool CClimberComponent::Drop();` |
| Climb Move | `void CClimberComponent::ClimbMove(float right,` `float up);` |
| Can Grab | `bool CClimberComponent::CanGrab(` `Schematyc::ExplicitEntityId& climbPoint);` |
| Is Climbing | `bool CClimberComponent::IsClimbing() const;` |
| Get Climb State | `EClimbState CClimberComponent::GetClimbState() const;` |
| Get Climb Point | `Schematyc::ExplicitEntityId` `CClimberComponent::GetClimbPoint() const;` |
| Set / Get Grab Distance and the rest | `void CClimberComponent::SetGrabDistance(float v);` `float CClimberComponent::GetGrabDistance() const;` |
| Set / Get Climb Width and the rest | `void CClimbPointComponent::SetClimbWidth(float v);` `float CClimbPointComponent::GetClimbWidth() const;` |
| Signals: Ledge Grabbed and the rest | `struct IClimbListener;` `ClimbSignals::AddListener(this);` |


### Code only: no node
These are public, so C++ can call them, but no node runs them.

| C++ | What it does |
| --- | --- |
| `static const std::vector<CClimbPointComponent*>&` `CClimbPointComponent::GetAll();` | Every Climb Point that exists right now. |
| `static CClimbPointComponent*` `CClimbPointComponent::Find(EntityId entityId);` | The Climb Point on that entity, or nullptr. |
| `Matrix34 GetFrame() const;` `Vec3 ToLocal(const Vec3& world) const;` `Vec3 ToWorld(const Vec3& local) const;` | The point's frame: origin and yaw only, so a tilted entity still climbs upright. ToWorld turns an offset into a world position. |
| `Quat GetFacing() const;` | The rotation of a climber facing into the wall. |
| `float GetHalfWidth() const;` `float GetLowestFeetZ() const;` | Half of Width. The lowest the feet go on a ladder, or the hang height on a ledge. |


### Grabbing and moving
Get the Climber from the player. The calls act at once and return false when they cannot: nothing in reach, not climbing, or Allow Climb Over off.

```cpp
#include "Components/Climb.h"
#include "Components/GlobalNodes.h"
```

```cpp
IEntity* pPlayer = gEnv->pEntitySystem->GetEntity(Nodes::Players::GetLocalPlayer());
CClimberComponent* pClimber = pPlayer
    ? pPlayer->GetComponent<CClimberComponent>() : nullptr;
if (pClimber != nullptr)
{
    Schematyc::ExplicitEntityId point;
    if (pClimber->CanGrab(point))           // point: what Try Grab would take
        pClimber->TryGrab();
```

```cpp
    pClimber->ClimbMove(1.0f, 0.0f);        // shimmy right until...
    pClimber->ClimbMove(0.0f, 0.0f);        // ...this: 0 hands back to the keys
```

```cpp
    if (pClimber->GetClimbState() == EClimbState::Hanging)
        pClimber->PullUp();                 // false when Allow Climb Over is off
}
```
Climb Move holds its value until the next call, like the node. While it is not 0 it wins over the keys.

### Hearing the signals
Each signal goes to the climber's graph first, then to the listeners: every one added with no entity, or with this climber. The signals go out on the Climber's next update, never from inside TryGrab() or the other calls, so a listener may call them back safely.

```cpp
class CClimbAnimations : public IClimbListener
{
public:
    explicit CClimbAnimations(EntityId playerId)
    {
        ClimbSignals::AddListener(this, playerId);   // only this climber
    }
    ~CClimbAnimations() { ClimbSignals::RemoveListener(this); }
```

```cpp
    void OnLedgeGrabbed(EntityId climber, const SLedgeGrabbedSignal& s) override
    {
        const EntityId pointId = static_cast<EntityId>(s.climbPoint);
        CryLogAlways("hanging from %u", pointId);
    }
    void OnPullUpStarted(EntityId climber, const SPullUpStartedSignal& s) override
    {
        // s.fromLadder: off the top of a ladder, else up from a ledge
    }
    void OnClimbMoveChanged(EntityId climber, const SClimbMoveChangedSignal& s) override
    {
        // s.moving, s.right and s.up: -1, 0 or 1
    }
};
```

| Listener call | Signal, and what it carries |
| --- | --- |
| OnLedgeGrabbed | Ledge Grabbed: climbPoint |
| OnLadderEntered | Ladder Entered: climbPoint |
| OnPullUpStarted | Pull Up Started: climbPoint, fromLadder |
| OnPullUpDone | Pull Up Done: climbPoint |
| OnClimbDownStarted | Climb Down Started: climbPoint, toLadder |
| OnLadderExited | Ladder Exited: climbPoint |
| OnClimbDropped | Climb Dropped: climbPoint |
| OnClimbMoveChanged | Climb Move Changed: moving, right, up |

Override only the ones you need; the rest do nothing. The same listener added twice with the same entity is kept once, and a listener may add or remove listeners, itself too, while it is being called.

### Climb Points from code

```cpp
// Close every ladder while the alarm is on
for (CClimbPointComponent* pPoint : CClimbPointComponent::GetAll())
{
    if (pPoint->GetClimbMode() == EClimbMode::Ladder)
        pPoint->SetClimbPointEnabled(false);   // anyone on it drops
}
```

```cpp
// Where would the feet hang on this ledge?
if (CClimbPointComponent* pLedge = CClimbPointComponent::Find(ledgeId))
{
    const Vec3 hang = pLedge->ToWorld(pLedge->GetHangOffset());
}
```

### Settings in play
Each setting has a Set and a Get node, and the same pair in C++. A change made in game mode goes back when game mode ends. Values below 0 become 0, and Grab Angle stays between 0 and 180. A public member you write yourself, such as m_grabDistance, is not put back.

| Setting | C++ (CClimberComponent) |
| --- | --- |
| Enabled | `SetClimberEnabled(bool) / GetClimberEnabled()` |
| Auto Grab Ledges | `SetAutoGrabLedges(bool) / GetAutoGrabLedges()` |
| Auto Grab On Ground | `SetAutoGrabOnGround(bool) / GetAutoGrabOnGround()` |
| Keyboard Input | `SetKeyboardInput(bool) / GetKeyboardInput()` |
| Block Action Map | `SetBlockActionMap(const Schematyc::CSharedString&)` `/ GetBlockActionMap()` |
| Grab Distance, Grab Angle | `SetGrabDistance(float), SetGrabAngle(float)` `and their Gets` |
| Attach Time | `SetAttachTime(float) / GetAttachTime()` |
| Shimmy Speed, Ladder Speed | `SetShimmySpeed(float), SetLadderSpeed(float)` `and their Gets` |
| Climb Over Time, Climb Down Time | `SetClimbOverTime(float), SetClimbDownTime(float)` `and their Gets` |
| Up Climbs Over, Down Exits Ladder | `SetUpClimbsOver(bool), SetDownExitsLadder(bool)` `and their Gets` |
| Regrab Delay | `SetRegrabDelay(float) / GetRegrabDelay()` |
| Freeze Mouse Yaw | `SetFreezeMouseYaw(bool) / GetFreezeMouseYaw()` |
| Keep Collider | `SetKeepCollider(bool) / GetKeepCollider()` |
| Debug Draw | `SetClimberDebugDraw(bool) / GetClimberDebugDraw()` |

Freeze Mouse Yaw takes effect at once, even mid climb. Keep Collider and Block Action Map take effect at the next grab.

| Setting | C++ (CClimbPointComponent) |
| --- | --- |
| Enabled | `SetClimbPointEnabled(bool) / GetClimbPointEnabled()` |
| Climb Mode | `SetClimbMode(EClimbMode) / GetClimbMode()` |
| Width, Height | `SetClimbWidth(float), SetClimbHeight(float)` `and their Gets` |
| Hang Offset, Climb Over Offset | `SetHangOffset(const Vec3&), SetClimbOverOffset(const Vec3&)` `and their Gets` |
| Allow Climb Over, Allow Climb Down | `SetAllowClimbOver(bool), SetAllowClimbDown(bool)` `and their Gets` |
| Debug Draw | `SetClimbPointDebugDraw(bool) / GetClimbPointDebugDraw()` |


### What happens underneath

| Part | What it does |
| --- | --- |
| Finding | Each enabled, visible Climb Point is checked: the feet within Width plus Grab Distance along the edge, within Grab Distance of the hang spot (on a ladder, the nearest point on it), and the body within Grab Angle of facing it. The nearest wins. Within Grab Distance of the climb over spot, from on top, climbs down: Try Grab only. |
| Auto grab | Every frame while not climbing: ledges only, in the air, or on the ground with Auto Grab On Ground. A ledge let go of is skipped from the ground until it is out of reach. |
| Physics | Keep Collider: pe_player_dynamics bActive 0, and a zero pe_action_move each frame so nothing drifts; the capsule moves with SetPos. Off: EnablePhysics(false). Both are put back at the end, with the body stood upright. |
| Input | Block Action Map through SimpleUIMenu::HoldInputOff, the same hold menus and the Input nodes use; skipped when someone else already holds it. Keys come from an IInputEventListener that never eats them. Mouse yaw stops through Player Mouse Yaw's SetZoomSensitivityScale(0). |
| Pull up | Up first for 60% of Climb Over Time, then forward; climbing down is the reverse. A ray from 1 m above to 1.5 m below the spot (terrain, static and rigid, skipping the player) finds the floor; the feet end 0.05 m above it. |
| Signals | Queued, then sent on the next update: to the graph, then to ClimbSignals listeners. |
| Game mode | Entering or leaving ends any climb with no signal, and clears keys and timers. Leaving puts every Set back. |
| Files | Components/Climb.h/.cpp, built on its own (NoUberFile). Uses SimpleUIMenu.h for the input hold and GameTokenSchematyc.h for Player Mouse Yaw. |


