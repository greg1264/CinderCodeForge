// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// The Lua 5.1 version of the 32 objectives (same numbers and levels as objectives.js), in the style of CRYENGINE entity scripts.
//   decl   a real Lua script that runs first. host("Open") = a method of the engine, func("X") = a plain engine function.
//   self   the table the level works with.   enums   fields that hold a state name.
(function (root) {
'use strict';
const near = (a, b) => Math.abs(a - b) < 1e-4, O = [], add = o => { o.n = O.length + 1; O.push(o); };

// ---- Boot Bay
add({
  title: 'Wake up', file: 'Player.lua', self: 'Player', goal: 'Your legs have no power. The function is never closed: one word is missing.', use: 'Walk to the right: D or Right arrow',
  teach: 'Lua has no { } around code. Every function, if and loop is closed with the word end.', names: ['end'], decl: 'Player = { canMove = false }',
  code: `function Player:Start()\n    self.canMove = true\n⟦→end⟧`,
  test(mk) { const r = mk(); r.call('Start'); return r.get('canMove') ? null : 'It runs, but canMove is still false.'; },
});
add({
  title: 'Run', file: 'Player.lua', self: 'Player', goal: 'Holding Shift should set speed to self.runSpeed. Right now the line only compares the two.', use: 'The tiles ahead fall when you step on them. Hold Shift and run across',
  teach: '= puts a value in a variable. == asks if two values are the same. A line in Lua can not only ask.', names: ['speed', 'self.runSpeed', 'self.walkSpeed'],
  decl: 'Player = { walkSpeed = 4, runSpeed = 8, shiftHeld = false, SetSpeed = host("SetSpeed", nil, "number") }',
  code: `function Player:UpdateSpeed()\n    local speed = self.walkSpeed\n    if self.shiftHeld then\n        ⟦speed == self.runSpeed→speed = self.runSpeed⟧\n    end\n    self:SetSpeed(speed)\nend`,
  test(mk) { const r = mk(); r.set('shiftHeld', true).call('UpdateSpeed'); const run = r.last('SetSpeed')[0]; if (near(run, 4)) return 'It runs, but with Shift held the speed is still the walk speed. A local inside the if is a new variable that is gone after end.'; if (!near(run, 8)) return 'It runs, but with Shift held the speed is ' + run + ', not self.runSpeed (8).'; r.set('shiftHeld', false).call('UpdateSpeed'); return near(r.last('SetSpeed')[0], 4) ? null : 'Now you always run, even without Shift.'; },
});
add({
  title: 'Jump', file: 'Player.lua', self: 'Player', goal: 'When you press jump, self.velocity.z (up) must become self.jumpSpeed. Write that line.', use: 'Jump the pits: Space. Run first for the wide one',
  teach: 'self is the object this function belongs to. Its values are always reached through it: self.jumpSpeed. In CRYENGINE z is up.', names: ['self.velocity.z', 'self.jumpSpeed'],
  decl: 'Player = { velocity = { x = 0, y = 0, z = 0 }, jumpSpeed = 7, jumpPressed = false, IsOnGround = host("IsOnGround", true) }',
  code: `function Player:UpdateJump()\n    if self.jumpPressed and self:IsOnGround() then\n        ⟦→self.velocity.z = self.jumpSpeed⟧\n    end\nend`,
  test(mk) { const r = mk(); r.set('jumpPressed', true).call('UpdateJump'); const v = r.get('velocity'); if (!v || typeof v !== 'object') return 'It runs, but it replaced the whole velocity. Only change its z.'; if (v.z === undefined) return 'It runs, but velocity.z is nil now: Lua found nothing under the name you wrote.'; if (v.z === 0 && (v.x || v.y)) return 'It runs, but you fly sideways. Up is z.'; if (!(v.z > 0)) return v.z < 0 ? 'It runs, but the jump goes down.' : 'It runs, but nothing happens on jump: velocity.z is still 0.'; return near(v.z, 7) ? null : 'It runs, but velocity.z is ' + v.z + ' and should be self.jumpSpeed (7).'; },
});
add({
  title: 'Tune the jump', file: 'Player.lua', self: 'Player', goal: 'The wall is 2 m high and live wires hang above it. Pick a jumpSpeed that clears the wall but not the wires. Jump height = speed x speed / 50. Aim for 2.2 m to 2.6 m. And the number itself does not load yet.', use: 'Jump over the wall, under the wires',
  teach: 'Lua has one kind of number: 11 or 10.5, with nothing behind it. The f is C++.', names: ['jumpSpeed'], decl: '',
  code: `Player =\n{\n    walkSpeed = 4,\n    runSpeed  = 8,\n    jumpSpeed = ⟦7.0f→11⟧,   -- m/s, straight up\n}`,
  test(mk) { const v = mk().get('jumpSpeed'); return typeof v !== 'number' ? 'It runs, but jumpSpeed is ' + (v === undefined ? 'nil' : 'not a number') + '.' : !(v > 0) ? 'It runs, but with a speed of ' + v + ' you never leave the ground.' : v > 40 ? 'It runs, but ' + v + ' m/s would put you through the roof. Try something under 40.' : null; },
  info: r => { const v = r.get('jumpSpeed'); return 'jump height is now ' + (v * v / 50).toFixed(2) + ' m'; },
});
add({
  title: 'Open the door', file: 'DoorSwitch.lua', self: 'DoorSwitch', goal: 'The switch calls its door with a dot, and then the door does not know that it is meant.', use: 'Go through the door',
  teach: 'door:Open() with a colon hands the door itself to the function, as self. With a dot, self is nil. This is the best known mistake in Lua.', names: ['self.door', 'Open()'],
  decl: 'Door = { Open = host("Open"), Close = host("Close") }\nDoorSwitch = { door = Door }',
  code: `function DoorSwitch:OnUse()\n    ⟦self.door.Open()→self.door:Open()⟧\nend`,
  test(mk) { const r = mk(); r.call('OnUse'); return r.count('Close') ? 'It runs, but it closes the door.' : r.count('Open') ? null : 'It runs, but the door never gets the Open call.'; },
});
// ---- Lift Shaft
add({
  title: 'The locked door', file: 'LockedDoor.lua', self: 'LockedDoor', goal: 'Open the door only for a player who has the key. Ask player with HasKey().', use: 'Get the key from the ledge above, mind the hammer, then press E at the door',
  teach: 'if question then ... end. No ( ) needed around the question, but the word then is.', names: ['player', 'HasKey()'],
  decl: 'Player = { HasKey = host("HasKey", false) }\nLockedDoor = { Open = host("Open"), PlayDenied = host("PlayDenied") }',
  code: `function LockedDoor:OnUse(player)\n    if ⟦→player:HasKey()⟧ then\n        self:Open()\n    else\n        self:PlayDenied()\n    end\nend`,
  test(mk) { const r = mk(), p = r.stub('Player'); r.host.HasKey = false; r.call('OnUse', p); if (r.count('Open')) return 'It runs, but the door opens for everybody, key or not.'; r.clear(); r.host.HasKey = true; r.call('OnUse', p); return r.count('Open') ? null : 'It runs, but the door stays shut even with the key.'; },
});
add({
  title: 'Climb the ladder', file: 'Ladder.lua', self: 'Ladder', goal: 'The climb speed is the input times self.climbSpeed. The operator between them is gone.', use: 'Climb: hold W or Up on the ladder. Wait for the steam',
  teach: 'Lua needs * to multiply. A table like velocity is never copied when you hand it over: change it here, and it changes for everybody.', names: ['velocity.z', 'self.climbInput', 'self.climbSpeed'],
  decl: 'Ladder = { climbInput = 0, climbSpeed = 4 }',
  code: `function Ladder:UpdateClimb(velocity)\n    -- climbInput: 1 = up, -1 = down, 0 = hold still\n    ⟦velocity.z = self.climbInput self.climbSpeed→velocity.z = self.climbInput * self.climbSpeed⟧\nend`,
  test(mk) { const go = i => { const r = mk(), v = Cpp.vec(); r.set('climbInput', i).call('UpdateClimb', v); return v.z; }; if (!near(go(0), 0)) return 'It runs, but you climb without pressing anything.'; if (!near(go(1), 4)) return 'It runs, but holding up gives a speed of ' + go(1) + ' and it should be 4.'; return near(go(-1), -4) ? null : 'It runs, but you can not climb down.'; },
});
add({
  title: 'The runaway platform', file: 'Platform.lua', self: 'Platform', goal: 'The platform turns around at the right end, but never at the left end. Write the if for the left: self.x smaller than self.leftEnd.', use: 'Ride the platform across',
  teach: '< means smaller than, > means bigger than. The line of an if ends with then.', names: ['self.x', 'self.leftEnd', 'self.rightEnd', 'then'],
  decl: 'Platform = { x = 0, dir = 1, speed = 3, leftEnd = 0, rightEnd = 10 }',
  code: `function Platform:Update(frameTime)\n    self.x = self.x + self.dir * self.speed * frameTime\n\n    if self.x > self.rightEnd then\n        self.dir = -1\n    end\n    ⟦→if self.x < self.leftEnd then⟧\n        self.dir = 1\n    end\nend`,
  test(mk) { const r = mk(); let lo = 99, hi = -99, turns = 0, d = 1; for (let i = 0; i < 1200; i++) { r.call('Update', 1 / 60); const x = r.get('x'); lo = Math.min(lo, x); hi = Math.max(hi, x); if (r.get('dir') !== d) { d = r.get('dir'); turns++; } } if (hi > 12) return 'It runs, but now the platform runs away to the right.'; if (lo < -2) return 'It runs, but the platform still runs away to the left.'; return turns >= 4 && turns < 60 && lo < 1 ? null : 'It runs, but the platform never makes the full trip from left to right.'; },
});
add({
  title: 'Build a bridge', file: 'Bridge.lua', self: 'Bridge', goal: 'A for loop in Lua ends its first line with do, not then. The gap also needs 8 planks, not 3.', use: 'Cross the bridge',
  teach: 'for i = first, last do. i runs 1, 2, 3 ... up to and including the last. Lua counts from 1, not from 0.', names: ['self:SpawnPlank(index)', 'do'],
  decl: 'Bridge = { SpawnPlank = host("SpawnPlank", nil, "number") }',
  code: `function Bridge:Build()\n    ⟦for i = 1, 3 then→for i = 1, 8 do⟧\n        self:SpawnPlank(i)\n    end\nend`,
  test(mk) { const r = mk(); r.call('Build'); const n = r.log.filter(l => l.f === 'SpawnPlank').map(l => l.a[0]); if (!n.length) return 'It runs, but the loop never does anything: no plank at all.'; if (n.length > 40) return 'It runs, but ' + n.length + ' planks? The forge has 40.'; return n.includes(1) ? null : 'It runs, but plank 1, the first one, is missing.'; },
  info: r => { r.clear(); r.call('Build'); return r.log.filter(l => l.f === 'SpawnPlank' && l.a[0] >= 1 && l.a[0] <= 8).length + ' planks spawned (the gap needs 8)'; },
});
add({
  title: 'The heavy plate', file: 'PressurePlate.lua', self: 'PressurePlate', goal: 'The gate opens at 50 kg or more. The operator is typed the wrong way round.', use: 'You weigh 40 kg, the crate 60. Push the crate onto the plate',
  teach: '"Bigger or equal" is >= . The = always comes second. Not equal is ~= in Lua.', names: ['self.weight', 'self.gate'],
  decl: 'Gate = { Open = host("Open"), Close = host("Close") }\nPressurePlate = { weight = 0, gate = Gate }',
  code: `function PressurePlate:Update()\n    if ⟦self.weight => 50→self.weight >= 50⟧ then\n        self.gate:Open()\n    else\n        self.gate:Close()\n    end\nend`,
  test(mk) { const opens = w => { const r = mk(); r.set('weight', w).call('Update'); return r.count('Open') > 0; }; if (opens(0)) return 'It runs, but the gate is open with nothing on the plate.'; if (opens(40)) return 'It runs, but 40 kg is enough now. It should need 50.'; if (!opens(60)) return 'It runs, but the 60 kg crate does not open the gate.'; return opens(50) ? null : 'It runs, but exactly 50 kg does not count. "50 or more" is >= .'; },
});
add({
  title: 'Send the lift up', file: 'Lift.lua', self: 'Lift', goal: 'GetTarget() gives nothing back, and nothing is nil. Give back self.topHeight when someone is on the lift, and 0 when not.', use: 'Stand on the lift',
  teach: 'return hands a value back to whoever called. A function without return gives nil. return must be the last line before end or else.', names: ['return', 'self.topHeight', 'self.hasRider'],
  decl: 'Lift = { hasRider = false, topHeight = 8 }',
  code: `function Lift:GetTarget()\n    if self.hasRider then\n        ⟦→return self.topHeight⟧\n    end\n    ⟦→return 0⟧\nend`,
  test(mk) { const r = mk(); r.set('hasRider', true); const a = r.call('GetTarget'); r.set('hasRider', false); const b = r.call('GetTarget'); if (a === undefined) return 'It runs, but with you on it GetTarget() gives nil: nothing.'; if (!near(a, 8)) return 'It runs, but with you on it the lift goes to ' + a + ' m, not to the top (8 m).'; return b === undefined ? 'It runs, but for the empty lift GetTarget() gives nil: nothing.' : near(b, 0) ? null : 'It runs, but the empty lift does not come back down.'; },
});
// ---- The Smithy
add({
  title: 'Get some health', file: 'Player.lua', self: 'Player', goal: 'You have no health yet, so every hit is the last. Give health the value 100. The line uses a colon.', use: 'Run through the steam. Each jet costs 15 health',
  teach: 'A table holds values as name = value, with a comma between them. A comma after the last one is fine.', names: ['health'], decl: '',
  code: `Player =\n{\n    runSpeed = 8,\n    ⟦health: 100,→health = 100,⟧\n}`,
  test(mk) { const v = mk().get('health'); return v === undefined ? 'It runs, but there is no health in the table.' : typeof v !== 'number' ? 'It runs, but health is not a number.' : v < 60 ? 'It runs, but ' + v + ' health is not enough for the jets.' : v > 100 ? 'It runs, but the health bar ends at 100.' : null; },
  info: r => 'you now have ' + r.get('health') + ' health',
});
add({
  title: 'Swing the hammer', file: 'Hammer.lua', self: 'Hammer', goal: 'Play the animation that is called swing. The name is a text.', use: 'Hit the jammed lever: F or right mouse button',
  teach: 'Text goes between quotes, "swing" or \'swing\'. Without them Lua looks for a variable called swing, finds nothing, and hands over nil.', names: ['self.animation', 'Play(name)', 'the animation "swing"'],
  decl: 'Animation = { Play = host("Play", nil, "string") }\nHammer = { animation = Animation, isSwinging = false }',
  code: `function Hammer:Attack()\n    if self.isSwinging then\n        return\n    end\n    ⟦self.animation:Play(swing)→self.animation:Play("swing")⟧\n    self.isSwinging = true\nend`,
  test(mk) { const r = mk(); r.call('Attack'); const a = r.last('Play'); return !a ? 'It runs, but no animation is played.' : a[0] === 'swing' ? null : 'It runs, but there is no animation called "' + a[0] + '". It is "swing", small letters.'; },
});
add({
  title: 'Check before you hit', file: 'Hammer.lua', self: 'Hammer', goal: 'FindTarget gives back nil when nothing is in reach, and then the script stops with an error. Write the if that catches it.', use: 'Smash the cracked walls. Three hits each',
  teach: 'nil means: nothing. An if treats nil and false as no, and everything else as yes, so not target is enough.', names: ['target', 'nil', 'not', 'then'],
  decl: 'Breakable = { TakeHit = host("TakeHit") }\nHammer = { FindTarget = host("FindTarget") }',
  code: `function Hammer:OnSwing()\n    local target = self:FindTarget(1.5)\n\n    ⟦→if not target then⟧\n        return\n    end\n\n    target:TakeHit(25)\nend`,
  test(mk) { const r = mk(); r.host.FindTarget = () => null; r.call('OnSwing'); r.clear(); r.host.FindTarget = () => r.stub('Breakable'); r.call('OnSwing'); return r.count('TakeHit') ? null : 'It runs, but the hammer never hits: it returns when there IS a target.'; },
});
add({
  title: 'The hit listener', file: 'ForgeBell.lua', self: 'ForgeBell', goal: 'The bell never hears a hit. First: add this bell as a listener. Second: count self.hits up by one. Lua has no ++.', use: 'Ring the bell three times with the hammer',
  teach: 'A listener signs up once, then its function is called every time. And Lua counts the long way: self.hits = self.hits + 1.', names: ['self.hitSystem', 'AddListener(listener)', 'self', 'self.hits'],
  decl: 'HitSystem = { AddListener = host("AddListener"), RemoveListener = host("RemoveListener") }\nForgeBell = { hitSystem = HitSystem, hits = 0, OpenShutter = host("OpenShutter") }',
  code: `function ForgeBell:OnInit()\n    ⟦→self.hitSystem:AddListener(self)⟧\nend\n\nfunction ForgeBell:OnHit(hit)\n    ⟦self.hits++→self.hits = self.hits + 1⟧\n    if self.hits >= 3 then\n        self:OpenShutter()\n    end\nend`,
  test(mk) { const r = mk(), h = { damage: 25, pos: Cpp.vec() }; r.call('OnInit'); if (!r.count('AddListener')) return 'It runs, but the bell never signed up with AddListener.'; if (r.last('AddListener')[0] !== r.self) return 'It runs, but the wrong thing signed up. The bell itself is: self'; r.call('OnHit', h); r.call('OnHit', h); if (r.count('OpenShutter')) return 'It runs, but the shutter opens too early.'; r.call('OnHit', h); return r.count('OpenShutter') ? null : 'It runs, but after 3 hits self.hits is ' + r.get('hits') + '.'; },
});
add({
  title: 'Things that should die', file: 'Scuttler.lua', self: 'Scuttler', goal: 'Scuttlers never die: 25 damage a hit takes 50 health to 25, to 0, to -25, and = is not a question. They should die at 0 or below.', use: 'Beat all three scuttlers with the hammer',
  teach: 'In C++ a single = in an if builds and is a famous bug. Lua refuses to load it.', names: ['self.health', 'self:Die()'],
  decl: 'Scuttler = { health = 50, Die = host("Die") }',
  code: `function Scuttler:OnHit(hit)\n    self.health = self.health - hit.damage\n\n    ⟦if self.health = 0 then→if self.health <= 0 then⟧\n        self:Die()\n    end\nend`,
  test(mk) { const h = d => ({ damage: d, pos: Cpp.vec() }), r = mk(); r.call('OnHit', h(20)); if (r.count('Die')) return 'It runs, but it dies with 30 health left.'; r.call('OnHit', h(30)); const at0 = r.count('Die'); r.call('OnHit', h(20)); return !r.count('Die') ? 'It runs, but it never dies.' : at0 ? null : 'It runs, but with exactly 0 health it lives on.'; },
});
add({
  title: 'Tame the flames', file: 'FlameJet.lua', self: 'FlameJet', goal: 'The jet should switch every 1.5 seconds. The timer counts up but is never set back to zero.', use: 'Go through between the flames',
  teach: 'frameTime is the time since the last frame. Add it up and you have a clock. Set it back to 0 to start over.', names: ['self.timer', 'self:Toggle()'],
  decl: 'FlameJet = { timer = 0, Toggle = host("Toggle") }',
  code: `function FlameJet:Update(frameTime)\n    self.timer = self.timer + frameTime\n\n    if self.timer >= 1.5 then\n        self:Toggle()\n        ⟦→self.timer = 0⟧\n    end\nend`,
  test(mk) { const r = mk(); for (let i = 0; i < 600; i++) r.call('Update', 1 / 60); const n = r.count('Toggle'); return n > 12 ? 'It runs, but after 1.5 seconds the jet flickers every frame: self.timer is never back at 0.' : n >= 5 && n <= 7 ? null : 'It runs, but in 10 seconds the jet switched ' + n + ' times. It should be 6.'; },
});
// ---- Firing Range
add({
  title: 'Load the pistol', file: 'Pistol.lua', self: 'Pistol', goal: 'The pistol does not load: a word is misspelled in the first line. It holds 6 rounds.', use: 'Pick up the pistol on the far ledge',
  teach: 'local makes a variable that only this file sees. Without local it is global, for every script in the game. And Lua cares about capitals.', names: ['local', 'magSize'], decl: '',
  code: `⟦Local magSize = 6→local magSize = 6⟧\n\nPistol =\n{\n    ammo = magSize,\n    reserve = 30,\n}`,
  test(mk) { const r = mk(), v = r.get('ammo'); if (v === undefined) return 'It runs, but ammo is nil: magSize does not exist when the table is made.'; if (r.G.get('magSize') !== undefined) return 'It runs, but magSize is global now, so every script can change it. Put local in front.'; return v === 6 ? null : 'It runs, but the magazine holds 6 rounds and ammo is ' + v + '.'; },
});
add({
  title: 'Pull the trigger', file: 'Pistol.lua', self: 'Pistol', goal: 'Fire only with rounds left, and take one round off self.ammo for every shot.', use: 'Shoot the three targets: left mouse button, or K. Each one drops a piece of bridge',
  teach: 'Careful: 0 counts as yes in Lua. if self.ammo then is true with an empty magazine, so compare with > 0.', names: ['self.ammo', 'self:SpawnBullet()'],
  decl: 'Pistol = { ammo = 6, SpawnBullet = host("SpawnBullet"), PlayEmptyClick = host("PlayEmptyClick") }',
  code: `function Pistol:Fire()\n    if ⟦→self.ammo > 0⟧ then\n        self:SpawnBullet()\n        ⟦→self.ammo = self.ammo - 1⟧\n    else\n        self:PlayEmptyClick()\n    end\nend`,
  test(mk) { const r = mk(); r.set('ammo', 2).call('Fire'); if (!r.count('SpawnBullet')) return 'It runs, but with 2 rounds left no shot comes out.'; if (r.get('ammo') !== 1) return 'It runs, but after one shot self.ammo went from 2 to ' + r.get('ammo') + '. It should be 1.'; r.call('Fire'); if (r.count('SpawnBullet') !== 2) return 'It runs, but the last round does not fire.'; r.call('Fire'); return r.count('SpawnBullet') > 2 ? 'It runs, but you can shoot with an empty magazine: 0 counts as yes in Lua.' : null; },
});
add({
  title: 'Reload', file: 'Pistol.lua', self: 'Pistol', goal: 'Put the missing rounds in the magazine, and take the same number out of self.reserve. The lines use += and -=, which Lua does not have.', use: 'Shoot all eight moving targets. Reload: R',
  teach: 'Lua has no short form for this. Write the variable twice: a = a + b.', names: ['self.ammo', 'self.reserve', 'missing'],
  decl: 'Pistol = { ammo = 0, magSize = 6, reserve = 30 }',
  code: `function Pistol:Reload()\n    local missing = self.magSize - self.ammo\n    if self.reserve < missing then\n        return\n    end\n\n    ⟦self.ammo += missing→self.ammo = self.ammo + missing⟧\n    ⟦self.reserve -= missing→self.reserve = self.reserve - missing⟧\nend`,
  test(mk) { const r = mk(); r.set('ammo', 2).set('reserve', 30).call('Reload'); if (r.get('ammo') !== 6) return 'It runs, but with 2 rounds in it, a reload leaves ' + r.get('ammo') + ' in the magazine. It should be 6.'; return r.get('reserve') === 26 ? null : 'It runs, but the reserve went from 30 to ' + r.get('reserve') + '. It should be 26.'; },
});
add({
  title: 'Fire faster', file: 'Pistol.lua', self: 'Pistol', goal: 'The delay is 1 divided by shotsPerSecond, which is 5. But the script can not find it, because it belongs to the pistol.', use: 'Hold fire on the power cell. It leaks, so shoot fast',
  teach: 'A name alone is a local or global variable. What belongs to the object always needs self. in front. Lua does not warn you: it just finds nil.', names: ['self.shotsPerSecond', 'self:SetFireDelay(seconds)'],
  decl: 'Pistol = { shotsPerSecond = 5, SetFireDelay = host("SetFireDelay", nil, "number") }',
  code: `function Pistol:OnInit()\n    ⟦local delay = 1 / shotsPerSecond→local delay = 1 / self.shotsPerSecond⟧\n    self:SetFireDelay(delay)\nend`,
  test(mk) { const r = mk(); r.call('OnInit'); const d = Number(r.last('SetFireDelay')[0]); return near(d, 0) ? 'It runs, but the delay is 0. The pistol jams.' : d < 0 ? 'It runs, but the delay is below zero.' : d < 0.08 ? 'It runs, but ' + d.toFixed(3) + ' seconds is too fast: the pistol jams.' : d > 5 ? 'It runs, but one shot every ' + d + ' seconds?' : null; },
  info: r => { r.clear(); r.call('OnInit'); const d = r.last('SetFireDelay')[0]; return 'delay is ' + d.toFixed(2) + ' s, that is ' + (1 / d).toFixed(1) + ' shots a second'; },
});
add({
  title: 'The raycast', file: 'Scanner.lua', self: 'Scanner', goal: 'The scanner sees through crates. Give the raycast the types to look for, ent_all, and return true when hits is above 0.', use: 'Push the crate ahead of you. What blocks the ray hides you',
  teach: 'Physics.RayWorldIntersection shoots a line through the world and gives back how many things it hit. Physics is no object with its own values, so here the dot is right.', names: ['ent_all', 'hits'],
  decl: 'ent_static = 1 ent_rigid = 4 ent_all = 287\nPhysics = { RayWorldIntersection = func("RayWorldIntersection", 0) }\nScanner = { id = 7 }',
  code: `function Scanner:IsBlocked(eye, toPlayer)\n    -- position, direction, how many hits, which types, who to skip\n    local hits = Physics.RayWorldIntersection(\n        eye, toPlayer, 1, ⟦→ent_all⟧, self.id)\n\n    return ⟦→hits > 0⟧\nend`,
  test(mk) { const go = n => { const r = mk(); r.host.RayWorldIntersection = () => n; const v = r.call('IsBlocked', Cpp.vec(), Cpp.vec(1)); const t = r.last('RayWorldIntersection'); if (t[3] === undefined) return 'nil'; return v !== undefined && v !== false; }; const a = go(0); return a === 'nil' ? 'It runs, but the types are nil, so the ray looks for nothing.' : a ? 'It runs, but it says "blocked" when the ray hit nothing. 0 counts as yes in Lua.' : go(1) ? null : 'It runs, but it says "not blocked" when the ray did hit something.'; },
});
add({
  title: 'While the stairs are short', file: 'Stairs.lua', self: 'Stairs', goal: 'This while loop never ends, because self.level never changes. Count it up inside the loop.', use: 'Climb the new stairs',
  teach: 'while repeats as long as its condition is true. Something inside must make it false one day, or the game hangs.', names: ['self.level'],
  decl: 'Stairs = { level = 1, SpawnStep = host("SpawnStep", nil, "number") }',
  code: `function Stairs:Build()\n    while self.level <= 5 do\n        self:SpawnStep(self.level)\n        ⟦→self.level = self.level + 1⟧\n    end\nend`,
  test(mk) { const r = mk(); r.call('Build'); const n = r.log.map(l => l.a[0]); return n.length === 5 && n.every((x, i) => x === i + 1) ? null : 'It runs, but it made the steps ' + n.slice(0, 8).join(', ') + '. It should be 1, 2, 3, 4, 5.'; },
});
// ---- Night Yard
add({
  title: 'Give the guard a job', file: 'Guard.lua', self: 'Guard', goal: 'The guard stands in your way with his shield. He should patrol when he does not see you, but the script does not load: else if opens a second if that nobody closes.', use: 'His shield stops shots from the front. Shoot him in the back when he turns',
  teach: 'elseif is one word. It belongs to the same if, so one end is enough.', names: ['elseif', 'self.hasRoute', 'then'],
  decl: 'Guard = { state = "Idle", seesPlayer = false, hasRoute = true }',
  code: `function Guard:Think()\n    if self.seesPlayer then\n        self.state = "Attack"\n    ⟦else if self.hasRoute then→elseif self.hasRoute then⟧\n        self.state = "Patrol"\n    end\nend`,
  test(mk) { const r = mk(); r.call('Think'); if (r.get('state') !== 'Patrol') return 'It runs, but the guard stays in ' + r.get('state') + '.'; r.set('hasRoute', false).set('state', 'Idle').call('Think'); if (r.get('state') !== 'Idle') return 'It runs, but he also patrols without a route. Ask for self.hasRoute.'; r.set('seesPlayer', true).call('Think'); return r.get('state') === 'Attack' ? null : 'It runs, but he does not attack when he sees you.'; },
});
add({
  title: 'Bait the brute', file: 'Brute.lua', self: 'Brute', enums: { state: 'EState' }, goal: 'The brute should charge when you are closer than self.sightRange. Now he only reacts when you are far away.', use: 'Stand by the barricade, let him charge, jump on the ledge. He breaks it for you',
  teach: 'This is the heart of a simple AI: measure the distance, compare it, change the state. Lua has no enum, so states are often texts.', names: ['distance', 'self.sightRange', 'self.state', '"Charge"'],
  decl: 'Brute = { state = "Idle", sightRange = 12 }\nfunction GetDistance(a, b) local x, y, z = a.x - b.x, a.y - b.y, a.z - b.z return math.sqrt(x * x + y * y + z * z) end',
  code: `function Brute:Think(myPos, playerPos)\n    local distance = GetDistance(myPos, playerPos)\n\n    ⟦if distance > self.sightRange then→if distance < self.sightRange then⟧\n        self.state = "Charge"\n    end\nend`,
  test(mk) { const go = d => { const r = mk(); r.call('Think', Cpp.vec(), Cpp.vec(d)); return r.get('state') === 'EState::Charge'; }; return !go(5) ? 'It runs, but at 5 m he ignores you.' : go(30) ? 'It runs, but he sees you from 30 m. His range is 12.' : null; },
});
add({
  title: 'Turn the turret', file: 'Turret.lua', self: 'Turret', goal: 'The turret shoots at you. It should fire only when the team of the target is "Enemy".', use: 'Let the turret help you against the wave',
  teach: 'You can chain: target:GetTeam() gives a text back, and == compares it right away. Capitals count in texts too.', names: ['target', 'GetTeam()', '"Player"', '"Enemy"'],
  decl: 'Actor = { GetTeam = host("GetTeam", "Player") }\nTurret = { Fire = host("Fire") }',
  code: `-- GetTeam() gives "Player" or "Enemy"\n\nfunction Turret:OnTargetSeen(target)\n    ⟦if target:GetTeam() == "Player" then→if target:GetTeam() == "Enemy" then⟧\n        self:Fire(target)\n    end\nend`,
  test(mk) { const go = t => { const r = mk(); r.host.GetTeam = t; r.call('OnTargetSeen', r.stub('Actor')); return r.count('Fire') > 0; }; return go('Player') ? 'It runs, but the turret still shoots at you.' : go('Enemy') ? null : 'It runs, but now it shoots at nobody.'; },
});
add({
  title: 'Override the drone', file: 'CarrierDrone.lua', self: 'CarrierDrone', goal: 'The carrier drone gets its own Update instead of the one from Drone. But it is written with a dot, so there is no self inside.', use: 'Hop from drone to drone',
  teach: 'function Name:Update(x) is short for function Name.Update(self, x). Write and call it the same way: with a colon.', names: ['CarrierDrone', 'Update(frameTime)', ':'],
  decl: 'Drone = { MoveUpAndDown = host("MoveUpAndDown", nil, "number"), PowerOff = host("PowerOff") }\nfunction Drone:Update(frameTime) end\nCarrierDrone = { MoveUpAndDown = Drone.MoveUpAndDown, PowerOff = Drone.PowerOff, Update = Drone.Update }',
  code: `-- CarrierDrone has everything from Drone, and its own Update\n\n⟦function CarrierDrone.Update(frameTime)→function CarrierDrone:Update(frameTime)⟧\n    self:MoveUpAndDown(frameTime)\nend`,
  test(mk) { const r = mk(); r.call('Update', 0.1); return r.count('MoveUpAndDown') ? null : "It runs, but Drone's own Update still runs. Yours needs the name Update."; },
});
add({
  title: 'Switch off the swarm', file: 'Swarm.lua', self: 'Swarm', goal: 'Go through the whole list self.drones and switch every drone off. A list can not go behind in by itself: it needs ipairs.', use: 'Dead drones hold still. Use them as steps',
  teach: 'for i, item in ipairs(list) do. ipairs gives two things every time: the number and the item.', names: ['self.drones', 'ipairs(list)', 'drone'],
  decl: 'Drone = { PowerOff = host("PowerOff") }\nSwarm = { drones = {} }',
  code: `function Swarm:PowerOff()\n    ⟦for i, drone in self.drones do→for i, drone in ipairs(self.drones) do⟧\n        drone:PowerOff()\n    end\nend`,
  test(mk) { const r = mk(); r.set('drones', [1, 2, 3, 4].map(() => r.stub('Drone'))); r.call('PowerOff'); const n = new Set(r.log.map(l => l.o)).size; return n === 4 ? null : 'It runs, but only ' + n + ' of 4 drones went off.'; },
});
add({
  title: 'Get the component', file: 'RepairStation.lua', self: 'RepairStation', goal: 'Take "Health" out of the table entity.components and keep it in health. The key is a text.', use: 'Cross the acid rain. The repair field heals you',
  teach: 't["Health"] and t.Health are the same thing. t[Health] is not: it looks for a variable called Health first, and that is nil.', names: ['entity.components', '"Health"', 'health'],
  decl: 'Entity = { components = { Health = { Heal = host("Heal") }, Pistol = { Fire = host("Fire") } } }\nRepairStation = {}',
  code: `function RepairStation:OnPlayerNear(entity)\n    ⟦local health = entity.components[Health]→local health = entity.components["Health"]⟧\n\n    if health then\n        health:Heal(10)\n    end\nend`,
  test(mk) { const r = mk(); r.call('OnPlayerNear', r.stub('Entity')); return r.count('Heal') ? null : 'It runs without any error, but health is nil and nobody gets healed.'; },
});
// ---- The Core
add({
  title: 'Drop the shield', file: 'CoreGuardian.lua', self: 'CoreGuardian', goal: 'The guardian needs its power for its big attack. Turn the shield off while it is charging: self.shieldOn is the opposite of self.isCharging.', use: 'Jump the shockwaves. When the core glows white, shoot it',
  teach: 'not turns true into false and false into true. Lua has no ! .', names: ['self.shieldOn', 'self.isCharging', 'not'],
  decl: 'CoreGuardian = { shieldOn = true, isCharging = false }',
  code: `function CoreGuardian:UpdateShield()\n    ⟦→self.shieldOn = not self.isCharging⟧\nend`,
  test(mk) { const r = mk(); r.set('isCharging', true).call('UpdateShield'); const on = v => v !== undefined && v !== false; if (on(r.get('shieldOn'))) return 'It runs, but while it charges the shield is still on.'; r.set('isCharging', false).call('UpdateShield'); return on(r.get('shieldOn')) ? null : 'It runs, but the shield never comes back. "The opposite of" is one line with not in it.'; },
});
add({
  title: 'Break the repair', file: 'CoreGuardian.lua', self: 'CoreGuardian', goal: 'After every attack the guardian also repairs itself, because the if is closed too early. Repair belongs in the last branch: when it is none of the others.', use: 'Now the damage stays. Finish the guardian',
  teach: 'else catches everything that no if or elseif before it wanted. Lua has no switch, so this is how it is done.', names: ['else'],
  decl: 'CoreGuardian = { attack = 0, FireOrbs = host("FireOrbs"), Slam = host("Slam"), Repair = host("Repair") }',
  code: `function CoreGuardian:NextAttack()\n    if self.attack == 0 then\n        self:FireOrbs()\n    elseif self.attack == 1 then\n        self:Slam()\n    ⟦end→else⟧\n        self:Repair()\n    end\nend`,
  test(mk) { const go = a => { const r = mk(); r.set('attack', a).call('NextAttack'); return r; }; const s = go(1); return s.count('Repair') ? 'It runs, but after Slam it still repairs itself.' : !s.count('Slam') ? 'It runs, but Slam is gone.' : go(0).count('Repair') ? 'It runs, but after the orbs it still repairs itself.' : null; },
});
add({
  title: 'The last build', file: 'Main.lua', self: 'Forge', goal: 'Load the script of the forge: glue folder and "Forge.lua" together. The + is wrong for texts. Then call Build() on Forge.', use: 'Watch',
  teach: 'Two dots glue texts together: folder .. "Forge.lua". + is only for numbers.', names: ['folder', '..', 'Forge', 'Build()'],
  decl: 'Script = { LoadScript = func("LoadScript", true) }\nForge = { Build = host("Build") }',
  code: `local folder = "Scripts/Entities/"\n\n⟦Script.LoadScript(folder + "Forge.lua")→Script.LoadScript(folder .. "Forge.lua")⟧\n⟦→Forge:Build()⟧`,
  test(mk) { const r = mk(), s = r.last('LoadScript'); return !s ? 'It runs, but the script of the forge is never loaded.' : s[0] !== 'Scripts/Entities/Forge.lua' ? 'It runs, but it looks for the file ' + s[0] + '. It should be Scripts/Entities/Forge.lua.' : !r.count('Build') ? 'It runs, but the forge never starts: Build() is not called.' : null; },
});
Objectives.add('lua', { name: 'Lua', list: O, compile: Lua.compile, paint: Lua.paint, runs: true });
})(typeof window !== 'undefined' ? window : globalThis);
