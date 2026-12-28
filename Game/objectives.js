// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// The coding objectives of "Broken Build". To change one, or add one, this is the file.
//   code   the file the player sees. ⟦start text→answer⟧ is a part the player types (easy mode shows the answer).
//   decl   what the compiler already knows (classes, functions, members). Not shown.
//   names  shown as "You can use", so hard mode is about C++ and not about guessing names.
//   test   runs the code like a unit test. Return a text when it builds but does the wrong thing. mk() = a fresh run.
//   info   optional line for the build output (values that really change the game).
// The level that goes with objective n is section n in levels.js.
(function (root) {
'use strict';
const ZONES = [
  { name: 'Boot Bay', from: 1 }, { name: 'Lift Shaft', from: 6 }, { name: 'The Smithy', from: 12 },
  { name: 'Firing Range', from: 18 }, { name: 'Night Yard', from: 24 }, { name: 'The Core', from: 30 },
];

const O = [];
const add = o => { o.n = O.length + 1; O.push(o); };
const near = (a, b) => Math.abs(a - b) < 1e-4;

// ------------------------------------------------------------------ 1-5 Boot Bay: moving
add({
  title: 'Wake up', file: 'Player.cpp',
  goal: 'Your legs have no power. One character is missing in this file.',
  use: 'Walk to the right: D or Right arrow',
  teach: 'Every statement in C++ ends with a semicolon ;',
  names: ['m_canMove'],
  decl: 'class CPlayer { public: void Start(); bool m_canMove = false; };',
  code: `void CPlayer::Start()
{
    ⟦m_canMove = true→m_canMove = true;⟧
}`,
  test(mk) { const r = mk(); r.call('Start'); return r.get('m_canMove') ? null : 'It builds, but m_canMove is still false.'; },
});
add({
  title: 'Run', file: 'Player.cpp',
  goal: 'Holding Shift should set speed to m_runSpeed. Right now the line only compares the two.',
  use: 'The tiles ahead fall when you step on them. Hold Shift and run across',
  teach: '= puts a value in a variable. == asks if two values are the same, and changes nothing.',
  names: ['speed', 'm_runSpeed', 'm_walkSpeed'],
  decl: 'class CPlayer { public: void UpdateSpeed(); void SetSpeed(float s); float m_walkSpeed = 4.0f; float m_runSpeed = 8.0f; bool m_shiftHeld = false; };',
  code: `void CPlayer::UpdateSpeed()
{
    float speed = m_walkSpeed;
    if (m_shiftHeld)
    {
        ⟦speed == m_runSpeed;→speed = m_runSpeed;⟧
    }
    SetSpeed(speed);
}`,
  test(mk) {
    const r = mk(); r.set('m_shiftHeld', true).call('UpdateSpeed'); const run = r.last('SetSpeed')[0];
    if (near(run, 4)) return 'It builds, but with Shift held the speed is still the walk speed. == only compares.';
    if (!near(run, 8)) return 'It builds, but with Shift held the speed is ' + run + ', not m_runSpeed (8).';
    r.set('m_shiftHeld', false).call('UpdateSpeed'); return near(r.last('SetSpeed')[0], 4) ? null : 'Now you always run, even without Shift.';
  },
});
add({
  title: 'Jump', file: 'Player.cpp',
  goal: 'When you press jump, velocity.z (up) must become m_jumpSpeed. Write that line.',
  use: 'Jump the pits: Space. Run first for the wide one',
  teach: 'velocity is a Vec3. The dot picks one part of it: velocity.x, velocity.y or velocity.z. In CRYENGINE z is up.',
  names: ['velocity.z', 'm_jumpSpeed'],
  decl: 'class CPlayer { public: void UpdateJump(); bool IsOnGround() const; Vec3 velocity; float m_jumpSpeed = 7.0f; bool m_jumpPressed = false; };',
  code: `void CPlayer::UpdateJump()
{
    if (m_jumpPressed && IsOnGround())
    {
        ⟦→velocity.z = m_jumpSpeed;⟧
    }
}`,
  test(mk) {
    const r = mk(); r.host.IsOnGround = true; r.set('m_jumpPressed', true).call('UpdateJump'); const v = r.get('velocity');
    if (v.z === 0 && (v.x || v.y)) return 'It builds, but you fly sideways. Up is z.';
    if (!(v.z > 0)) return v.z < 0 ? 'It builds, but the jump goes down.' : 'It builds, but nothing happens on jump: velocity.z is still 0.';
    return near(v.z, 7) ? null : 'It builds, but velocity.z is ' + v.z + ' and should be m_jumpSpeed (7).';
  },
});
add({
  title: 'Tune the jump', file: 'Player.h',
  goal: 'The wall is 2 m high and live wires hang above it. Pick a m_jumpSpeed that clears the wall but not the wires. Jump height = speed x speed / 50. Aim for 2.2 m to 2.6 m.',
  use: 'Jump over the wall, under the wires',
  teach: 'A decimal number is a float: 11.0f. The f belongs to the number.',
  names: ['m_jumpSpeed'],
  decl: '',
  code: `class CPlayer
{
private:
    float m_walkSpeed = 4.0f;
    float m_runSpeed  = 8.0f;
    float m_jumpSpeed = ⟦7.0f→11.0f⟧;   // m/s, straight up
};`,
  test(mk) { const v = mk().get('m_jumpSpeed'); return !(v > 0) ? 'It builds, but with a speed of ' + v + ' you never leave the ground.' : v > 40 ? 'It builds, but ' + v + ' m/s would put you through the roof. Try something under 40.' : null; },
  info: r => { const v = r.get('m_jumpSpeed'); return 'jump height is now ' + (v * v / 50).toFixed(2) + ' m'; },
});
add({
  title: 'Open the door', file: 'DoorSwitch.cpp',
  goal: 'The switch talks to its door the wrong way. m_pDoor is a pointer.',
  use: 'Go through the door',
  teach: 'The p in m_pDoor means pointer (CDoor*). A pointer uses the arrow -> to reach its functions. A plain object uses the dot.',
  names: ['m_pDoor', 'Open()'],
  decl: 'class CDoor { public: void Open(); void Close(); }; class CDoorSwitch { public: void OnUse(); CDoor* m_pDoor; };',
  code: `void CDoorSwitch::OnUse()
{
    ⟦m_pDoor.Open();→m_pDoor->Open();⟧
}`,
  test(mk) { const r = mk(); r.call('OnUse'); return r.count('Close') ? 'It builds, but it closes the door.' : r.count('Open') ? null : 'It builds, but the door never gets the Open call.'; },
});

// ------------------------------------------------------------------ 6-11 Lift Shaft: doors, ladders, platforms
add({
  title: 'The locked door', file: 'LockedDoor.cpp',
  goal: 'Open the door only for a player who has the key. Ask pPlayer with HasKey().',
  use: 'Get the key from the ledge above, mind the hammer, then press E at the door',
  teach: 'if (question) runs the next line only when the answer is true. A function that returns bool can be the question.',
  names: ['pPlayer', 'HasKey()'],
  decl: 'class CPlayer { public: bool HasKey() const; }; class CLockedDoor { public: void OnUse(CPlayer* pPlayer); void Open(); void PlayDenied(); };',
  code: `void CLockedDoor::OnUse(CPlayer* pPlayer)
{
    if (⟦→pPlayer->HasKey()⟧)
        Open();
    else
        PlayDenied();
}`,
  test(mk) {
    const r = mk(), p = r.stub('CPlayer'); r.host.HasKey = false; r.call('OnUse', p); if (r.count('Open')) return 'It builds, but the door opens for everybody, key or not.';
    r.clear(); r.host.HasKey = true; r.call('OnUse', p); return r.count('Open') ? null : 'It builds, but the door stays shut even with the key.';
  },
});
add({
  title: 'Climb the ladder', file: 'Ladder.cpp',
  goal: 'The climb speed is the input times m_climbSpeed. The operator between them is gone.',
  use: 'Climb: hold W or Up on the ladder. Wait for the steam',
  teach: 'C++ needs * to multiply. Two names next to each other mean nothing.',
  names: ['velocity.z', 'm_climbInput', 'm_climbSpeed'],
  decl: 'class CLadder { public: void UpdateClimb(Vec3& velocity); float m_climbInput = 0.0f; float m_climbSpeed = 4.0f; };',
  code: `void CLadder::UpdateClimb(Vec3& velocity)
{
    // m_climbInput: 1 = up, -1 = down, 0 = hold still
    ⟦velocity.z = m_climbInput m_climbSpeed;→velocity.z = m_climbInput * m_climbSpeed;⟧
}`,
  test(mk) {
    const go = i => { const r = mk(), v = Cpp.vec(); r.set('m_climbInput', i).call('UpdateClimb', v); return v.z; };
    if (!near(go(0), 0)) return 'It builds, but you climb without pressing anything.';
    if (!near(go(1), 4)) return 'It builds, but holding up gives a speed of ' + go(1) + ' and it should be 4.';
    return near(go(-1), -4) ? null : 'It builds, but you can not climb down.';
  },
});
add({
  title: 'The runaway platform', file: 'Platform.cpp',
  goal: 'The platform turns around at the right end, but never at the left end. Write the if for the left: m_x smaller than m_leftEnd.',
  use: 'Ride the platform across',
  teach: '< means smaller than, > means bigger than. An if has no ; behind it.',
  names: ['m_x', 'm_leftEnd', 'm_rightEnd', 'm_dir'],
  decl: 'class CPlatform { public: void Update(float frameTime); float m_x = 0.0f; float m_dir = 1.0f; float m_speed = 3.0f; float m_leftEnd = 0.0f; float m_rightEnd = 10.0f; };',
  code: `void CPlatform::Update(float frameTime)
{
    m_x += m_dir * m_speed * frameTime;

    if (m_x > m_rightEnd)
        m_dir = -1.0f;
    ⟦→if (m_x < m_leftEnd)⟧
        m_dir = 1.0f;
}`,
  test(mk) {
    const r = mk(); let lo = 99, hi = -99, turns = 0, d = 1;
    for (let i = 0; i < 1200; i++) { r.call('Update', 1 / 60); const x = r.get('m_x'); lo = Math.min(lo, x); hi = Math.max(hi, x); if (r.get('m_dir') !== d) { d = r.get('m_dir'); turns++; } }
    if (hi > 12) return 'It builds, but now the platform runs away to the right.';
    if (lo < -2) return 'It builds, but the platform still runs away to the left.';
    return turns >= 4 && turns < 60 && lo < 1 ? null : 'It builds, but the platform never makes the full trip from left to right.';
  },
});
add({
  title: 'Build a bridge', file: 'Bridge.cpp',
  goal: 'The three parts of a for loop are separated by semicolons. The gap also needs 8 planks, not 3.',
  use: 'Cross the bridge',
  teach: 'for (start; condition; step). i runs 0, 1, 2 ... and stops when the condition is false.',
  names: ['SpawnPlank(int index)'],
  decl: 'class CBridge { public: void Build(); void SpawnPlank(int index); };',
  code: `void CBridge::Build()
{
    ⟦for (int i = 0, i < 3, ++i)→for (int i = 0; i < 8; ++i)⟧
        SpawnPlank(i);
}`,
  test(mk) {
    const r = mk(); r.call('Build'); const n = r.log.filter(l => l.f === 'SpawnPlank').map(l => l.a[0]);
    if (!n.length) return 'It builds, but the loop never runs: no plank at all.';
    if (n.length > 40) return 'It builds, but ' + n.length + ' planks? The forge has 40.';
    return n.includes(0) ? null : 'It builds, but plank 0, the first one, is missing. Lists in C++ start at 0.';
  },
  info: r => { r.clear(); r.call('Build'); return r.count('SpawnPlank') + ' planks spawned (the gap needs 8)'; },
});
add({
  title: 'The heavy plate', file: 'PressurePlate.cpp',
  goal: 'The gate opens at 50 kg or more. The operator is typed the wrong way round.',
  use: 'You weigh 40 kg, the crate 60. Push the crate onto the plate',
  teach: '"Bigger or equal" is >= . The = always comes second.',
  names: ['m_weight', 'm_pGate'],
  decl: 'class CGate { public: void Open(); void Close(); }; class CPressurePlate { public: void Update(); float m_weight = 0.0f; CGate* m_pGate; };',
  code: `void CPressurePlate::Update()
{
    if (⟦m_weight => 50.0f→m_weight >= 50.0f⟧)
        m_pGate->Open();
    else
        m_pGate->Close();
}`,
  test(mk) {
    const opens = w => { const r = mk(); r.set('m_weight', w).call('Update'); return r.count('Open') > 0; };
    if (opens(0)) return 'It builds, but the gate is open with nothing on the plate.';
    if (opens(40)) return 'It builds, but 40 kg is enough now. It should need 50.';
    if (!opens(60)) return 'It builds, but the 60 kg crate does not open the gate.';
    return opens(50) ? null : 'It builds, but exactly 50 kg does not count. "50 or more" is >= .';
  },
});
add({
  title: 'Send the lift up', file: 'Lift.cpp',
  goal: 'GetTarget() promises a float but gives nothing back. Give back m_topHeight when someone is on the lift, and 0.0f when not.',
  use: 'Stand on the lift',
  teach: 'float in front of the name means: this function gives back a float. return does that.',
  names: ['m_topHeight', 'm_hasRider'],
  decl: 'class CLift { public: float GetTarget() const; bool m_hasRider = false; float m_topHeight = 8.0f; };',
  code: `float CLift::GetTarget() const
{
    if (m_hasRider)
        ⟦→return m_topHeight;⟧
    ⟦→return 0.0f;⟧
}`,
  test(mk) {
    const r = mk(); r.set('m_hasRider', true); const a = r.call('GetTarget'); r.set('m_hasRider', false); const b = r.call('GetTarget');
    if (!near(a, 8)) return 'It builds, but with you on it the lift goes to ' + a + ' m, not to the top (8 m).';
    return near(b, 0) ? null : 'It builds, but the empty lift does not come back down.';
  },
});

// ------------------------------------------------------------------ 12-17 The Smithy: health, melee, hit listener
add({
  title: 'Get some health', file: 'Player.h',
  goal: 'You have no health yet, so every hit is the last. Give m_health the start value 100.',
  use: 'Run through the steam. Each jet costs 15 health',
  teach: 'type name = value; makes a variable and fills it. int is a whole number.',
  names: ['m_health'],
  decl: '',
  code: `class CPlayer
{
private:
    float m_runSpeed = 8.0f;
    ⟦int m_health == 100→int m_health = 100;⟧
};`,
  test(mk) { const v = mk().get('m_health'); return v === undefined ? 'It builds, but there is no m_health.' : v < 60 ? 'It builds, but ' + v + ' health is not enough for the jets.' : v > 100 ? 'It builds, but the health bar ends at 100.' : null; },
  info: r => 'you now have ' + r.get('m_health') + ' health',
});
add({
  title: 'Swing the hammer', file: 'Hammer.cpp',
  goal: 'Play the animation that is called swing. The name is a text.',
  use: 'Hit the jammed lever: F or right mouse button',
  teach: 'Text goes between double quotes: "swing". Without quotes C++ looks for a variable with that name.',
  names: ['m_pAnimation', 'Play(const char* name)', 'the animation "swing"'],
  decl: 'class CAnimation { public: void Play(const char* name); }; class CHammer { public: void Attack(); CAnimation* m_pAnimation; bool m_isSwinging = false; };',
  code: `void CHammer::Attack()
{
    if (m_isSwinging)
        return;

    ⟦m_pAnimation->Play(swing);→m_pAnimation->Play("swing");⟧
    m_isSwinging = true;
}`,
  test(mk) { const r = mk(); r.call('Attack'); const a = r.last('Play'); return !a ? 'It builds, but no animation is played.' : a[0] === 'swing' ? null : 'It builds, but there is no animation called "' + a[0] + '". It is "swing", small letters.'; },
});
add({
  title: 'Check before you hit', file: 'Hammer.cpp',
  goal: 'FindTarget gives back nullptr when nothing is in reach, and then the game crashes. Write the if that catches it.',
  use: 'Smash the cracked walls. Three hits each',
  teach: 'nullptr means: points to nothing. Always check a pointer before you use ->.',
  names: ['pTarget', 'nullptr'],
  decl: 'class CBreakable { public: void TakeHit(int damage); }; class CHammer { public: void OnSwing(); CBreakable* FindTarget(float reach); };',
  code: `void CHammer::OnSwing()
{
    CBreakable* pTarget = FindTarget(1.5f);

    ⟦→if (pTarget == nullptr)⟧
        return;

    pTarget->TakeHit(25);
}`,
  test(mk) {
    const r = mk(); r.host.FindTarget = () => null; r.call('OnSwing');
    r.clear(); r.host.FindTarget = () => r.stub('CBreakable'); r.call('OnSwing');
    return r.count('TakeHit') ? null : 'It builds, but the hammer never hits: it returns when there IS a target.';
  },
});
add({
  title: 'The hit listener', file: 'ForgeBell.cpp',
  goal: 'The bell never hears a hit. First: add this bell as a listener. Second: count m_hits up by one in OnHit.',
  use: 'Ring the bell three times with the hammer',
  teach: 'A listener signs up once, then its function is called every time something happens. this means: me, this object.',
  names: ['m_pHitSystem', 'AddListener(IHitListener* pListener)', 'this', 'm_hits'],
  decl: 'struct SHit { int damage; Vec3 pos; }; class IHitListener { public: virtual void OnHit(const SHit& hit) = 0; }; class CHitSystem { public: void AddListener(IHitListener* pListener); void RemoveListener(IHitListener* pListener); }; class CForgeBell : public IHitListener { public: void Initialize(); void OnHit(const SHit& hit) override; void OpenShutter(); CHitSystem* m_pHitSystem; int m_hits = 0; };',
  code: `void CForgeBell::Initialize()
{
    ⟦→m_pHitSystem->AddListener(this);⟧
}

void CForgeBell::OnHit(const SHit& hit)
{
    ⟦→m_hits++;⟧
    if (m_hits >= 3)
        OpenShutter();
}`,
  test(mk) {
    const r = mk(), h = { __c: 'SHit', damage: 25, pos: Cpp.vec() }; r.call('Initialize');
    if (!r.count('AddListener')) return 'It builds, but the bell never signed up with AddListener.';
    if (r.last('AddListener')[0] !== r.self) return 'It builds, but the wrong thing signed up. The bell itself is: this';
    r.call('OnHit', h); r.call('OnHit', h); if (r.count('OpenShutter')) return 'It builds, but the shutter opens too early.';
    r.call('OnHit', h); return r.count('OpenShutter') ? null : 'It builds, but after 3 hits m_hits is ' + r.get('m_hits') + '.';
  },
});
add({
  title: 'Things that should die', file: 'Scuttler.cpp',
  goal: 'Scuttlers never die: 25 damage a hit takes 50 health to 25, to 0, to -25, and = is not a question. They should die at 0 or below.',
  use: 'Beat all three scuttlers with the hammer',
  teach: 'if (a = 0) puts 0 in a. It builds, and it is one of the best known mistakes in C++.',
  names: ['m_health', 'Die()'],
  decl: 'struct SHit { int damage; Vec3 pos; }; class CScuttler { public: void OnHit(const SHit& hit); void Die(); int m_health = 50; };',
  code: `void CScuttler::OnHit(const SHit& hit)
{
    m_health -= hit.damage;

    ⟦if (m_health = 0)→if (m_health <= 0)⟧
        Die();
}`,
  test(mk) {
    const h = d => ({ __c: 'SHit', damage: d, pos: Cpp.vec() }), r = mk(); r.call('OnHit', h(20));
    if (r.get('m_health') !== 30) return 'It builds, but = just put ' + r.get('m_health') + ' in m_health. You want to compare.';
    if (r.count('Die')) return 'It builds, but it dies with 30 health left.';
    r.call('OnHit', h(30)); const at0 = r.count('Die'); r.call('OnHit', h(20));
    return !r.count('Die') ? 'It builds, but it never dies.' : at0 ? null : 'It builds, but with exactly 0 health it lives on.';
  },
});
add({
  title: 'Tame the flames', file: 'FlameJet.cpp',
  goal: 'The jet should switch every 1.5 seconds. The timer counts up but is never set back to zero.',
  use: 'Go through between the flames',
  teach: 'frameTime is the time since the last frame. Add it up and you have a clock. Set it back to 0.0f to start over.',
  names: ['m_timer', 'Toggle()'],
  decl: 'class CFlameJet { public: void Update(float frameTime); void Toggle(); float m_timer = 0.0f; };',
  code: `void CFlameJet::Update(float frameTime)
{
    m_timer += frameTime;

    if (m_timer >= 1.5f)
    {
        Toggle();
        ⟦→m_timer = 0.0f;⟧
    }
}`,
  test(mk) { const r = mk(); for (let i = 0; i < 600; i++) r.call('Update', 1 / 60); const n = r.count('Toggle'); return n > 12 ? 'It builds, but after 1.5 seconds the jet flickers every frame: m_timer is never back at 0.' : n >= 5 && n <= 7 ? null : 'It builds, but in 10 seconds the jet switched ' + n + ' times. It should be 6.'; },
});

// ------------------------------------------------------------------ 18-23 Firing Range: pistol, raycast
add({
  title: 'Load the pistol', file: 'Pistol.h',
  goal: 'The pistol does not build: a type is misspelled. It holds 6 rounds.',
  use: 'Pick up the pistol on the far ledge',
  teach: 'C++ cares about capitals. int is a type, Int is nothing.',
  names: ['m_ammo', 'm_magSize'],
  decl: '',
  code: `class CPistol
{
private:
    const int m_magSize = 6;
    ⟦Int m_ammo = 6;→int m_ammo = 6;⟧
};`,
  test(mk) { const v = mk().get('m_ammo'); return v === undefined ? 'It builds, but there is no m_ammo.' : v === 6 ? null : 'It builds, but the magazine holds 6 rounds and m_ammo is ' + v + '.'; },
});
add({
  title: 'Pull the trigger', file: 'Pistol.cpp',
  goal: 'Fire only with rounds left, and take one round off m_ammo for every shot.',
  use: 'Shoot the three targets: left mouse button, or K. Each one drops a piece of bridge',
  teach: 'm_ammo-- takes one off. m_ammo -= 1 does the same.',
  names: ['m_ammo', 'SpawnBullet()', 'PlayEmptyClick()'],
  decl: 'class CPistol { public: void Fire(); void SpawnBullet(); void PlayEmptyClick(); int m_ammo = 6; };',
  code: `void CPistol::Fire()
{
    if (⟦→m_ammo > 0⟧)
    {
        SpawnBullet();
        ⟦→m_ammo--;⟧
    }
    else
        PlayEmptyClick();
}`,
  test(mk) {
    const r = mk(); r.set('m_ammo', 2).call('Fire'); if (!r.count('SpawnBullet')) return 'It builds, but with 2 rounds left no shot comes out.';
    if (r.get('m_ammo') !== 1) return 'It builds, but after one shot m_ammo went from 2 to ' + r.get('m_ammo') + '. It should be 1.';
    r.call('Fire'); if (r.count('SpawnBullet') !== 2) return 'It builds, but the last round does not fire.'; r.call('Fire'); return r.count('SpawnBullet') > 2 ? 'It builds, but you can shoot with an empty magazine.' : null;
  },
});
add({
  title: 'Reload', file: 'Pistol.cpp',
  goal: 'Put the missing rounds in the magazine, and take the same number out of m_reserve.',
  use: 'Shoot all eight moving targets. Reload: R',
  teach: 'a += b is short for a = a + b. a -= b is short for a = a - b.',
  names: ['m_ammo', 'm_reserve', 'missing'],
  decl: 'class CPistol { public: void Reload(); int m_ammo = 0; int m_magSize = 6; int m_reserve = 30; };',
  code: `void CPistol::Reload()
{
    const int missing = m_magSize - m_ammo;
    if (m_reserve < missing)
        return;

    ⟦→m_ammo += missing;⟧
    ⟦→m_reserve -= missing;⟧
}`,
  test(mk) {
    const r = mk(); r.set('m_ammo', 2).set('m_reserve', 30).call('Reload');
    if (r.get('m_ammo') !== 6) return 'It builds, but with 2 rounds in it, a reload leaves ' + r.get('m_ammo') + ' in the magazine. It should be 6.';
    return r.get('m_reserve') === 26 ? null : 'It builds, but the reserve went from 30 to ' + r.get('m_reserve') + '. It should be 26.';
  },
});
add({
  title: 'Fire faster', file: 'Pistol.cpp',
  goal: 'Five shots a second means a delay of 0.2 seconds. But 1 / 5 with whole numbers is 0, and a delay of 0 jams the pistol.',
  use: 'Hold fire on the power cell. It leaks, so shoot fast',
  teach: 'int / int throws away what is behind the dot: 1 / 5 = 0. Write 1.0f / 5.0f to get 0.2.',
  names: ['delay', 'SetFireDelay(float seconds)'],
  decl: 'class CPistol { public: void Initialize(); void SetFireDelay(float seconds); };',
  code: `void CPistol::Initialize()
{
    ⟦float delay = 1 / 5;→float delay = 1.0f / 5.0f;⟧
    SetFireDelay(delay);
}`,
  test(mk) { const r = mk(); r.call('Initialize'); const d = r.last('SetFireDelay')[0]; return near(d, 0) ? 'It builds, but the delay is 0: whole numbers. The pistol jams.' : d < 0 ? 'It builds, but the delay is below zero.' : d < 0.08 ? 'It builds, but ' + d.toFixed(3) + ' seconds is too fast: the pistol jams.' : d > 5 ? 'It builds, but one shot every ' + d + ' seconds?' : null; },
  info: r => { r.clear(); r.call('Initialize'); const d = r.last('SetFireDelay')[0]; return 'delay is ' + d.toFixed(2) + ' s, that is ' + (1 / d).toFixed(1) + ' shots a second'; },
});
add({
  title: 'The raycast', file: 'Scanner.cpp',
  goal: 'The scanner sees through crates. Give the raycast the address of hit, and return true when count is above 0.',
  use: 'Push the crate ahead of you. What blocks the ray hides you',
  teach: 'RayWorldIntersection shoots a line through the world and gives back how many things it hit. It fills in hit for you, so it wants its address: &hit.',
  names: ['hit', 'count'],
  decl: 'class IPhysicalEntity { public: int m_id; }; struct ray_hit { float dist; Vec3 pt; Vec3 n; IPhysicalEntity* pCollider; }; enum entity_query_flags { ent_static, ent_rigid, ent_all }; enum rwi_flags { rwi_stop_at_pierceable, rwi_colltype_any }; class IPhysicalWorld { public: int RayWorldIntersection(const Vec3& org, const Vec3& dir, int objtypes, int flags, ray_hit* hits, int nMaxHits); }; struct SGlobalEnv { IPhysicalWorld* pPhysicalWorld; }; SGlobalEnv* gEnv; class CScanner { public: bool IsBlocked(const Vec3& eye, const Vec3& toPlayer); };',
  code: `bool CScanner::IsBlocked(const Vec3& eye, const Vec3& toPlayer)
{
    ray_hit hit;
    const int count = gEnv->pPhysicalWorld->RayWorldIntersection(
        eye, toPlayer, ent_all, rwi_stop_at_pierceable, ⟦→&hit⟧, 1);

    return ⟦→count > 0⟧;
}`,
  test(mk) {
    const go = n => { const r = mk(); r.host.RayWorldIntersection = () => n; return r.call('IsBlocked', Cpp.vec(), Cpp.vec(1)); };
    return go(0) ? 'It builds, but it says "blocked" when the ray hit nothing.' : go(1) ? null : 'It builds, but it says "not blocked" when the ray did hit something.';
  },
});
add({
  title: 'While the stairs are short', file: 'Stairs.cpp',
  goal: 'This while loop never ends, because m_level never changes. Count it up inside the loop.',
  use: 'Climb the new stairs',
  teach: 'while repeats as long as its condition is true. Something inside must make it false one day.',
  names: ['m_level'],
  decl: 'class CStairs { public: void Build(); void SpawnStep(int level); int m_level = 0; };',
  code: `void CStairs::Build()
{
    while (m_level < 5)
    {
        SpawnStep(m_level);
        ⟦→m_level++;⟧
    }
}`,
  test(mk) { const r = mk(); r.call('Build'); const n = r.log.map(l => l.a[0]); return n.length === 5 && n.every((x, i) => x === i) ? null : 'It builds, but it made the steps ' + n.slice(0, 8).join(', ') + '. It should be 0, 1, 2, 3, 4.'; },
});

// ------------------------------------------------------------------ 24-29 Night Yard: basic AI
add({
  title: 'Give the guard a job', file: 'Guard.cpp',
  goal: 'The guard stands in your way with his shield. Make him start in the state Patrol of the enum EState.',
  use: 'His shield stops shots from the front. Shoot him in the back when he turns',
  teach: 'An enum class is a list of named states. You always write its name in front: EState::Patrol.',
  names: ['m_state', 'EState'],
  decl: '',
  code: `enum class EState
{
    Idle, Patrol, Attack
};

class CGuard
{
public:
    void Start()
    {
        ⟦m_state = Patrol;→m_state = EState::Patrol;⟧
    }

private:
    EState m_state = EState::Idle;
};`,
  test(mk) { const r = mk(); r.call('Start'); const s = r.get('m_state'); return s === 'EState::Patrol' ? null : 'It builds, but the guard starts in ' + s + '.'; },
});
add({
  title: 'Bait the brute', file: 'Brute.cpp',
  goal: 'The brute should charge when you are closer than m_sightRange. Now he only reacts when you are far away.',
  use: 'Stand by the barricade, let him charge, jump on the ledge. He breaks it for you',
  teach: 'This is the heart of a simple AI: measure the distance, compare it, change the state.',
  names: ['distance', 'm_sightRange', 'm_state', 'EState::Charge'],
  decl: 'enum class EState { Idle, Charge, Stunned }; class CBrute { public: void Think(const Vec3& myPos, const Vec3& playerPos); EState m_state = EState::Idle; float m_sightRange = 12.0f; };',
  code: `void CBrute::Think(const Vec3& myPos, const Vec3& playerPos)
{
    const float distance = myPos.GetDistance(playerPos);

    ⟦if (distance > m_sightRange)→if (distance < m_sightRange)⟧
        m_state = EState::Charge;
}`,
  test(mk) {
    const go = d => { const r = mk(); r.call('Think', Cpp.vec(), Cpp.vec(d)); return r.get('m_state') === 'EState::Charge'; };
    return !go(5) ? 'It builds, but at 5 m he ignores you.' : go(30) ? 'It builds, but he sees you from 30 m. His range is 12.' : null;
  },
});
add({
  title: 'Turn the turret', file: 'Turret.cpp',
  goal: 'The turret shoots at you. It should fire only when the target is in the team ETeam::Enemy.',
  use: 'Let the turret help you against the wave',
  teach: 'You can chain calls: pTarget->GetTeam() gives a team back, and == compares it right away.',
  names: ['pTarget', 'GetTeam()', 'ETeam::Enemy'],
  decl: 'enum class ETeam { Player, Enemy }; class CActor { public: ETeam GetTeam() const; }; class CTurret { public: void OnTargetSeen(CActor* pTarget); void Fire(CActor* pTarget); };',
  code: `// enum class ETeam { Player, Enemy };

void CTurret::OnTargetSeen(CActor* pTarget)
{
    ⟦if (pTarget->GetTeam() == ETeam::Player)→if (pTarget->GetTeam() == ETeam::Enemy)⟧
        Fire(pTarget);
}`,
  test(mk) {
    const go = t => { const r = mk(); r.host.GetTeam = t; r.call('OnTargetSeen', r.stub('CActor')); return r.count('Fire') > 0; };
    return go('ETeam::Player') ? 'It builds, but the turret still shoots at you.' : go('ETeam::Enemy') ? null : 'It builds, but now it shoots at nobody.';
  },
});
add({
  title: 'Override the drone', file: 'CarrierDrone.h',
  goal: 'The carrier drone should do its own Update instead of the one from CDrone. override found no function with this name.',
  use: 'Hop from drone to drone',
  teach: 'override tells the compiler: the base class has this function too, use mine. A spelling mistake becomes an error instead of a bug.',
  names: ['Update(float frameTime)', 'override'],
  decl: 'class CDrone { public: virtual void Update(float frameTime); virtual void PowerOff(); void MoveUpAndDown(float frameTime); };',
  code: `class CCarrierDrone : public CDrone
{
public:
    ⟦void Updte(float frameTime) override→void Update(float frameTime) override⟧
    {
        MoveUpAndDown(frameTime);
    }
};`,
  test(mk) { const r = mk(); try { r.call('Update', 0.1); } catch (e) { if (e.kind === 'missing') return 'It builds, but CDrone\'s own Update still runs. Yours needs the name Update.'; throw e; } return r.count('MoveUpAndDown') ? null : 'It builds, but the drone does not move.'; },
});
add({
  title: 'Switch off the swarm', file: 'Swarm.cpp',
  goal: 'Go through the whole list m_drones and switch every drone off. The list holds pointers (CDrone*). The line uses "in", which is C#.',
  use: 'Dead drones hold still. Use them as steps',
  teach: 'for (type name : list) visits every item in a list. No counter, no index.',
  names: ['m_drones', 'pDrone', 'CDrone*'],
  decl: 'class CDrone { public: void PowerOff(); }; class CSwarm { public: void PowerOff(); std::vector<CDrone*> m_drones; };',
  code: `// std::vector<CDrone*> m_drones;

void CSwarm::PowerOff()
{
    ⟦for (CDrone* pDrone in m_drones)→for (CDrone* pDrone : m_drones)⟧
        pDrone->PowerOff();
}`,
  test(mk) { const r = mk(); r.set('m_drones', [1, 2, 3, 4].map(() => r.stub('CDrone'))); r.call('PowerOff'); const n = new Set(r.log.map(l => l.o)).size; return n === 4 ? null : 'It builds, but only ' + n + ' of 4 drones went off.'; },
});
add({
  title: 'Get the component', file: 'RepairStation.cpp',
  goal: 'Ask pEntity for its CHealth component and keep it in pHealth. The type goes between < >.',
  use: 'Cross the acid rain. The repair field heals you',
  teach: 'GetComponent<CHealth>() finds a component on an entity, or gives nullptr. This line is in almost every CRYENGINE component.',
  names: ['pEntity', 'GetComponent<Type>()', 'CHealth', 'pHealth'],
  decl: 'class CHealth { public: void Heal(int amount); }; class CPistol { public: void Fire(); }; class IEntity { public: T GetComponent(); }; class CRepairStation { public: void OnPlayerNear(IEntity* pEntity); };',
  code: `void CRepairStation::OnPlayerNear(IEntity* pEntity)
{
    ⟦CHealth* pHealth = pEntity->GetComponent();→CHealth* pHealth = pEntity->GetComponent<CHealth>();⟧

    if (pHealth)
        pHealth->Heal(10);
}`,
  test(mk) {
    const r = mk(); r.call('OnPlayerNear', r.stub('IEntity')); if (!r.count('Heal')) return 'It builds, but nobody gets healed.';
    r.clear(); r.host.GetComponent = () => null; r.call('OnPlayerNear', r.stub('IEntity')); return null;
  },
});

// ------------------------------------------------------------------ 30-32 The Core: the boss
add({
  title: 'Drop the shield', file: 'CoreGuardian.cpp',
  goal: 'The guardian needs its power for its big attack. Turn the shield off while it is charging: m_shieldOn is the opposite of m_isCharging.',
  use: 'Jump the shockwaves. When the core glows white, shoot it',
  teach: '! turns true into false and false into true. Read it as "not".',
  names: ['m_shieldOn', 'm_isCharging'],
  decl: 'class CCoreGuardian { public: void UpdateShield(); bool m_shieldOn = true; bool m_isCharging = false; };',
  code: `void CCoreGuardian::UpdateShield()
{
    ⟦→m_shieldOn = !m_isCharging;⟧
}`,
  test(mk) {
    const r = mk(); r.set('m_isCharging', true).call('UpdateShield'); if (r.get('m_shieldOn')) return 'It builds, but while it charges the shield is still on.';
    r.set('m_isCharging', false).call('UpdateShield'); return r.get('m_shieldOn') ? null : 'It builds, but the shield never comes back. "The opposite of" is one line with ! in it.';
  },
});
add({
  title: 'Break the repair', file: 'CoreGuardian.cpp',
  goal: 'After every Slam the guardian also repairs itself: case 1 runs on into the default case. Stop it there.',
  use: 'Now the damage stays. Finish the guardian',
  teach: 'A case in a switch does not end by itself. Without break; the code falls through into the next case.',
  names: ['break'],
  decl: 'class CCoreGuardian { public: void NextAttack(); void FireOrbs(); void Slam(); void Repair(); int m_attack = 0; };',
  code: `void CCoreGuardian::NextAttack()
{
    switch (m_attack)
    {
    case 0:
        FireOrbs();
        break;
    case 1:
        Slam();
        ⟦→break;⟧
    default:
        Repair();
        break;
    }
}`,
  test(mk) {
    const go = a => { const r = mk(); r.set('m_attack', a).call('NextAttack'); return r; };
    const s = go(1); return s.count('Repair') ? 'It builds, but after Slam it still repairs itself.' : !s.count('Slam') ? 'It builds, but Slam is gone.' : null;
  },
});
add({
  title: 'The last build', file: 'main.cpp',
  goal: 'Start the forge: call Build() on forge, then give back 0. For the system 0 means: all went well.',
  use: 'Watch',
  teach: 'Every C++ program starts in main(). forge is an object, not a pointer, so it gets a dot.',
  names: ['forge', 'Build()'],
  decl: 'class CForge { public: void Build(); };',
  code: `#include "Forge.h"

int main()
{
    CForge forge;
    ⟦→forge.Build();⟧
    ⟦→return 0;⟧
}`,
  test(mk) { const r = mk(), v = r.call('main'); return !r.count('Build') ? 'It builds, but the forge never starts: Build() is not called.' : v === undefined ? 'It builds: main is the one function that may leave its return out. But the goal is to write it: give back 0.' : v === 0 ? null : 'It builds, but the program ends with ' + v + ', which means an error.'; },
});

// ---- helpers for the game and the tests
const HOLE = /⟦([^→⟧]*)→([^⟧]*)⟧/g, sets = {};
/** Adds the objectives of one language: { name, list, compile, paint }. */
function addSet(id, set) {
  sets[id] = Object.assign(set, { id });
  for (const o of set.list) {
    o.lang = set; o.holes = []; let m; HOLE.lastIndex = 0; while ((m = HOLE.exec(o.code))) o.holes.push({ start: m[1], answer: m[2] });
    o.zone = ZONES.findIndex((z, i) => o.n >= z.from && (i === ZONES.length - 1 || o.n < ZONES[i + 1].from));
    o.source = texts => { let i = 0; return o.code.replace(HOLE, () => texts[i++]); };
  }
}
/** Builds an objective with the player's texts. { ok, errors, fail, prog, info } */
function build(o, texts) {
  const prog = o.lang.compile(o.source(texts), o.decl, o.file, o), it = o.lang.runs ? 'It runs' : 'It builds';
  if (prog.errors.length) return { ok: false, errors: prog.errors, prog };
  try { const bad = o.test(prog.run, prog); if (bad) return { ok: false, errors: [], fail: bad, hint: prog.hint ? prog.hint() : '', prog }; }
  catch (e) {
    if (!(e instanceof Cpp.RunError)) throw e;
    return { ok: false, errors: e.at ? [e.at] : [], fail: e.at ? null : it + (o.lang.runs ? ', but: ' : ', but when it runs: ') + e.message, prog, ran: true };
  }
  return { ok: true, errors: [], prog, info: o.info ? o.info(prog.run()) : null };
}
root.Objectives = { list: O, sets, zones: ZONES, build, HOLE, add: addSet, use(id) { root.Objectives.list = sets[id].list; } };
addSet('cpp', { name: 'C++', list: O, compile: Cpp.compile, paint: Cpp.paint });

/** What the code panel says, per language. Lua has no build: it loads and runs. */
const BUILD = { go: 'Build', start: f => 'Build started: ' + f, ok: 'Build: 1 succeeded, 0 failed', half: 'Build: 1 succeeded', error: (f, e) => f + '(' + e.line + '): error ' + e.code + ': ' + e.msg, end: 'Build<br>succeeded', stats: ['Builds', 'Failed builds'] };
const RUN = { go: 'Run', start: f => 'Loading ' + f, ok: 'Loaded and tested, no errors', half: 'Loaded without errors', error: (f, e) => f + ':' + e.line + ': ' + e.msg, end: 'All scripts<br>run', stats: ['Runs', 'Failed runs'] };
root.Objectives.words = o => o.lang.runs ? RUN : BUILD;
})(typeof window !== 'undefined' ? window : globalThis);
