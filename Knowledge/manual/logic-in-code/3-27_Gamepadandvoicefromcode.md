# 3.27 Gamepad and voice from code
tags: gamepad, and, voice, from, code, logic-in-code, svfire, manual, cryengine
about: Bind pad keys, read the sticks and run voice chat from C++, with no graph.
status: reference (svfire manual v48)
---

# 3.27 Gamepad and voice from code
Bind pad keys, read the sticks and run voice chat from C++, with no graph.

> **Quick start**
> 1. Keys: **RegisterAction** once per name on CInputComponent, then **BindAction** once per key, keyboard and pad.
> 2. A stick as a value: bind **eKI_XI_ThumbLY** to its own name. The callback's value is -1 to 1.
> 3. Stick look settings: **CPlayerMouseYawComponent::SetStickLook** and the rest.
> 4. Voice: call **Nodes::Voice::...** from Components/GlobalNodes.h, named like the nodes.
> 5. Your own network: implement **SimpleVoice::ISimpleVoiceTransport** and install it with SimpleVoice::SetTransport.


> **Tip**
> Graphs and C++ share one action map. A graph can register walkforward for the keyboard, and code can bind the pad to the same name.


> **Common Mistake**
> Calling ReceiveVoicePacket from a network thread. Every Simple Voice call belongs on the game thread: queue packets there and hand them over in an update.


### It works if…

**It works if…**
- The callback runs for both W and the left stick.
- Nodes::Voice::IsVoiceConnected() is true after VoiceJoin.
- Your SendVoicePacket runs about 50 times a second while talking.

*Every setting and node is on the next pages: "3.27 Gamepad and voice from code: in detail".*

## 3.27 Gamepad and voice from code: in detail
Chapter 3.9 registers keys in C++ with the Input component. The same calls take pad keys. Header: <DefaultComponents/Input/InputComponent.h>.

### One action, several keys

```cpp
m_pInputComponent->RegisterAction("player", "walkforward",
    [this](int activationMode, float value)
    {
        HandleInputFlagChange(EInputFlag::MoveForward,
                              (EActionActivationMode)activationMode);
    });
m_pInputComponent->BindAction("player", "walkforward",
                              eAID_KeyboardMouse, EKeyId::eKI_W);
m_pInputComponent->BindAction("player", "walkforward",
                              eAID_XboxPad, EKeyId::eKI_XI_ThumbLUp);
```
BindAction adds one key each time it runs. RegisterAction gives the name its one callback. Since the engine change, registering the same name again only swaps the callback and keeps the keys; the stock code dropped them. BindAction does not register: an unregistered name gives the console warning "Tried to bind input component action ... without registering it first".

| Call | What it does |
| --- | --- |
| RegisterAction(group, name, callback) | Makes the action map and the action if missing, and sets the callback: void(int activationMode, float value). |
| BindAction(group, name, device, keyId, onPress, onRelease, onHold) | Adds a key. Device: eAID_KeyboardMouse, eAID_XboxPad or eAID_PS4Pad. The three bools default to true. Enables the action map. |


### An axis

```cpp
m_pInputComponent->RegisterAction("player", "walk",
    [this](int activationMode, float value)
    {
        m_walkAxis = value;   // -1 back .. 1 forward, 0 at the centre
    });
m_pInputComponent->BindAction("player", "walk", eAID_XboxPad,
                              EKeyId::eKI_XI_ThumbLY,
                              false, false, true);   // hold events only
```
An axis only calls back while it moves. Keep the last value and use it every frame.

### Reading the pad directly
Player Mouse Yaw, Climber, Aim Zoom and Simple UI Menu skip the action map: they are IInputEventListener and look at each SInputEvent. Do the same when a component should work with no binding. Return false, so the event still reaches everyone else.

```cpp
class CMyComponent : public IEntityComponent, public IInputEventListener
{
    virtual void Initialize() override { gEnv->pInput->AddEventListener(this); }
    // RemoveEventListener(this) in OnShutDown and the destructor
    virtual bool OnInputEvent(const SInputEvent& event) override;
    float m_stickX = 0.0f;
};
```

```cpp
bool CMyComponent::OnInputEvent(const SInputEvent& event)
{
    if (!gEnv->IsGameOrSimulation() || event.deviceType != eIDT_Gamepad)
        return false;
    if (event.keyId == eKI_XI_ThumbRX)                  // axis: keep it
        m_stickX = event.value;
    else if (event.keyId == eKI_XI_A && event.state == eIS_Pressed)
        Jump();
    return false;                                      // never eat it
}
```

### The pad settings on svfire components

| Graph | C++ |
| --- | --- |
| Set / Get Stick Look | `void CPlayerMouseYawComponent::SetStickLook(bool v);` `bool CPlayerMouseYawComponent::GetStickLook() const;` |
| Set / Get Stick Yaw Speed | `void SetStickYawSpeed(float v); float GetStickYawSpeed() const;` |
| Set / Get Stick Pitch Speed | `void SetStickPitchSpeed(float v); float GetStickPitchSpeed() const;` |
| Set / Get Stick Dead Zone | `void SetStickDeadZone(float v); float GetStickDeadZone() const;` |
| Get Right Stick X / Y | `float GetStickX() const; float GetStickY() const;` |
| Code only: Climber | `void CClimberComponent::SetKeyboardInput(bool v);` |
| Code only: Aim Zoom | `void CAimZoomComponent::SetAutomaticInput(bool v);` |
| Code only: Simple UI Menu | `void CSimpleUIMenuComponent::SetKeyboardNavigation(bool v);` `void CSimpleUIMenuComponent::SetStartTogglesMenu(bool v);` |

Mouse Yaw is in GameTokenSchematyc/GameTokenSchematyc.h. Every setter has a Get, and every Set goes back when game mode ends (chapter 3.26).

### Voice from code
Every Voice node is a function in **Nodes::Voice**, in Components/GlobalNodes.h, named like the node.

| Graph | C++ (namespace Nodes::Voice) |
| --- | --- |
| Set Mic Enabled | `bool SetMicEnabled(bool enabled); bool IsMicEnabled();` |
| Set Push To Talk | `void SetPushToTalk(bool on); bool IsPushToTalk();` |
| Set Talk Key Down | `void SetTalkKeyDown(bool down);` |


| Graph | C++ (namespace Nodes::Voice) |
| --- | --- |
| Get Mic Level, Is Talking | `float GetMicLevel(); bool IsTalking();` |
| Talk Threshold, Mic Gain | `void SetTalkThreshold(float t); void SetMicGain(float g);` `(and GetTalkThreshold, GetMicGain)` |
| Mic Loopback, device | `bool SetMicLoopback(bool on); string GetMicDeviceName();` |
| Voice Bitrate, packet | `void SetVoiceBitrate(int32 bps); int32 GetVoicePacketSize();` |
| Speakers | `bool SetSpeakerEntity(int32 speakerId, EntityId entity);` `void SetSpeakerVolume(int32 speakerId, float volume);` `void SetSpeakerMuted(int32 speakerId, bool muted);` `bool IsSpeakerTalking(int32 speakerId);` |
| Local test | `void SetVoiceLocalTest(bool on); bool IsVoiceLocalTest();` |
| Built-in UDP | `void SetVoiceId(int32 id); int32 GetVoiceId();` `bool VoiceHost(int32 port);` `bool VoiceJoin(const char* address, int32 port);` `void VoiceDisconnect(); bool IsVoiceConnected();` `int32 GetVoicePeerCount();` |


### Your own network
Simple Voice does all the audio; your code only moves bytes: one packet per 20 ms while sending, about 60 bytes at 24 kbps. The speaker id is any number your network uses for a player, and the first packet makes the speaker. The built-in UDP is itself one of these transports (Components/SimpleVoiceUdp.cpp), so it doubles as an example.

```cpp
#include "Components/SimpleVoice.h"
```

```cpp
class CMyVoiceTransport : public SimpleVoice::ISimpleVoiceTransport
{
public:
    void SendVoicePacket(const uint8* pData, int size) override
    {
        // Send these bytes to the other players as they are, tagged
        // with this player's id. Unreliable / unordered is best.
    }
    void Update() override {}    // optional: poll your network here
};
```

```cpp
SimpleVoice::SetTransport(&m_transport);    // once; not owned
```

```cpp
// Bytes from another player arrived (game thread):
SimpleVoice::ReceiveVoicePacket(theirId, pData, size);
// Optional, 3D at their character:
Nodes::Voice::SetSpeakerEntity(theirId, characterEntityId);
```
When game mode ends the plugin runs SimpleVoice::Reset: mic off, speakers removed, transport kept. Update, Reset and Shutdown are the plugin's to call (GamePlugin.cpp), not yours.

