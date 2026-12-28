# 3.25 Climbing from code: Hearing the signals
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: Each signal goes to the climber's graph first, then to the listeners: every one added with no entity, or with this climber.
status: reference (svfire manual v48)
---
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
