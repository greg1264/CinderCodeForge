// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// The C# version of the 32 objectives (same numbers and levels as objectives.js, same fields). decl is real C#.
(function (root) {
'use strict';
const near = (a, b) => Math.abs(a - b) < 1e-4, O = [], add = o => { o.n = O.length + 1; O.push(o); };
const cls = (n, body) => `public partial class ${n}\n{\n${body.replace(/^/gm, '    ').replace(/^\s+$/gm, '')}\n}`;

// ---- Boot Bay
add({
  title: 'Wake up', file: 'Player.cs', goal: 'Your legs have no power. One character is missing in this file.', use: 'Walk to the right: D or Right arrow',
  teach: 'Every statement in C# ends with a semicolon ;', names: ['canMove'], decl: 'public partial class Player { public bool canMove = false; }',
  code: cls('Player', `public void Start()\n{\n    ⟦canMove = true→canMove = true;⟧\n}`),
  test(mk) { const r = mk(); r.call('Start'); return r.get('canMove') ? null : 'It builds, but canMove is still false.'; },
});
add({
  title: 'Run', file: 'Player.cs', goal: 'Holding Shift should set speed to runSpeed. Right now the line only compares the two.', use: 'The tiles ahead fall when you step on them. Hold Shift and run across',
  teach: '= puts a value in a variable. == asks if two values are the same. C# refuses a line that only asks and does nothing with the answer.', names: ['speed', 'runSpeed', 'walkSpeed'],
  decl: 'public partial class Player { public float walkSpeed = 4f; public float runSpeed = 8f; public bool shiftHeld = false; public void SetSpeed(float s); }',
  code: cls('Player', `public void UpdateSpeed()\n{\n    float speed = walkSpeed;\n    if (shiftHeld)\n    {\n        ⟦speed == runSpeed;→speed = runSpeed;⟧\n    }\n    SetSpeed(speed);\n}`),
  test(mk) { const r = mk(); r.set('shiftHeld', true).call('UpdateSpeed'); const run = r.last('SetSpeed')[0]; if (!near(run, 8)) return 'It builds, but with Shift held the speed is ' + run + ', not runSpeed (8).'; r.set('shiftHeld', false).call('UpdateSpeed'); return near(r.last('SetSpeed')[0], 4) ? null : 'Now you always run, even without Shift.'; },
});
add({
  title: 'Jump', file: 'Player.cs', goal: 'When you press jump, velocity.z (up) must become jumpSpeed. Write that line.', use: 'Jump the pits: Space. Run first for the wide one',
  teach: 'velocity is a Vec3. The dot picks one part of it: velocity.x, velocity.y or velocity.z. In CRYENGINE z is up.', names: ['velocity.z', 'jumpSpeed'],
  decl: 'public partial class Player { public Vec3 velocity; public float jumpSpeed = 7f; public bool jumpPressed = false; public bool IsOnGround(); }',
  code: cls('Player', `public void UpdateJump()\n{\n    if (jumpPressed && IsOnGround())\n    {\n        ⟦→velocity.z = jumpSpeed;⟧\n    }\n}`),
  test(mk) { const r = mk(); r.host.IsOnGround = true; r.set('jumpPressed', true).call('UpdateJump'); const v = r.get('velocity'); if (v.z === 0 && (v.x || v.y)) return 'It builds, but you fly sideways. Up is z.'; if (!(v.z > 0)) return v.z < 0 ? 'It builds, but the jump goes down.' : 'It builds, but nothing happens on jump: velocity.z is still 0.'; return near(v.z, 7) ? null : 'It builds, but velocity.z is ' + v.z + ' and should be jumpSpeed (7).'; },
});
add({
  title: 'Tune the jump', file: 'Player.cs', goal: 'The wall is 2 m high and live wires hang above it. Pick a jumpSpeed that clears the wall but not the wires. Jump height = speed x speed / 50. Aim for 2.2 m to 2.6 m. And the number itself does not build yet.', use: 'Jump over the wall, under the wires',
  teach: 'In C# a number with a dot is a double. A float needs an f behind it: 11.0f.', names: ['jumpSpeed'], decl: '',
  code: cls('Player', `private float walkSpeed = 4.0f;\nprivate float runSpeed  = 8.0f;\nprivate float jumpSpeed = ⟦7.0→11.0f⟧;   // m/s, straight up`),
  test(mk) { const v = mk().get('jumpSpeed'); return !(v > 0) ? 'It builds, but with a speed of ' + v + ' you never leave the ground.' : v > 40 ? 'It builds, but ' + v + ' m/s would put you through the roof. Try something under 40.' : null; },
  info: r => { const v = r.get('jumpSpeed'); return 'jump height is now ' + (v * v / 50).toFixed(2) + ' m'; },
});
add({
  title: 'Open the door', file: 'DoorSwitch.cs', goal: 'The switch names the method of its door, but never calls it.', use: 'Go through the door',
  teach: 'A method runs only when you put ( ) behind its name, even when there is nothing to put between them.', names: ['door', 'Open()'],
  decl: 'public class Door { public void Open(); public void Close(); } public partial class DoorSwitch { public Door door; }',
  code: cls('DoorSwitch', `public void OnUse()\n{\n    ⟦door.Open;→door.Open();⟧\n}`),
  test(mk) { const r = mk(); r.call('OnUse'); return r.count('Close') ? 'It builds, but it closes the door.' : r.count('Open') ? null : 'It builds, but the door never gets the Open call.'; },
});
// ---- Lift Shaft
add({
  title: 'The locked door', file: 'LockedDoor.cs', goal: 'Open the door only for a player who has the key. Ask player with HasKey().', use: 'Get the key from the ledge above, mind the hammer, then press E at the door',
  teach: 'if (question) runs the next line only when the answer is true. A method that returns bool can be the question.', names: ['player', 'HasKey()'],
  decl: 'public class Player { public bool HasKey(); } public partial class LockedDoor { public void Open(); public void PlayDenied(); }',
  code: cls('LockedDoor', `public void OnUse(Player player)\n{\n    if (⟦→player.HasKey()⟧)\n        Open();\n    else\n        PlayDenied();\n}`),
  test(mk) { const r = mk(), p = r.stub('Player'); r.host.HasKey = false; r.call('OnUse', p); if (r.count('Open')) return 'It builds, but the door opens for everybody, key or not.'; r.clear(); r.host.HasKey = true; r.call('OnUse', p); return r.count('Open') ? null : 'It builds, but the door stays shut even with the key.'; },
});
add({
  title: 'Climb the ladder', file: 'Ladder.cs', goal: 'The climb speed is the input times climbSpeed. The operator between them is gone.', use: 'Climb: hold W or Up on the ladder. Wait for the steam',
  teach: 'C# needs * to multiply. The word ref means: change the velocity of the caller, not a copy.', names: ['velocity.z', 'climbInput', 'climbSpeed'],
  decl: 'public partial class Ladder { public float climbInput = 0f; public float climbSpeed = 4f; }',
  code: cls('Ladder', `public void UpdateClimb(ref Vec3 velocity)\n{\n    // climbInput: 1 = up, -1 = down, 0 = hold still\n    ⟦velocity.z = climbInput climbSpeed;→velocity.z = climbInput * climbSpeed;⟧\n}`),
  test(mk) { const go = i => { const r = mk(), v = Cpp.vec(); r.set('climbInput', i).call('UpdateClimb', v); return v.z; }; if (!near(go(0), 0)) return 'It builds, but you climb without pressing anything.'; if (!near(go(1), 4)) return 'It builds, but holding up gives a speed of ' + go(1) + ' and it should be 4.'; return near(go(-1), -4) ? null : 'It builds, but you can not climb down.'; },
});
add({
  title: 'The runaway platform', file: 'Platform.cs', goal: 'The platform turns around at the right end, but never at the left end. Write the if for the left: x smaller than leftEnd.', use: 'Ride the platform across',
  teach: '< means smaller than, > means bigger than. An if has no ; behind it.', names: ['x', 'leftEnd', 'rightEnd', 'dir'],
  decl: 'public partial class Platform { public float x = 0f; public float dir = 1f; public float speed = 3f; public float leftEnd = 0f; public float rightEnd = 10f; }',
  code: cls('Platform', `public void Update(float frameTime)\n{\n    x += dir * speed * frameTime;\n\n    if (x > rightEnd)\n        dir = -1f;\n    ⟦→if (x < leftEnd)⟧\n        dir = 1f;\n}`),
  test(mk) { const r = mk(); let lo = 99, hi = -99, turns = 0, d = 1; for (let i = 0; i < 1200; i++) { r.call('Update', 1 / 60); const x = r.get('x'); lo = Math.min(lo, x); hi = Math.max(hi, x); if (r.get('dir') !== d) { d = r.get('dir'); turns++; } } if (hi > 12) return 'It builds, but now the platform runs away to the right.'; if (lo < -2) return 'It builds, but the platform still runs away to the left.'; return turns >= 4 && turns < 60 && lo < 1 ? null : 'It builds, but the platform never makes the full trip from left to right.'; },
});
add({
  title: 'Build a bridge', file: 'Bridge.cs', goal: 'The three parts of a for loop are separated by semicolons. The gap also needs 8 planks, not 3.', use: 'Cross the bridge',
  teach: 'for (start; condition; step). i runs 0, 1, 2 ... and stops when the condition is false.', names: ['SpawnPlank(int index)'],
  decl: 'public partial class Bridge { public void SpawnPlank(int index); }',
  code: cls('Bridge', `public void Build()\n{\n    ⟦for (int i = 0, i < 3, i++)→for (int i = 0; i < 8; i++)⟧\n        SpawnPlank(i);\n}`),
  test(mk) { const r = mk(); r.call('Build'); const n = r.log.filter(l => l.f === 'SpawnPlank').map(l => l.a[0]); if (!n.length) return 'It builds, but the loop never runs: no plank at all.'; if (n.length > 40) return 'It builds, but ' + n.length + ' planks? The forge has 40.'; return n.includes(0) ? null : 'It builds, but plank 0, the first one, is missing. Lists in C# start at 0.'; },
  info: r => { r.clear(); r.call('Build'); return r.count('SpawnPlank') + ' planks spawned (the gap needs 8)'; },
});
add({
  title: 'The heavy plate', file: 'PressurePlate.cs', goal: 'The gate opens at 50 kg or more. The operator is typed the wrong way round.', use: 'You weigh 40 kg, the crate 60. Push the crate onto the plate',
  teach: '"Bigger or equal" is >= . The other way round, => , is something else in C#: it starts a short method.', names: ['weight', 'gate'],
  decl: 'public class Gate { public void Open(); public void Close(); } public partial class PressurePlate { public float weight = 0f; public Gate gate; }',
  code: cls('PressurePlate', `public void Update()\n{\n    if (⟦weight => 50f→weight >= 50f⟧)\n        gate.Open();\n    else\n        gate.Close();\n}`),
  test(mk) { const opens = w => { const r = mk(); r.set('weight', w).call('Update'); return r.count('Open') > 0; }; if (opens(0)) return 'It builds, but the gate is open with nothing on the plate.'; if (opens(40)) return 'It builds, but 40 kg is enough now. It should need 50.'; if (!opens(60)) return 'It builds, but the 60 kg crate does not open the gate.'; return opens(50) ? null : 'It builds, but exactly 50 kg does not count. "50 or more" is >= .'; },
});
add({
  title: 'Send the lift up', file: 'Lift.cs', goal: 'GetTarget() promises a float but gives nothing back. Give back topHeight when someone is on the lift, and 0f when not.', use: 'Stand on the lift',
  teach: 'float in front of the name means: this method gives back a float. return does that.', names: ['topHeight', 'hasRider'],
  decl: 'public partial class Lift { public bool hasRider = false; public float topHeight = 8f; }',
  code: cls('Lift', `public float GetTarget()\n{\n    if (hasRider)\n        ⟦→return topHeight;⟧\n    ⟦→return 0f;⟧\n}`),
  test(mk) { const r = mk(); r.set('hasRider', true); const a = r.call('GetTarget'); r.set('hasRider', false); const b = r.call('GetTarget'); if (!near(a, 8)) return 'It builds, but with you on it the lift goes to ' + a + ' m, not to the top (8 m).'; return near(b, 0) ? null : 'It builds, but the empty lift does not come back down.'; },
});
// ---- The Smithy
add({
  title: 'Get some health', file: 'Player.cs', goal: 'You have no health yet, so every hit is the last. Give health the start value 100.', use: 'Run through the steam. Each jet costs 15 health',
  teach: 'type name = value; makes a variable and fills it. int is a whole number.', names: ['health'], decl: '',
  code: cls('Player', `private float runSpeed = 8.0f;\n⟦private int health == 100→private int health = 100;⟧`),
  test(mk) { const v = mk().get('health'); return v === undefined ? 'It builds, but there is no health.' : v < 60 ? 'It builds, but ' + v + ' health is not enough for the jets.' : v > 100 ? 'It builds, but the health bar ends at 100.' : null; },
  info: r => 'you now have ' + r.get('health') + ' health',
});
add({
  title: 'Swing the hammer', file: 'Hammer.cs', goal: 'Play the animation that is called swing. The quotes are the wrong kind.', use: 'Hit the jammed lever: F or right mouse button',
  teach: 'Text goes between double quotes: "swing". Single quotes are for one single letter.', names: ['animation', 'Play(string name)', 'the animation "swing"'],
  decl: 'public class Animation { public void Play(string name); } public partial class Hammer { public Animation animation; public bool isSwinging = false; }',
  code: cls('Hammer', `public void Attack()\n{\n    if (isSwinging)\n        return;\n\n    ⟦animation.Play('swing');→animation.Play("swing");⟧\n    isSwinging = true;\n}`),
  test(mk) { const r = mk(); r.call('Attack'); const a = r.last('Play'); return !a ? 'It builds, but no animation is played.' : a[0] === 'swing' ? null : 'It builds, but there is no animation called "' + a[0] + '". It is "swing", small letters.'; },
});
add({
  title: 'Check before you hit', file: 'Hammer.cs', goal: 'FindTarget gives back null when nothing is in reach, and then the game crashes. Write the if that catches it.', use: 'Smash the cracked walls. Three hits each',
  teach: 'null means: no object. Using it anyway gives the best known crash of C#: NullReferenceException.', names: ['target', 'null'],
  decl: 'public class Breakable { public void TakeHit(int damage); } public partial class Hammer { public Breakable FindTarget(float reach); }',
  code: cls('Hammer', `public void OnSwing()\n{\n    Breakable target = FindTarget(1.5f);\n\n    ⟦→if (target == null)⟧\n        return;\n\n    target.TakeHit(25);\n}`),
  test(mk) { const r = mk(); r.host.FindTarget = () => null; r.call('OnSwing'); r.clear(); r.host.FindTarget = () => r.stub('Breakable'); r.call('OnSwing'); return r.count('TakeHit') ? null : 'It builds, but the hammer never hits: it returns when there IS a target.'; },
});
add({
  title: 'The hit listener', file: 'ForgeBell.cs', goal: 'The bell never hears a hit. First: add OnHit to the event Hit of hitSystem. Second: count hits up by one in OnHit.', use: 'Ring the bell three times with the hammer',
  teach: 'An event is a list of methods to call. += puts yours on that list. Give only the name, without ( ).', names: ['hitSystem.Hit', 'OnHit', 'hits'],
  decl: 'public class Hit { public int damage; public Vec3 pos; } public class HitSystem { public event Action<Hit> Hit; } public partial class ForgeBell { public HitSystem hitSystem; public int hits = 0; public void OpenShutter(); }',
  code: cls('ForgeBell', `public void Initialize()\n{\n    ⟦→hitSystem.Hit += OnHit;⟧\n}\n\nprivate void OnHit(Hit hit)\n{\n    ⟦→hits++;⟧\n    if (hits >= 3)\n        OpenShutter();\n}`),
  test(mk) {
    const r = mk(), h = { __c: 'Hit', damage: 25, pos: Cpp.vec() }; r.call('Initialize'); const e = r.last('+=Hit'); if (r.count('-=Hit')) return 'It builds, but -= takes you off the list.'; if (!e) return 'It builds, but the bell never signed up for the event.'; if (e[0] !== 'OnHit') return 'It builds, but the wrong method signed up.';
    r.call('OnHit', h); r.call('OnHit', h); if (r.count('OpenShutter')) return 'It builds, but the shutter opens too early.'; r.call('OnHit', h); return r.count('OpenShutter') ? null : 'It builds, but after 3 hits hits is ' + r.get('hits') + '.';
  },
});
add({
  title: 'Things that should die', file: 'Scuttler.cs', goal: 'Scuttlers never die: 25 damage a hit takes 50 health to 25, to 0, to -25, and = is not a question. They should die at 0 or below.', use: 'Beat all three scuttlers with the hammer',
  teach: 'In C++ if (a = 0) builds and is a famous bug. C# refuses it, because an if wants a bool.', names: ['health', 'Die()'],
  decl: 'public class Hit { public int damage; public Vec3 pos; } public partial class Scuttler { public int health = 50; public void Die(); }',
  code: cls('Scuttler', `public void OnHit(Hit hit)\n{\n    health -= hit.damage;\n\n    ⟦if (health = 0)→if (health <= 0)⟧\n        Die();\n}`),
  test(mk) { const h = d => ({ __c: 'Hit', damage: d, pos: Cpp.vec() }), r = mk(); r.call('OnHit', h(20)); if (r.count('Die')) return 'It builds, but it dies with 30 health left.'; r.call('OnHit', h(30)); const at0 = r.count('Die'); r.call('OnHit', h(20)); return !r.count('Die') ? 'It builds, but it never dies.' : at0 ? null : 'It builds, but with exactly 0 health it lives on.'; },
});
add({
  title: 'Tame the flames', file: 'FlameJet.cs', goal: 'The jet should switch every 1.5 seconds. The timer counts up but is never set back to zero.', use: 'Go through between the flames',
  teach: 'frameTime is the time since the last frame. Add it up and you have a clock. Set it back to 0f to start over.', names: ['timer', 'Toggle()'],
  decl: 'public partial class FlameJet { public float timer = 0f; public void Toggle(); }',
  code: cls('FlameJet', `public void Update(float frameTime)\n{\n    timer += frameTime;\n\n    if (timer >= 1.5f)\n    {\n        Toggle();\n        ⟦→timer = 0f;⟧\n    }\n}`),
  test(mk) { const r = mk(); for (let i = 0; i < 600; i++) r.call('Update', 1 / 60); const n = r.count('Toggle'); return n > 12 ? 'It builds, but after 1.5 seconds the jet flickers every frame: timer is never back at 0.' : n >= 5 && n <= 7 ? null : 'It builds, but in 10 seconds the jet switched ' + n + ' times. It should be 6.'; },
});
// ---- Firing Range
add({
  title: 'Load the pistol', file: 'Pistol.cs', goal: 'The pistol does not build: a type is misspelled. It holds 6 rounds.', use: 'Pick up the pistol on the far ledge',
  teach: 'C# cares about capitals. int is a type, Int is nothing.', names: ['ammo', 'MagSize'], decl: '',
  code: cls('Pistol', `private const int MagSize = 6;\n⟦private Int ammo = 6;→private int ammo = 6;⟧`),
  test(mk) { const v = mk().get('ammo'); return v === undefined ? 'It builds, but there is no ammo.' : v === 6 ? null : 'It builds, but the magazine holds 6 rounds and ammo is ' + v + '.'; },
});
add({
  title: 'Pull the trigger', file: 'Pistol.cs', goal: 'Fire only with rounds left, and take one round off ammo for every shot.', use: 'Shoot the three targets: left mouse button, or K. Each one drops a piece of bridge',
  teach: 'ammo-- takes one off. ammo -= 1 does the same. In C# the if needs a real question: ammo > 0, not just ammo.', names: ['ammo', 'SpawnBullet()', 'PlayEmptyClick()'],
  decl: 'public partial class Pistol { public int ammo = 6; public void SpawnBullet(); public void PlayEmptyClick(); }',
  code: cls('Pistol', `public void Fire()\n{\n    if (⟦→ammo > 0⟧)\n    {\n        SpawnBullet();\n        ⟦→ammo--;⟧\n    }\n    else\n        PlayEmptyClick();\n}`),
  test(mk) { const r = mk(); r.set('ammo', 2).call('Fire'); if (!r.count('SpawnBullet')) return 'It builds, but with 2 rounds left no shot comes out.'; if (r.get('ammo') !== 1) return 'It builds, but after one shot ammo went from 2 to ' + r.get('ammo') + '. It should be 1.'; r.call('Fire'); if (r.count('SpawnBullet') !== 2) return 'It builds, but the last round does not fire.'; r.call('Fire'); return r.count('SpawnBullet') > 2 ? 'It builds, but you can shoot with an empty magazine.' : null; },
});
add({
  title: 'Reload', file: 'Pistol.cs', goal: 'Put the missing rounds in the magazine, and take the same number out of reserve.', use: 'Shoot all eight moving targets. Reload: R',
  teach: 'a += b is short for a = a + b. a -= b is short for a = a - b.', names: ['ammo', 'reserve', 'missing'],
  decl: 'public partial class Pistol { public int ammo = 0; public int magSize = 6; public int reserve = 30; }',
  code: cls('Pistol', `public void Reload()\n{\n    int missing = magSize - ammo;\n    if (reserve < missing)\n        return;\n\n    ⟦→ammo += missing;⟧\n    ⟦→reserve -= missing;⟧\n}`),
  test(mk) { const r = mk(); r.set('ammo', 2).set('reserve', 30).call('Reload'); if (r.get('ammo') !== 6) return 'It builds, but with 2 rounds in it, a reload leaves ' + r.get('ammo') + ' in the magazine. It should be 6.'; return r.get('reserve') === 26 ? null : 'It builds, but the reserve went from 30 to ' + r.get('reserve') + '. It should be 26.'; },
});
add({
  title: 'Fire faster', file: 'Pistol.cs', goal: 'Five shots a second means a delay of 0.2 seconds. But 1 / 5 with whole numbers is 0, and a delay of 0 jams the pistol.', use: 'Hold fire on the power cell. It leaks, so shoot fast',
  teach: 'int / int throws away what is behind the dot: 1 / 5 = 0. Write 1f / 5f to get 0.2.', names: ['delay', 'SetFireDelay(float seconds)'],
  decl: 'public partial class Pistol { public void SetFireDelay(float seconds); }',
  code: cls('Pistol', `public void Initialize()\n{\n    ⟦float delay = 1 / 5;→float delay = 1f / 5f;⟧\n    SetFireDelay(delay);\n}`),
  test(mk) { const r = mk(); r.call('Initialize'); const d = r.last('SetFireDelay')[0]; return near(d, 0) ? 'It builds, but the delay is 0: whole numbers. The pistol jams.' : d < 0 ? 'It builds, but the delay is below zero.' : d < 0.08 ? 'It builds, but ' + d.toFixed(3) + ' seconds is too fast: the pistol jams.' : d > 5 ? 'It builds, but one shot every ' + d + ' seconds?' : null; },
  info: r => { r.clear(); r.call('Initialize'); const d = r.last('SetFireDelay')[0]; return 'delay is ' + d.toFixed(2) + ' s, that is ' + (1 / d).toFixed(1) + ' shots a second'; },
});
add({
  title: 'The raycast', file: 'Scanner.cs', goal: 'The scanner sees through crates. Let Raycast fill in hit, and return what it found.', use: 'Push the crate ahead of you. What blocks the ray hides you',
  teach: 'Raycast shoots a line through the world and gives back true when it hit something. out means: this method fills the variable in for you.', names: ['out', 'hit', 'found'],
  decl: 'public class Entity { } public class RaycastHit { public float Distance; public Vec3 Point; public Entity Entity; } public static class Physics { public static bool Raycast(Vec3 origin, Vec3 direction, float maxDistance, out RaycastHit hit); } public partial class Scanner { public float range = 30f; }',
  code: cls('Scanner', `public bool IsBlocked(Vec3 eye, Vec3 toPlayer)\n{\n    RaycastHit hit;\n    bool found = Physics.Raycast(eye, toPlayer, range, ⟦→out hit⟧);\n\n    return ⟦→found⟧;\n}`),
  test(mk) { const go = v => { const r = mk(); r.host.Raycast = () => v; return r.call('IsBlocked', Cpp.vec(), Cpp.vec(1)); }; return go(false) ? 'It builds, but it says "blocked" when the ray hit nothing.' : go(true) ? null : 'It builds, but it says "not blocked" when the ray did hit something.'; },
});
add({
  title: 'While the stairs are short', file: 'Stairs.cs', goal: 'This while loop never ends, because level never changes. Count it up inside the loop.', use: 'Climb the new stairs',
  teach: 'while repeats as long as its condition is true. Something inside must make it false one day.', names: ['level'],
  decl: 'public partial class Stairs { public int level = 0; public void SpawnStep(int level); }',
  code: cls('Stairs', `public void Build()\n{\n    while (level < 5)\n    {\n        SpawnStep(level);\n        ⟦→level++;⟧\n    }\n}`),
  test(mk) { const r = mk(); r.call('Build'); const n = r.log.map(l => l.a[0]); return n.length === 5 && n.every((x, i) => x === i) ? null : 'It builds, but it made the steps ' + n.slice(0, 8).join(', ') + '. It should be 0, 1, 2, 3, 4.'; },
});
// ---- Night Yard
add({
  title: 'Give the guard a job', file: 'Guard.cs', goal: 'The guard stands in your way with his shield. Make him start in the state Patrol of the enum EState.', use: 'His shield stops shots from the front. Shoot him in the back when he turns',
  teach: 'An enum is a list of named states. You always write its name in front: EState.Patrol.', names: ['state', 'EState'], decl: '',
  code: `public enum EState\n{\n    Idle, Patrol, Attack\n}\n\npublic class Guard\n{\n    private EState state = EState.Idle;\n\n    public void Start()\n    {\n        ⟦state = Patrol;→state = EState.Patrol;⟧\n    }\n}`,
  test(mk) { const r = mk(); r.call('Start'); const s = r.get('state'); return s === 'EState::Patrol' ? null : 'It builds, but the guard starts in ' + String(s).replace('::', '.') + '.'; },
});
add({
  title: 'Bait the brute', file: 'Brute.cs', goal: 'The brute should charge when you are closer than sightRange. Now he only reacts when you are far away.', use: 'Stand by the barricade, let him charge, jump on the ledge. He breaks it for you',
  teach: 'This is the heart of a simple AI: measure the distance, compare it, change the state.', names: ['distance', 'sightRange', 'state', 'EState.Charge'],
  decl: 'public enum EState { Idle, Charge, Stunned } public partial class Brute { public EState state = EState.Idle; public float sightRange = 12f; }',
  code: cls('Brute', `public void Think(Vec3 myPos, Vec3 playerPos)\n{\n    float distance = myPos.GetDistance(playerPos);\n\n    ⟦if (distance > sightRange)→if (distance < sightRange)⟧\n        state = EState.Charge;\n}`),
  test(mk) { const go = d => { const r = mk(); r.call('Think', Cpp.vec(), Cpp.vec(d)); return r.get('state') === 'EState::Charge'; }; return !go(5) ? 'It builds, but at 5 m he ignores you.' : go(30) ? 'It builds, but he sees you from 30 m. His range is 12.' : null; },
});
add({
  title: 'Turn the turret', file: 'Turret.cs', goal: 'The turret shoots at you. It should fire only when the target is in the team ETeam.Enemy.', use: 'Let the turret help you against the wave',
  teach: 'You can chain calls: target.GetTeam() gives a team back, and == compares it right away.', names: ['target', 'GetTeam()', 'ETeam.Enemy'],
  decl: 'public enum ETeam { Player, Enemy } public class Actor { public ETeam GetTeam(); } public partial class Turret { public void Fire(Actor target); }',
  code: `// public enum ETeam { Player, Enemy }\n\n` + cls('Turret', `public void OnTargetSeen(Actor target)\n{\n    ⟦if (target.GetTeam() == ETeam.Player)→if (target.GetTeam() == ETeam.Enemy)⟧\n        Fire(target);\n}`),
  test(mk) { const go = t => { const r = mk(); r.host.GetTeam = t; r.call('OnTargetSeen', r.stub('Actor')); return r.count('Fire') > 0; }; return go('ETeam::Player') ? 'It builds, but the turret still shoots at you.' : go('ETeam::Enemy') ? null : 'It builds, but now it shoots at nobody.'; },
});
add({
  title: 'Override the drone', file: 'CarrierDrone.cs', goal: 'The carrier drone should do its own Update instead of the one from Drone. override found no method with this name.', use: 'Hop from drone to drone',
  teach: 'virtual in the base class allows it, override in yours does it. A spelling mistake becomes an error instead of a bug.', names: ['Update(float frameTime)', 'override'],
  decl: 'public class Drone { public virtual void Update(float frameTime); public virtual void PowerOff(); public void MoveUpAndDown(float frameTime); }',
  code: `public class CarrierDrone : Drone\n{\n    ⟦public override void Updte(float frameTime)→public override void Update(float frameTime)⟧\n    {\n        MoveUpAndDown(frameTime);\n    }\n}`,
  test(mk, prog) { const f = prog.known.classes.CarrierDrone.m.Update; if (!f || !f.fn.body) return "It builds, but Drone's own Update still runs. Yours needs the name Update."; if (!f.fn.mods.has('override')) return "It builds, with a warning: without override, Drone's own Update still runs."; const r = mk(); r.call('Update', 0.1); return r.count('MoveUpAndDown') ? null : 'It builds, but the drone does not move.'; },
});
add({
  title: 'Switch off the swarm', file: 'Swarm.cs', goal: 'Go through the whole list drones and switch every drone off. The line uses a colon, which is C++.', use: 'Dead drones hold still. Use them as steps',
  teach: 'foreach (Type name in list) visits every item in a list. No counter, no index.', names: ['drones', 'drone', 'Drone'],
  decl: 'public class Drone { public void PowerOff(); } public partial class Swarm { public List<Drone> drones; }',
  code: `// List<Drone> drones;\n\n` + cls('Swarm', `public void PowerOff()\n{\n    ⟦foreach (Drone drone : drones)→foreach (Drone drone in drones)⟧\n        drone.PowerOff();\n}`),
  test(mk) { const r = mk(); r.set('drones', [1, 2, 3, 4].map(() => r.stub('Drone'))); r.call('PowerOff'); const n = new Set(r.log.map(l => l.o)).size; return n === 4 ? null : 'It builds, but only ' + n + ' of 4 drones went off.'; },
});
add({
  title: 'Get the component', file: 'RepairStation.cs', goal: 'Ask entity for its Health component and keep it in health. The type goes between < >.', use: 'Cross the acid rain. The repair field heals you',
  teach: 'GetComponent<Health>() finds a component on an entity, or gives null. You meet this line in C# for almost every game engine.', names: ['entity', 'GetComponent<Type>()', 'Health', 'health'],
  decl: 'public class Health { public void Heal(int amount); } public class Pistol { public void Fire(); } public class Entity { public T GetComponent<T>(); } public partial class RepairStation { }',
  code: cls('RepairStation', `public void OnPlayerNear(Entity entity)\n{\n    ⟦Health health = entity.GetComponent();→Health health = entity.GetComponent<Health>();⟧\n\n    if (health != null)\n        health.Heal(10);\n}`),
  test(mk) { const r = mk(); r.call('OnPlayerNear', r.stub('Entity')); if (!r.count('Heal')) return 'It builds, but nobody gets healed.'; r.clear(); r.host.GetComponent = () => null; r.call('OnPlayerNear', r.stub('Entity')); return null; },
});
// ---- The Core
add({
  title: 'Drop the shield', file: 'CoreGuardian.cs', goal: 'The guardian needs its power for its big attack. Turn the shield off while it is charging: shieldOn is the opposite of isCharging.', use: 'Jump the shockwaves. When the core glows white, shoot it',
  teach: '! turns true into false and false into true. Read it as "not".', names: ['shieldOn', 'isCharging'],
  decl: 'public partial class CoreGuardian { public bool shieldOn = true; public bool isCharging = false; }',
  code: cls('CoreGuardian', `public void UpdateShield()\n{\n    ⟦→shieldOn = !isCharging;⟧\n}`),
  test(mk) { const r = mk(); r.set('isCharging', true).call('UpdateShield'); if (r.get('shieldOn')) return 'It builds, but while it charges the shield is still on.'; r.set('isCharging', false).call('UpdateShield'); return r.get('shieldOn') ? null : 'It builds, but the shield never comes back. "The opposite of" is one line with ! in it.'; },
});
add({
  title: 'Break the repair', file: 'CoreGuardian.cs', goal: 'After every Slam the guardian also repairs itself. End case 1, so it does not run on into the default case.', use: 'Now the damage stays. Finish the guardian',
  teach: 'Every case ends with break; . C++ lets you forget it and runs on. C# makes it an error.', names: ['break'],
  decl: 'public partial class CoreGuardian { public int attack = 0; public void FireOrbs(); public void Slam(); public void Repair(); }',
  code: cls('CoreGuardian', `public void NextAttack()\n{\n    switch (attack)\n    {\n        case 0:\n            FireOrbs();\n            break;\n        case 1:\n            Slam();\n            ⟦→break;⟧\n        default:\n            Repair();\n            break;\n    }\n}`),
  test(mk) { const r = mk(); r.set('attack', 1).call('NextAttack'); return r.count('Repair') ? 'It builds, but after Slam it still repairs itself.' : !r.count('Slam') ? 'It builds, but Slam is gone.' : null; },
});
add({
  title: 'The last build', file: 'Program.cs', goal: 'Start the forge: make a new Forge and keep it in forge, then call Build() on it.', use: 'Watch',
  teach: 'Every C# program starts in Main(). new makes an object from a class. return 0 tells the system: all went well.', names: ['Forge', 'forge', 'new', 'Build()'],
  decl: 'public class Forge { public void Build(); }',
  code: `using System;\n\npublic static class Program\n{\n    public static int Main()\n    {\n        ⟦→var forge = new Forge();⟧\n        ⟦→forge.Build();⟧\n        return 0;\n    }\n}`,
  test(mk) { const r = mk(), v = r.call('Main'); return !r.count('Build') ? 'It builds, but the forge never starts: Build() is not called.' : v === 0 ? null : 'It builds, but the program ends with ' + v + ', which means an error.'; },
});
Objectives.add('cs', { name: 'C#', list: O, compile: CSharp.compile, paint: CSharp.paint });
})(typeof window !== 'undefined' ? window : globalThis);
