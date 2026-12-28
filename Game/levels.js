// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// The level: one stretch per objective, left to right. All numbers in a stretch count from its own left edge and floor.
//   S.apply(prog)  what the player's finished code changes. prog.run() gives a running copy of that code.
(function (root) {
'use strict';
const V = View, W = World;
const live = f => { try { return f(); } catch (e) { if (e instanceof Cpp.RunError) return undefined; throw e; } };
const vec = (x, y) => Cpp.vec(x, 0, y);        // screen x,y -> CRYENGINE x,z

class Section {
  constructor(n, x, y) { this.n = n; this.o = Objectives.list[n - 1]; this.z = this.o.zone; this.x = x; this.y = y; this.b = new V.Batch(this.z); this.ents = []; this.spawn = 1.2; this.rise = 0; this.apply = () => {}; }
  floor(a, b, y = 0, o = {}) { W.solid(this.x + a, this.x + b, this.y + y - 16, this.y + y); V.floor(this.b, this.z, this.x + a, this.x + b, this.y + y, 12, o); }
  block(a, b, y0, y1) { W.solid(this.x + a, this.x + b, this.y + y0, this.y + y1); V.block(this.b, this.z, this.x + a, this.x + b, this.y + y0, this.y + y1); }
  ledge(a, b, y) { W.solid(this.x + a, this.x + b, this.y + y - 0.3, this.y + y, { one: true }); V.ledge(this.b, this.z, this.x + a, this.x + b, this.y + y); }
  over(a, b, y0, y1 = 14) { W.solid(this.x + a, this.x + b, this.y + y0, this.y + y1); V.block(this.b, this.z, this.x + a, this.x + b, this.y + y0, this.y + y1, 0.8); }
  lava(a, b, y = -2.6) { V.lava(this.b, this.x + a, this.x + b, this.y + y); const x0 = this.x + a, x1 = this.x + b, top = this.y + y; W.ent(this, { x: (x0 + x1) / 2, y: top - 4, w: x1 - x0, h: 4, still: true, update() { if (!W.p.dead && W.p.x > x0 - 0.2 && W.p.x < x1 + 0.2 && W.p.y < top + 0.1) { V.sparks.burst(W.p.x, top, 0xff7a20, 30, 7); W.die(); } } }); }
  ent(o, view) { o.x = this.x + (o.x || 0); o.y = this.y + (o.y || 0); return W.ent(this, o, view); }
  terminal(a, y = 0) { const t = V.model.terminal(); t.position.x = this.x + a; t.position.y = this.y + y; this.term = { x: this.x + a, y: this.y + y, view: t }; this.lampT = V.lamp(this.x + a, this.y + y + 1.6, 0.4, 0xff5a40, 10); this.show('idle'); }
  show(k) { if (!this.term) return; this.term.view.scr.material = V.mats.screens[k]; this.term.view.bulb.material = k === 'bad' ? V.mats.red : k === 'ok' ? V.mats.green : V.mats.off; this.lampT.color.set(k === 'ok' ? 0x5cf0a0 : 0xff5a40); this.lampT.on = k === 'idle' ? 0.1 : 1; }
  door(a, h = 4, o = {}) {
    if (!o.noTop) this.over(a - 0.45, a + 0.45, h, h + 10);
    const e = this.ent(Object.assign({ x: a, w: 0.5, h, solid: true, open: false, lift: 0, update(dt) { const was = this.lift; this.lift += ((this.open ? 1 : 0) - this.lift) * Math.min(1, dt * (this.open ? 5 : 7)); this.y = this.y0 + this.lift * (h - 0.15); if (this.open && was < 0.02 && this.lift > 0) W.say('snd', 'door'); }, draw() { this.view.lights[0].material = this.open ? V.mats.green : V.mats.red; } }, o), V.model.door(h, this.z));
    e.y0 = e.y; return e;
  }
  crate(a, y, s = 1.3, lo = -99, hi = 99, low = lo) {   // low: how far left it goes once it is down on the floor
    const x0 = this.x + lo, x1 = this.x + hi, xl = this.x + low, y0 = this.y;
    return this.ent({ x: a, y, w: s, h: s, solid: true, crate: true, vy: 0, ground: true, locked: false,
      push(dx) { if (this.locked) return; const d = Math.sign(dx) * Math.min(Math.abs(dx), 2.6 / 120); const was = this.x; this.solid = false; W.move(this, d, 0); this.x = Math.max(this.y < y0 + 0.3 ? xl : x0, Math.min(x1, this.x)); this.solid = true; if (Math.abs(this.x - was) > 1e-5 && Math.random() < 0.05) V.sparks.burst(this.x, this.y + 0.05, 0xffb060, 2, 2, { life: 0.2 }); },
      update(dt) { this.vy = Math.max(-20, this.vy - 25 * dt); this.solid = false; const r = W.move(this, 0, this.vy * dt); if (!r.ground && this.vy < -1) W.move(this, 3.4 * dt, 0); this.solid = true; if (r.ground) { if (this.vy < -4) { W.say('snd', 'thud'); V.cam.shake = 0.3; } this.vy = 0; } } }, V.model.crate(s));
  }
  platform(a, y, w, o) { return this.ent(Object.assign({ x: a, y: y - 0.3, w, h: 0.3, solid: true, vdy: 0.3, dx: 0, dy: 0 }, o), V.model.platform(w)); }
  jet(a, y, h, o) {   // a column of steam or fire; on = 0..1. side: it blows to the left
    const c = o.color || 0xdfe9f2, w = o.w || 0.9, side = !!o.side;
    const e = this.ent(Object.assign({ x: a, y, w: side ? h : w, h: side ? w : h, on: 1, k: 1, still: true }, o, { side, update(dt) { if (o.clock) { this.t = (this.t || 0) + dt; const q = (this.t + o.clock[2]) % (o.clock[0] + o.clock[1]); this.on = q < o.clock[0] ? 1 : 0; } this.k += ((this.on ? 1 : 0) - this.k) * Math.min(1, dt * 12); if (this.k > 0.6 && this.on && !W.p.dead && W.touch({ x: side ? this.x - h / 2 : this.x, y: this.y + 0.06, w: this.w * 0.75, h: this.h * 0.94 }, W.p)) W.hurt(o.dmg || 15); }, draw() { this.view.mat.uniforms.a.value = this.k; } }), V.model.jet(w, h, c, side));
    e.view.position.set(e.x, e.y + (side ? w / 2 : 0), 0); if (o.color) { const l = V.lamp(e.x, e.y + 1.5, 0.8, o.color, 26); V.updaters.push({ x: e.x, f: () => { l.on = e.k; } }); } return e;
  }
  crusher(a, y, w, up, period, phase) {
    const top = this.y + y + up, bot = this.y + y; const e = this.ent({ x: a, y: y + up, w, h: 1.4, t: phase, solid: false, update(dt) { this.t = (this.t + dt) % period; const q = this.t / period, was = this.y; this.y = q < 0.52 ? top : q < 0.6 ? top + (bot - top) * ((q - 0.52) / 0.08) ** 2 : q < 0.72 ? bot : bot + (top - bot) * (q - 0.72) / 0.28; if (was > bot + 0.01 && this.y <= bot + 0.01) { if (Math.abs(this.x - W.p.x) < 14) { W.say('snd', 'thud'); V.cam.shake = Math.max(V.cam.shake, 0.3); } V.sparks.burst(this.x, bot, 0xffb060, 10, 5, { life: 0.3 }); } if (!W.p.dead && W.touch({ x: this.x, y: this.y, w: w * 0.92, h: 6 }, W.p)) W.hurt(999); } }, V.model.crusher(w, 1.4)); return e;
  }
  scuttler(a, lo, hi, o = {}) {
    const S = this, x0 = this.x + lo, x1 = this.x + hi;
    return this.ent(Object.assign({ x: a, w: 0.95, h: 0.75, hp: 50, dir: -1, vx: 0, vy: 0, stag: 0, flash: 0, walk: 0, team: 'ETeam::Enemy', aim: true, code: null, sight: 7,
      update(dt) {
        const p = W.p, dx = p.x - this.x; this.stag -= dt; this.flash -= dt; const see = !p.dead && Math.abs(dx) < this.sight && Math.abs(p.y - this.y) < 2.6;
        if (this.stag <= 0) { if (see) this.dir = Math.sign(dx) || 1; else if (this.x < x0 + 0.5) this.dir = 1; else if (this.x > x1 - 0.5) this.dir = -1; this.vx += (this.dir * (see ? 3.3 : 1.5) - this.vx) * Math.min(1, dt * 6); }
        this.vy -= 25 * dt; const r = W.move(this, this.vx * dt, this.vy * dt); if (r.ground) this.vy = 0; this.ground = !!r.ground; if (r.wall && !see) this.dir *= -1; this.x = Math.max(x0, Math.min(x1, this.x)); this.walk += Math.abs(this.vx) * dt * 6;
        if (!p.dead && this.stag <= 0 && W.touch(this, p)) { W.hurt(15, Math.sign(dx) * 7); this.vx = -Math.sign(dx) * 4; this.stag = 0.35; }
      },
      hit(d, kind, dir) {
        this.flash = 0.12; this.stag = 0.4; this.vx = dir * (kind === 'hammer' ? 7 : 3); this.vy = kind === 'hammer' ? 4 : 1.5;
        if (!this.code) { V.sparks.burst(this.x, this.y + 0.4, 0x9fb6cc, 8, 4); return 'block'; }
        if (this.code !== 'plain') { let die = false; const rt = this.rt; rt.host.Die = () => { die = true; }; rt.set('m_health', this.hp); live(() => rt.call('OnHit', { __c: 'SHit', damage: d, pos: vec(this.x, this.y) })); this.hp = rt.get('m_health'); if (die) this.kill(); } else { this.hp -= d; if (this.hp <= 0) this.kill(); }
      },
      kill() { this.gone = true; V.sparks.burst(this.x, this.y + 0.4, 0xff5a30, 26, 7, { life: 0.7 }); W.say('snd', 'boom'); if (S.onKill) S.onKill(this); },
      draw() { const v = this.view; v.rotation.y = this.dir > 0 ? -0.3 : Math.PI + 0.3; v.b.position.y = Math.abs(Math.sin(this.walk)) * 0.05; v.legs.forEach((l, i) => { l.rotation.z = Math.sin(this.walk + i * 2.1) * 0.5; }); v.b.scale.setScalar(this.flash > 0 ? 1.15 : 1); } }, o), V.model.scuttler());
  }
  ammo(a, y = 0) { return this.ent({ x: a, y, w: 0.9, h: 0.9, wait: 0, update(dt) { this.wait -= dt; this.hide = this.wait > 0; const p = W.p; if (this.wait <= 0 && !p.dead && W.touch(this, p) && p.reserve < 30 && W.ab.gun) { p.reserve = Math.min(30, p.reserve + 18); this.wait = 5; W.say('snd', 'pick'); W.say('note', '+ ammo'); } } }, V.model.ammo()); }
  thing(a, y, view, take) { return this.ent({ x: a, y, w: 1, h: 1.2, t: 0, vdy: 0.55, ready: false, update(dt) { this.t += dt; if (this.ready && !W.p.dead && W.touch(this, W.p)) { this.gone = true; V.sparks.burst(this.x, this.y + 0.6, 0xffc060, 24, 5); W.say('snd', 'pick'); take(); } }, draw() { this.view.rotation.y = this.t * 1.8; this.vdy = 0.55 + Math.sin(this.t * 2.4) * 0.1; } }, view); }
}

const L = [];
// ---------------------------------------------------------------- Boot Bay
L[1] = S => { S.floor(-12, 10); W.solid(S.x - 1, S.x, S.y, S.y + 30); V.block(S.b, S.z, S.x - 12, S.x, S.y, S.y + 14, 0.8); S.terminal(3.6); S.spawn = 2.3; S.exit = 9; S.apply = () => { W.ab.move = true; }; return 10; };
L[2] = S => {
  S.floor(0, 4.4); S.lava(4.4, 20.4); S.floor(20.4, 24.5); S.terminal(2.4);
  for (let i = 0; i < 10; i++) S.ent({ x: 5.2 + i * 1.6, y: -0.35, w: 1.6, h: 0.35, vdy: 0.35, solid: true, t: -1, vy: 0, stood() { if (this.t < 0) { this.t = 0.34; W.say('snd', 'crack'); } }, update(dt) { if (this.t < 0) return; this.t -= dt; if (this.t > 0) { this.sh = 1; return; } this.t = 0; this.sh = 0; this.solid = this.vy > -3; this.vy -= 25 * dt; this.y += this.vy * dt; if (this.y < S.y - 8) this.gone = true; }, draw() { this.view.rotation.z = this.sh ? (Math.random() - 0.5) * 0.06 : 0; } }, V.model.tile(1.6));
  S.exit = 21.6; S.apply = prog => { const r = prog.run(); r.set('m_shiftHeld', true); live(() => r.call('UpdateSpeed')); W.ab.run = r.last('SetSpeed')[0]; }; return 24.5;
};
L[3] = S => { S.floor(0, 4.6); S.lava(4.6, 6.6); S.floor(6.6, 9.8); S.lava(9.8, 12.8); S.floor(12.8, 16.4, 0.4); S.lava(16.4, 19); S.floor(19, 23.5); S.terminal(2.6); S.exit = 20.8; S.apply = prog => { const r = prog.run(); r.host.IsOnGround = true; r.set('m_jumpPressed', true); live(() => r.call('UpdateJump')); W.ab.jump = r.get('velocity').z; }; return 23.5; };
L[4] = S => {
  S.floor(0, 16); S.block(8.6, 9.6, 0, 2.0); V.wires(S.b, S.x + 5.4, S.x + 12.8, S.y + 4.35); S.terminal(2.6); S.exit = 14;
  S.ent({ x: 9.1, y: 4.25, w: 7.4, h: 6, still: true, update() { if (!W.p.dead && W.touch(this, W.p)) { V.sparks.burst(W.p.x, W.p.y + 1.4, 0x7ab8ff, 30, 7); W.say('snd', 'zap'); W.say('note', 'The wires got you: the jump is too high.'); W.die(); } } });
  S.apply = prog => { W.ab.jump = prog.run().get('m_jumpSpeed'); }; S.retune = true;
  S.tip = () => { const h = W.ab.jump ** 2 / 50; return h < 2.05 ? 'Your jump is ' + h.toFixed(1) + ' m, the wall is 2 m. Go back and change the number' : null; }; return 16;
};
L[5] = S => { S.floor(0, 13); const d = S.door(8.6); S.terminal(4); S.focus = [8.6, 1.6]; S.exit = 11; S.apply = prog => { const r = prog.run(); live(() => r.call('OnUse')); d.open = r.count('Open') > 0; }; return 13; };
// ---------------------------------------------------------------- Lift Shaft
L[6] = S => {
  S.floor(0, 26); S.ledge(4.4, 7.4, 1.6); S.ledge(8.2, 12, 3.2); S.ledge(12.8, 16.2, 4.8); S.crusher(10.1, 3.2, 1.9, 4.6, 2.6, 0); const d = S.door(23); S.terminal(20.4); S.spawn = 1.6; S.focus = [23, 1.6];
  const k = S.ent({ x: 14.6, y: 5.0, w: 0.8, h: 1, t: 0, vdy: 0.5, update(dt) { this.t += dt; if (!W.p.dead && W.touch(this, W.p)) { this.gone = true; W.p.key = true; W.say('snd', 'pick'); W.say('note', 'You have the key'); V.sparks.burst(this.x, this.y + 0.5, 0xffc060, 24, 5); } }, draw() { this.view.rotation.y = this.t * 2; } }, V.model.key()); V.lamp(S.x + 14.6, S.y + 6, 0.8, 0xffa040, 14); void k;
  S.uses = [{ x: S.x + 23, text: 'E  open', on: () => W.fixed && !d.open, use() { const r = S.rt; r.clear(); r.host.HasKey = W.p.key; live(() => r.call('OnUse', r.stub('CPlayer'))); if (r.count('Open')) d.open = true; else { W.say('snd', 'fail'); W.say('note', 'Locked. The key is up on the ledge.'); } } }];
  S.exit = 24.6; S.apply = prog => { S.rt = prog.run(); }; S.skip = () => { d.open = true; }; return 26;
};
L[7] = S => {
  S.floor(0, 8.4); S.floor(8.4, 20, 9); S.ent({ x: 7.5, y: 0, w: 0.8, h: 9.25, ladder: true, still: true }, null); const lv = V.model.ladder(9.6); lv.position.set(S.x + 7.5, S.y, -0.75);
  S.jet(8.3, 2.6, 4.2, { side: true, w: 0.7, dmg: 999, clock: [1.1, 1.9, 0] }); S.jet(8.3, 5.6, 4.2, { side: true, w: 0.7, dmg: 999, clock: [1.1, 1.9, 1.4] });
  S.terminal(3); S.focus = [7.5, 4]; S.exit = 11; S.rise = 9; S.end0 = 9; S.apply = prog => { const r = prog.run(); W.ab.climb = i => { const v = vec(0, 0); r.set('m_climbInput', i); live(() => r.call('UpdateClimb', v)); return v.z; }; }; return 20;
};
L[8] = S => {
  S.floor(0, 5); S.lava(5, 19); S.floor(19, 24); S.terminal(2.6); let rt = null;
  const p = S.platform(17.4, 0, 3, { vdy: 0.28, mx: 6, always: true, update(dt) { const was = this.x; if (rt) { rt.set('m_x', this.mx); live(() => rt.call('Update', dt)); this.mx = rt.get('m_x'); } else { this.mx -= 4 * dt; if (this.mx < -22) this.mx = 11; } this.x = S.x + 5.8 + this.mx; this.dx = this.x - was; if (!rt) { this.solid = this.mx > 1; this.hide = this.mx < -1.8; if (Math.abs(this.dx) > 1) this.dx = 0; } } });
  S.focus = [11, 0.6]; S.exit = 20.5; S.apply = prog => { rt = prog.run(); rt.set('m_rightEnd', 12.4); p.mx = 4; p.solid = true; p.hide = false; p.dir = 1; }; return 24;
};
L[9] = S => {
  S.floor(0, 4.5); S.lava(4.5, 16.5); S.floor(16.5, 21); S.terminal(2.4); S.focus = [10, 0.5]; S.exit = 17.8; S.retune = true;
  S.apply = prog => { S.ents.filter(e => e.plank).forEach(e => { e.gone = true; e.solid = false; }); const r = prog.run(); live(() => r.call('Build')); let n = 0; r.log.filter(l => l.f === 'SpawnPlank').slice(0, 40).forEach(l => { const i = l.a[0] - (r.base || 0); if (i < 0 || i > 7) return; n++; S.ent({ x: 5.25 + i * 1.5, y: 8, w: 1.5, h: 0.24, vdy: 0.24, plank: true, solid: false, wait: 0.15 + i * 0.13, always: true, update(dt) { this.wait -= dt; if (this.wait > 0) return; if (this.y > S.y - 0.24) { this.y = Math.max(S.y - 0.24, this.y - 26 * dt); if (this.y <= S.y - 0.24) { this.solid = true; W.say('snd', 'thud'); V.sparks.burst(this.x, this.y + 0.2, 0xffb060, 6, 3, { life: 0.3 }); } } } }, V.model.plank(1.5)); }); S.n0 = n; };
  S.tip = () => S.n0 < 8 ? S.n0 + ' of 8 planks. The rest is a long jump, or go back and change the loop' : null; return 21;
};
L[10] = S => {
  S.floor(0, 21); S.block(4.4, 8.6, 0, 1.4); S.crate(6.6, 1.4, 1.3, 5.1, 13, 10.3); const d = S.door(18), pl = S.x + 13; S.terminal(2.2); S.focus = [18, 1.6]; let rt = null; const cr = S.ents.find(e => e.crate);
  const plate = V.M(V.R(2.2, 0.14, 2.6, 0.04), V.mats.hazard, pl, S.y + 0.03, 0, null); V.add(plate);
  S.ent({ x: 13, y: 0, w: 2, h: 0.3, still: true, update() { let w = 0; if (Math.abs(W.p.x - pl) < 1 && W.p.ground && W.p.y < S.y + 0.2) w += 40; if (Math.abs(cr.x - pl) < 0.9 && cr.y < S.y + 0.3) w += 60; if (w && !this.was) { W.say('snd', 'click'); if (w === 40 && rt) W.say('note', '40 kg. The plate needs 50.'); } this.was = w > 0; plate.position.y = S.y + (w ? -0.02 : 0.03); if (!rt) return; rt.clear(); rt.set('m_weight', w); live(() => rt.call('Update')); d.open = rt.count('Open') > 0; } });
  S.exit = 19.4; S.apply = prog => { rt = prog.run(); }; S.skip = () => { cr.x = pl; cr.y = S.y; }; return 21;
};
L[11] = S => {
  S.floor(0, 6); S.floor(9.4, 19, 8); S.floor(6, 9.4, -1.2, { plain: true }); S.terminal(3); S.focus = [7.7, 1]; let rt = null; V.block(S.b, S.z, S.x + 5.6, S.x + 6, S.y + 5, S.y + 20, 0.7);
  for (const x of [6.2, 9.2]) S.b.box('back', S.x + x - 0.1, S.x + x + 0.1, S.y - 1, S.y + 17, -2.4, -2.1, 0x9fc0bd, 1);
  S.platform(7.7, 0, 3.2, { update(dt) { const p = W.p, on = p.ground && p.ground.e === this; if (on) this.rider = 0.4; else this.rider = (this.rider || 0) - dt; let to = 0; if (rt) { rt.set('m_hasRider', this.rider > 0); const v = live(() => rt.call('GetTarget')); to = Math.max(-1, Math.min(8, v || 0)); } const top = this.y + 0.3 - S.y, st = Math.max(-3 * dt, Math.min(3 * dt, to - top)); this.y += st; this.dy = st; } });
  S.exit = 11; S.rise = 8; S.end0 = 8; S.apply = prog => { rt = prog.run(); }; return 19;
};
// ---------------------------------------------------------------- The Smithy
L[12] = S => { S.floor(0, 24); S.terminal(2.6); for (let i = 0; i < 5; i++) S.jet(6.5 + i * 3, 0, 5.5, { dmg: 15, clock: i % 2 ? [2.2, 0.5, i] : null }); S.over(5, 20, 5.4, 12); S.noHeal = true; S.exit = 21.6; S.apply = prog => { const v = prog.run().get('m_health'); W.ab.health = Math.min(100, v); W.full(); }; return 24; };
L[13] = S => {
  S.floor(0, 16); S.terminal(3); const d = S.door(12.4); S.focus = [9, 1];
  S.ent({ x: 9, y: 0, w: 0.8, h: 1.5, down: false, knock() { if (this.down) return; this.down = true; d.open = true; W.say('snd', 'bash'); V.sparks.burst(this.x, this.y + 1.2, 0xffb050, 20, 6); }, draw(dt) { const a = this.view.arm; a.rotation.z += ((this.down ? -0.8 : 0.7) - a.rotation.z) * Math.min(1, dt * 10); } }, V.model.lever());
  const ham = S.ent({ x: 4.6, y: 0.9, w: 0.5, h: 1, t: 0 }, V.model.hammer()); V.lamp(S.x + 4.6, S.y + 2, 0.8, 0xffa040, 10); S.b.box('wall', S.x + 4.2, S.x + 5, S.y, S.y + 0.8, -0.6, 0.6, 0x75564a, 1);
  S.exit = 14; S.apply = () => { W.ab.hammer = true; ham.gone = true; }; S.skip = () => { d.open = true; }; return 16;
};
const crackWall = (S, a, h) => S.ent({ x: a, y: 0, w: 0.9, h, hp: 75, solid: true, aim: false, shake: 0, hit(d, kind) { if (kind !== 'hammer') return 'block'; this.hp -= d; this.shake = 0.2; V.sparks.burst(this.x, this.y + 1, 0xb8a898, 16, 5, { k: 0.8 }); if (this.hp <= 0) { this.gone = true; W.say('snd', 'boom'); V.cam.shake = 0.7; for (let i = 0; i < 5; i++) V.sparks.burst(this.x, this.y + 0.4 + i * h / 5, 0xb8a898, 12, 7, { k: 0.8, life: 0.8, size: 0.16 }); } }, update(dt) { this.shake -= dt; }, draw() { this.view.position.x = this.x + (this.shake > 0 ? (Math.random() - 0.5) * 0.12 : 0); this.view.parts.forEach((p, i) => { p.position.x = (75 - this.hp) / 75 * 0.16 * (i % 2 ? 1 : -1); p.rotation.x = (75 - this.hp) / 900 * (i % 2 ? 1 : -1); }); } }, V.model.wall(0.9, h));
L[14] = S => { S.floor(0, 18); S.terminal(3); for (const a of [8, 13]) { crackWall(S, a, 3.6); S.over(a - 0.55, a + 0.55, 3.6); } S.focus = [8, 1.6]; S.exit = 15.6; S.apply = prog => { const r = prog.run(); W.ab.hammerCode = (t, hit) => { r.host.FindTarget = () => t ? r.stub('CBreakable') : null; r.host.TakeHit = d => hit(d); live(() => r.call('OnSwing')); }; }; return 18; };
L[15] = S => {
  S.floor(0, 17); S.terminal(3); const d = S.door(13); S.focus = [8.4, 2]; let rt = null;
  S.ent({ x: 8.4, y: 1.7, w: 1.3, h: 1.3, sw: 0, n: 0, hurt() { return { x: this.x, y: this.y - 0.4, w: 1.4, h: 1.7 }; }, hit(dm, kind, dir) { this.sw = 1; this.dir = dir; W.say('snd', 'bell'); V.sparks.burst(this.x, this.y + 0.4, 0xffc060, 14, 5); if (!rt) { W.say('note', 'Ding. Nobody listens.'); return true; } rt.host.OpenShutter = () => { d.open = true; }; rt.set('m_hits', this.n); live(() => rt.call('OnHit', { __c: 'SHit', damage: dm, pos: vec(this.x, this.y) })); this.n = rt.get('m_hits'); return true; }, update(dt) { this.sw *= Math.exp(-dt * 1.6); this.tt = (this.tt || 0) + dt; }, draw() { this.view.rotation.z = Math.sin(this.tt * 11) * this.sw * 0.35 * (this.dir || 1); this.view.dots.forEach((q, i) => { q.material = i < this.n ? V.mats.green : V.mats.off; }); } }, V.model.bell());
  S.exit = 14.8; S.apply = prog => { rt = prog.run(); live(() => rt.call('Initialize')); }; S.skip = () => { d.open = true; }; return 17;
};
L[16] = S => { S.floor(0, 23); S.terminal(2.4); S.ledge(9, 12.4, 1.7); const d = S.door(20); const l = [10.5, 13.5, 16.5].map(a => S.scuttler(a, 5.6, 19)); S.onKill = () => { if (l.every(e => e.gone)) d.open = true; }; S.focus = [12, 1]; S.exit = 21.4; S.apply = prog => { l.forEach(e => { e.code = 'rt'; e.rt = prog.run(); }); }; S.skip = () => { l.forEach(e => { e.gone = true; }); d.open = true; }; return 23; };
L[17] = S => { S.floor(0, 21); S.terminal(2.6); S.over(5, 18.5, 5.2, 12); const l = [7, 11.5, 16].map(a => S.jet(a, 0, 5.2, { dmg: 60, color: 0xff7a22, w: 1.1 })); S.focus = [10, 1.6]; S.exit = 18.8; S.apply = prog => { l.forEach((e, i) => { const r = prog.run(); r.host.Toggle = () => { e.on = e.on ? 0 : 1; if (Math.abs(e.x - W.p.x) < 9) W.say('snd', 'fire'); }; r.set('m_timer', i * 0.5); e.on = i % 2; const u = e.update; e.update = dt => { live(() => r.call('Update', dt)); u.call(e, dt); }; }); }; return 21; };
// ---------------------------------------------------------------- Firing Range
L[18] = S => { S.floor(0, 4.6); S.lava(4.6, 7.4); S.floor(7.4, 12.2); S.lava(12.2, 15.2); S.floor(15.2, 20, 0.8); S.lava(20, 23.2); S.floor(23.2, 30); S.crusher(9.8, 0, 1.7, 4.8, 2.6, 0); S.crusher(17.6, 0.8, 1.7, 4.8, 2.6, 1.3); S.terminal(2.4); const d = S.door(28); const g = S.thing(25.6, 0.5, V.model.pistol(), () => { W.ab.gun = true; W.p.ammo = S.ammo0; W.p.reserve = 0; d.open = true; W.say('note', 'Pistol: 6 rounds'); }); V.lamp(S.x + 25.6, S.y + 2, 1, 0xffc040, 16); S.focus = [25.6, 1]; S.exit = 28.8; S.apply = prog => { g.ready = true; S.ammo0 = prog.run().get('m_ammo'); }; S.skip = () => { W.ab.gun = true; g.gone = true; d.open = true; }; return 30; };
const target = (S, a, y, o) => S.ent(Object.assign({ x: a, y, w: 1, h: 1, vdy: 0.5, aim: true, hit(d, kind) { if (kind !== 'shot') return true; this.gone = true; W.say('snd', 'ping'); V.sparks.burst(this.x, this.y + 0.5, 0xff6a50, 22, 7, { life: 0.5 }); this.done(); return true; } }, o), V.model.target());
L[19] = S => { S.floor(0, 6); S.lava(6, 18); S.floor(18, 22); S.terminal(2.6); S.ammo(4.6); const seg = [0, 1, 2].map(i => S.ent({ x: 8 + i * 4, y: 7 + i, w: 4, h: 0.24, vdy: 0.24, solid: true, fall: false, update(dt) { if (this.fall && this.y > S.y - 0.24) { this.y = Math.max(S.y - 0.24, this.y - 22 * dt); if (this.y <= S.y - 0.24) { W.say('snd', 'thud'); V.cam.shake = 0.35; } } } }, V.model.plank(4))); [[9, 3.4], [12.5, 4.6], [16, 3.4]].forEach(([a, y], i) => target(S, a, y, { done() { seg[i].fall = true; } })); S.focus = [12, 3]; S.exit = 19.2; S.apply = () => { W.ab.fire = true; W.full(); }; S.skip = () => seg.forEach(e => { e.fall = true; e.y = S.y - 0.24; }); return 22; };
L[20] = S => { S.floor(0, 25); S.terminal(2.4); S.ammo(5); const d = S.door(22), l = []; for (let i = 0; i < 8; i++) { const row = i % 3, y = 2.7 + row * 1.35, c = 12.5, a = 4.6; const t = target(S, c, y, { t: i * 1.9, update(dt) { this.t += dt * (0.55 + row * 0.12); this.x = S.x + c + Math.sin(this.t) * a; }, done() { if (l.every(e => e.gone)) d.open = true; } }); l.push(t); } for (let r = 0; r < 3; r++) S.b.cyl('back', 0.05, 11, S.x + 12.5, S.y + 3.2 + r * 1.35, -0.35, 0xb0ac90, 1.2, [0, 0, Math.PI / 2], 6); S.focus = [12.5, 3]; S.exit = 23.2; S.apply = () => { W.ab.reload = true; W.full(); }; S.skip = () => { l.forEach(e => { e.gone = true; }); d.open = true; }; return 25; };
L[21] = S => {
  S.floor(0, 21); S.terminal(2.6); S.ammo(5.2); const d = S.door(18); S.focus = [13, 1.8];
  const c = S.ent({ x: 13, y: 1.0, w: 1.4, h: 2.2, vdy: 1.0, q: 0, full: false, aim: true, hit(dm, kind) { if (kind !== 'shot') return true; if (!this.full) { this.q = Math.min(100, this.q + 25); W.say('snd', 'charge', this.q / 100); if (this.q >= 100) { this.full = true; d.open = true; W.say('snd', 'ok'); V.sparks.burst(this.x, this.y + 1, 0x59b7ff, 40, 8, { life: 0.8 }); } } return true; }, update(dt) { if (!this.full) this.q = Math.max(0, this.q - 30 * dt); }, draw() { const k = this.q / 100; this.view.core.material.color.setRGB(0.05 + k * 0.5, 0.1 + k * 1.6, 0.2 + k * 3.4); this.view.core.scale.y = 0.12 + 0.88 * k; this.view.core.position.y = -0.8 + 0.8 * k; } }, V.model.cell()); const lm = V.lamp(S.x + 13, S.y + 2, 1.2, 0x59b7ff, 30); V.updaters.push({ x: S.x + 13, f: () => { lm.on = c.q / 100; } });
  S.exit = 19.4; S.retune = true; S.apply = prog => { const r = prog.run(); live(() => r.call('Initialize')); W.ab.delay = Math.max(0.05, r.last('SetFireDelay')[0]); W.full(); }; S.skip = () => { c.q = 100; c.full = true; d.open = true; };
  S.tip = () => W.ab.delay > 0.27 ? (1 / W.ab.delay).toFixed(1) + ' shots a second. The cell leaks faster. Go back and change the delay' : null; return 21;
};
L[22] = S => {
  S.floor(0, 27); S.terminal(2.4); const cr = S.crate(5.6, 0, 1.35, 4.9, 21.4), d = S.door(23.4); let rt = null; const pl = S.x + 21.4; const plate = V.add(V.M(V.R(2, 0.14, 2.6, 0.04), V.mats.hazard, pl, S.y + 0.03, 0, null)); void plate;
  S.ent({ x: 22.9, y: 0.95, w: 0.5, h: 0.7, see: 0, off: false, still: true, update(dt) {
    const p = W.p, ex = this.x - 0.3, ey = this.y; if (Math.abs(cr.x - pl) < 0.35 && !this.off && rt) { this.off = true; cr.locked = true; d.open = true; W.say('snd', 'ok'); } this.view.position.set(this.x, this.y, 0); const b = this.view.beam; b.visible = false; this.view.eye.material = this.off ? V.mats.off : V.mats.red; if (this.off || p.dead || p.x < S.x + 3.9 || p.x > this.x) { this.see = 0; return; }
    const tx = p.x - ex, ty = p.y + 0.75 - ey; let blocked = false, end = 1; const w = W.ray(ex, ey, tx, ty, d);
    if (rt) { rt.host.RayWorldIntersection = () => w ? 1 : 0; rt.host.Raycast = () => !!w; blocked = !!live(() => rt.call('IsBlocked', vec(ex, ey), vec(tx, ty))); if (blocked && w) end = w.d / Math.hypot(tx, ty); }
    b.visible = true; const l = Math.hypot(tx, ty) * end; b.scale.set(l, blocked ? 0.7 : 1.6, blocked ? 0.7 : 1.6); b.position.set(ex + tx * end / 2, ey + ty * end / 2, 0); b.rotation.z = Math.atan2(ty, tx);
    if (blocked) this.see = 0; else { this.see += dt; if (this.see > 0.35) { this.see = 0.02; W.say('snd', 'zap'); W.hurt(38); } } } }, V.model.scanner());
  S.focus = [22.6, 1.2]; S.noHeal = true; S.exit = 24.8; S.apply = prog => { rt = prog.run(); }; S.skip = () => { cr.x = pl; }; return 27;
};
L[23] = S => { S.floor(0, 15); S.floor(15, 23, 6); S.terminal(3); S.focus = [10, 2]; S.exit = 16.4; S.rise = 6; S.end0 = 6; S.apply = prog => { const r = prog.run(); live(() => r.call('Build')); r.log.filter(l => l.f === 'SpawnStep').slice(0, 5).forEach(l => { const i = l.a[0] - (r.base || 0), h = (i + 1) * 1.15; S.ent({ x: 6.6 + i * 1.7, y: -h, w: 1.7, h, solid: true, wait: 0.2 + i * 0.22, always: true, dy: 0, update(dt) { this.wait -= dt; const was = this.y; if (this.wait < 0 && this.y < S.y) { this.y = Math.min(S.y, this.y + 7 * dt); if (this.y === S.y) { W.say('snd', 'thud'); V.sparks.burst(this.x, S.y + 0.1, 0xffcf60, 8, 4); } } this.dy = this.y - was; } }, (() => { const g = V.add(new THREE.Group()); V.M(V.R(1.68, h, 3.4, 0.05), V.mats.steel, 0, h / 2, 0, g); V.M(V.box(1.5, 0.1, 3.44), V.mats.ember, 0, h - 0.15, 0, g); return g; })()); }); }; S.skip = () => S.ents.forEach(e => { if (e.wait !== undefined) { e.wait = -1; e.y = S.y; } }); return 23; };
// ---------------------------------------------------------------- Night Yard
L[24] = S => {
  S.floor(0, 25); S.terminal(2.2); S.ammo(3.8); S.over(4.9, 6.5, 2.5, 7); S.ledge(8, 10.4, 1.7); S.ledge(11.4, 17, 3.1); const d = S.door(21.6);
  const g = S.ent({ x: 5.7, y: 0, w: 0.95, h: 2.2, hp: 100, dir: -1, st: 'idle', t: 0, solid: true, aim: true, walk: 0, bash: 0, flash: 0, on: false,
    update(dt) { const p = W.p; this.t -= dt; this.bash -= dt; this.flash -= dt; if (!this.on) { return; } this.solid = false; let v = 0; const a = S.x + 8.5, z = S.x + 19;
      if (this.t <= 0) { v = 2.1 * this.dir; if ((this.dir > 0 && this.x > z) || (this.dir < 0 && this.x < a)) { this.dir *= -1; this.t = 1.1; v = 0; } } this.x += v * dt; this.walk += Math.abs(v) * dt * 3.2;
      const dx = p.x - this.x; if (!p.dead && this.bash <= 0 && Math.abs(p.y - this.y) < 2 && ((dx * this.dir > 0 && Math.abs(dx) < 1.5) || W.touch(this, p))) { this.bash = 1; W.hurt(25, Math.sign(dx || 1) * 9); W.say('snd', 'bash'); } },
    hit(dm, kind, dir) { if (dir !== this.dir) { V.sparks.burst(this.x + this.dir * 0.6, W.p.y + 1, 0x9fd0ff, 10, 5); return 'block'; } this.hp -= dm; this.flash = 0.12; V.sparks.burst(this.x - this.dir * 0.4, this.y + 1.3, 0xff7a30, 12, 5); if (this.hp <= 0) { this.gone = true; d.open = true; W.say('snd', 'boom'); V.cam.shake = 0.6; V.sparks.burst(this.x, this.y + 1.1, 0xff6a30, 46, 8, { life: 0.9 }); } },
    draw(dt) { const v = this.view; v.ry = v.ry === undefined ? Math.PI : v.ry; v.ry += ((this.dir > 0 ? -0.3 : Math.PI + 0.3) - v.ry) * Math.min(1, dt * 7); v.rotation.y = v.ry; v.legs[0].rotation.z = Math.sin(this.walk) * 0.5; v.legs[1].rotation.z = -Math.sin(this.walk) * 0.5; v.shield.position.x = 0.55 + (this.bash > 0.75 ? 0.5 : 0); v.b.scale.setScalar(this.flash > 0 ? 1.06 : 1); } }, V.model.guard());
  S.focus = [8, 1.4]; S.exit = 23; S.apply = () => { g.on = true; g.dir = 1; g.t = 0; g.solid = false; }; S.skip = () => { g.gone = true; d.open = true; }; return 25;
};
L[25] = S => {
  S.floor(0, 25); S.block(0, 4.8, 0, 1.9); S.spawnY = 1.9; S.terminal(2.6, 1.9); S.ledge(14, 17.4, 1.9); S.over(18.5, 20, 5, 9); let rt = null;
  const bar = S.ent({ x: 19.2, y: 0, w: 1.1, h: 5, solid: true, hp: 1, hit() { W.say('note', 'Too thick for you. Not for him.'); return 'block'; } }, (() => { const g = V.add(new THREE.Group()); for (let i = 0; i < 5; i++) V.M(V.R(1.1, 0.92, 4.2, 0.06), i % 2 ? V.mats.hazard : V.mats.bad2, 0, i + 0.5, -0.4, g); return g; })());
  S.ent({ x: 11, y: 0, w: 1.7, h: 1.7, dir: -1, st: 'EState::Idle', t: 0, v: 0, walk: 0, aim: true, dead: false,
    hit() { V.sparks.burst(this.x, this.y + 1, 0x9fb6cc, 8, 5); return 'block'; },
    update(dt) { const p = W.p; this.t -= dt; if (this.dead) return; const dx = p.x - this.x;
      if (this.st === 'EState::Idle') { this.v = 0; if (rt && this.t <= 0 && !p.dead) { rt.set('m_state', 'EState::Idle'); live(() => rt.call('Think', vec(this.x, this.y), vec(p.x, p.y))); if (rt.get('m_state') === 'EState::Charge') { this.st = 'wind'; this.t = 0.55; this.dir = Math.sign(dx) || 1; W.say('snd', 'growl'); } } }
      else if (this.st === 'wind') { this.v = 0; if (this.t <= 0) { this.st = 'run'; this.t = 1.6; } }
      else if (this.st === 'run') { this.v = Math.min(10.5, this.v + 26 * dt); const r = W.move(this, this.dir * this.v * dt, 0); this.walk += this.v * dt * 2.4; if (Math.random() < 0.4) V.sparks.burst(this.x - this.dir * 0.8, this.y + 0.1, 0xcfe0ff, 2, 3, { life: 0.4, k: 0.8 });
        if (r.wall || this.t <= 0) { this.st = 'stun'; this.t = r.wall ? 1.7 : 0.5; if (r.wall) { W.say('snd', 'boom'); V.cam.shake = 0.9; V.sparks.burst(this.x + this.dir, this.y + 0.9, 0xffb060, 30, 8); if (r.wall.e === bar) { bar.gone = true; bar.solid = false; this.dead = true; for (let i = 0; i < 6; i++) V.sparks.burst(bar.x, bar.y + i * 0.8, 0xffa040, 16, 9, { life: 0.9, size: 0.15 }); W.say('note', 'He is through. And out of power.'); } } } }
      else if (this.t <= 0) this.st = 'EState::Idle';
      if (!p.dead && this.st === 'run' && W.touch(this, p)) W.hurt(35, this.dir * 9); },
    draw(dt) { const v = this.view; v.ry = v.ry === undefined ? Math.PI : v.ry; v.ry += ((this.dir > 0 ? -0.25 : Math.PI + 0.25) - v.ry) * Math.min(1, dt * 9); v.rotation.y = v.ry; v.legs.forEach((l, i) => { l.rotation.z = Math.sin(this.walk + (i % 2) * 3.1) * 0.6; }); v.b.rotation.z = this.st === 'wind' ? 0.16 + Math.random() * 0.03 : this.dead ? -0.16 : this.st === 'stun' ? Math.sin(this.t * 14) * 0.05 : 0; v.b.position.y = this.dead ? -0.2 : 0; } }, V.model.brute());
  S.focus = [11, 1.2]; S.exit = 22; S.apply = prog => { rt = prog.run(); }; S.skip = () => { S.ents.forEach(e => { if (e === bar) { e.gone = true; e.solid = false; } else if (e.st) { e.dead = true; e.x = S.x + 18; } }); }; return 25;
};
L[26] = S => {
  S.floor(0, 26); S.terminal(2.2); S.ammo(3.8); S.block(4.8, 5.5, 0, 1.5); S.ledge(10.5, 14, 1.8); const d = S.door(23); let rt = null, wave = [];
  S.b.box('wall', S.x + 11.9, S.x + 12.5, S.y + 5.1, S.y + 14, -0.8, 0.8, 0x5d6b94, 0.9);
  const tur = S.ent({ x: 12.2, y: 4.6, w: 1, h: 0.8, vdy: 0.4, cd: 0, a: Math.PI, update(dt) {
    this.cd -= dt; let best = null, bd = 13; const cands = wave.filter(e => !e.gone && e.on).concat(W.p.dead ? [] : [W.p]);
    for (const c of cands) { const dx = c.x - this.x, dy = c.y + c.h / 2 - this.y, D = Math.hypot(dx, dy); if (D > bd || W.ray(this.x, this.y, dx, dy, c)) continue; let fire; if (rt) { rt.clear(); rt.host.GetTeam = c === W.p ? 'ETeam::Player' : 'ETeam::Enemy'; live(() => rt.call('OnTargetSeen', rt.stub('CActor'))); fire = rt.count('Fire') > 0; } else fire = c === W.p; if (fire) { best = c; bd = D; } }
    if (best) { const a = Math.atan2(best.y + best.h / 2 - this.y, best.x - this.x); let q = a - this.a; q = Math.atan2(Math.sin(q), Math.cos(q)); this.a += Math.max(-dt * 5, Math.min(dt * 5, q)); if (this.cd <= 0 && Math.abs(q) < 0.15) { this.cd = rt ? 0.5 : 0.42; W.shoot(this.x + Math.cos(this.a) * 1.1, this.y + Math.sin(this.a) * 1.1, this.a, rt ? 'ally' : 'enemy', rt ? 14 : 18, rt ? 26 : 16); W.say('snd', 'shot2'); } } },
    draw() { this.view.head.rotation.z = this.a; this.view.eye.material = rt ? V.mats.green : V.mats.red; } }, V.model.turret()); void tur;
  for (let i = 0; i < 7; i++) wave.push(S.scuttler(21.6, 5.8, 22, { code: 'plain', on: false, sight: 20, hide: true, delay: 0.8 + i * 1.5, i }));
  wave.forEach(e => { const u = e.update, h = e.hit; e.aim = false; e.update = function (dt) { if (!this.on) { if (!rt) return; this.delay -= dt; if (this.delay > 0) return; this.on = true; this.hide = false; this.aim = true; V.sparks.burst(this.x, this.y + 0.5, 0x8fb4ff, 20, 6); } u.call(this, dt); }; e.hit = function (...a) { return this.on ? h.apply(this, a) : false; }; });
  S.onKill = () => { if (wave.every(e => e.gone)) d.open = true; }; S.focus = [12, 3.4]; S.exit = 24.2; S.apply = prog => { rt = prog.run(); }; S.skip = () => { wave.forEach(e => { e.gone = true; }); d.open = true; }; return 26;
};
L[27] = S => {
  S.floor(0, 4.6); S.lava(4.6, 20.4, -4.6); S.floor(20.4, 25); S.terminal(2.4); S.focus = [10, 0]; let rts = null;
  for (let i = 0; i < 4; i++) S.ent({ x: 6.6 + i * 3.9, y: -3.9, w: 2.3, h: 0.28, vdy: 0.28, solid: true, one: true, ph: i * 1.5, up: 0, dy: 0, always: true, update(dt) { const was = this.y; if (rts) { this.up = Math.min(1, this.up + dt * 0.9); let go = false; const r = rts[i]; r.host.MoveUpAndDown = () => { go = true; }; live(() => r.call('Update', dt)); if (go) this.ph += dt * 1.15; this.y = S.y - 3.9 + this.up * (3.75 + Math.sin(this.ph) * 0.75); } this.dy = this.y - was; }, draw(dt) { this.view.rot.forEach(q => { q.rotation.y += dt * (rts ? 30 : 0); }); this.view.b.rotation.z = rts ? Math.sin(this.ph * 1.7) * 0.03 : 0.12 * (i % 2 ? 1 : -1); } }, V.model.drone(2.3, true));
  S.exit = 21.6; S.apply = prog => { rts = [0, 1, 2, 3].map(() => prog.run()); }; return 25;
};
L[28] = S => {
  S.floor(0, 5); S.lava(5, 20.4, -4); S.floor(20.4, 26, 3); S.terminal(2.6); S.focus = [12, 2]; let off = false; const spots = [[6.7, 0.5], [9.5, 1.4], [12.3, 2.3], [15.1, 3.0], [17.9, 3.0], [12, 7.5], [16, 7.8]];
  spots.forEach(([a, y], i) => S.ent({ x: a, y: y + 1, w: 1.9, h: 0.28, vdy: 0.28, solid: false, one: true, ph: i * 0.9, always: true, dead: false, wait: i * 0.12, dx: 0, dy: 0, update(dt) { const ox = this.x, oy = this.y; if (!this.dead) { this.ph += dt * 1.7; this.x = S.x + a + Math.cos(this.ph) * 1.5; this.y = S.y + y + 1 + Math.sin(this.ph * 1.3) * 1.6; if (!W.p.dead && W.touch({ x: this.x, y: this.y - 0.5, w: 2.2, h: 1.1 }, W.p)) { W.say('snd', 'zap'); V.sparks.burst(W.p.x, W.p.y + 1, 0x7ab8ff, 16, 6); W.hurt(45, Math.sign(W.p.x - this.x) * 8); } } else { this.wait -= dt; if (this.wait < 0) { this.solid = true; this.x += (S.x + a - this.x) * Math.min(1, dt * 5); this.y += (S.y + y - 0.28 - this.y) * Math.min(1, dt * 5); } } this.dx = this.x - ox; this.dy = this.y - oy; }, draw(dt) { this.view.eye.material = this.dead ? V.mats.off : V.mats.red; this.view.rot.forEach(q => { q.rotation.y += dt * (this.dead ? 1 : 34); }); this.view.b.rotation.z = this.dead ? 0 : Math.sin(this.ph * 3) * 0.12; if (!this.dead && Math.random() < 0.2) V.sparks.burst(this.x + (Math.random() - 0.5) * 2, this.y, 0x7ab8ff, 1, 3, { life: 0.2, g: 0 }); } }, V.model.drone(1.9, false)));
  const dr = S.ents.filter(e => e.wait !== undefined && e.ph !== undefined); S.exit = 21.8; S.rise = 3; S.end0 = 3; S.apply = prog => { const r = prog.run(), l = dr.map(() => r.stub('CDrone')); r.set('m_drones', l); live(() => r.call('PowerOff')); r.log.filter(q => q.f === 'PowerOff').forEach(q => { const e = dr[l.indexOf(q.o)]; if (e) e.dead = true; }); off = true; W.say('snd', 'down'); }; void off; return 26;
};
L[29] = S => {
  S.floor(0, 29); S.terminal(2.4); S.block(10, 11, 0, 1.4); S.block(16, 17, 0, 1.6); S.block(21, 22, 0, 1.4); S.noHeal = true; let rt = null, acc = 0, dmg = 0; const x0 = S.x + 5, x1 = S.x + 25; V.rain(x0, x1, S.y, 8.2, 0xa8ff4a); const rs = V.model.repair(); rs.position.set(S.x + 4.3, S.y, -1.4); S.b.box('wall', x0 - 0.3, x1 + 0.3, S.y + 8.2, S.y + 8.6, -1.6, 1.6, 0x5d6b94, 0.8); V.lamp(S.x + 15, S.y + 5, 0, 0x9cff5a, 26); V.lamp(S.x + 8, S.y + 5, 0, 0x9cff5a, 20); V.lamp(S.x + 22, S.y + 5, 0, 0x9cff5a, 20);
  S.ent({ x: 15, y: 0, w: 20, h: 8, still: true, update(dt) { const p = W.p; if (p.dead || p.x < x0 || p.x > x1) return; dmg += dt; if (dmg > 0.1) { dmg = 0; p.hp -= 5.5; p.calm = 0; if (Math.random() < 0.4) V.sparks.burst(p.x, p.y + 1.4, 0xa8ff4a, 3, 3, { life: 0.3 }); if (p.hp <= 0) return W.die(); } if (rt) { acc += dt; if (acc > 0.2) { acc = 0; rt.host.Heal = n => { p.hp = Math.min(p.max, p.hp + n); V.sparks.burst(p.x, p.y + 0.5, 0x43f08a, 3, 2, { life: 0.5, g: 3 }); }; live(() => rt.call('OnPlayerNear', rt.stub('IEntity'))); } } } });
  S.focus = [5, 1.6]; S.exit = 26.6; S.apply = prog => { rt = prog.run(); }; return 29;
};
// ---------------------------------------------------------------- The Core
L[30] = S => {
  S.floor(0, 38); S.terminal(3); S.ammo(12); const d = S.door(32, 4); S.block(31.5, 32.5, 14, 15); let shield = null, attack = null; S.ledge(6.4, 9, 1.8); S.ledge(14.5, 17, 1.8);
  const waves = [0, 1, 2, 3].map(() => S.ent({ x: 0, y: 0, w: 1.0, h: 0.85, v: 0, on: false, hide: true, update(dt) { if (!this.on) return; this.x += this.v * dt; this.hide = false; if (this.x < S.x + 0.6 || this.x > S.x + 31.6) { this.on = false; this.hide = true; } if (!W.p.dead && W.touch(this, W.p)) W.hurt(25, Math.sign(this.v) * 6); } }, V.wave()));
  const wave = v => { const w = waves.find(q => !q.on); if (w) { w.on = true; w.x = boss.x + Math.sign(v) * 1.2; w.v = v; } };
  const boss = W.boss = S.ent({ x: 23.5, y: 2.2, w: 3, h: 3, vdy: 1.5, hp: 400, max: 400, st: 'sleep', t: 0, atk: 0, charging: false, shield: true, tt: 0, flash: 0, aim: true, phase: 1, heal: 0, dead: false,
    hit(dm) { if (this.dead) return false; if (this.shield) { this.sf = 0.3; return 'block'; } this.hp = Math.max(this.phase === 1 ? 200 : 0, this.hp - dm); this.flash = 0.1; W.say('snd', 'bossHit'); V.sparks.burst(this.x - 1, this.y + 1.5, 0xff8a50, 12, 6); if (this.phase === 1 && this.hp <= 200) { this.phase = 1.5; this.st = 'mend'; this.shield = true; this.charging = false; W.say('note', 'It repairs itself. There is a second terminal.'); } else if (this.hp <= 0) { this.dead = true; this.st = 'dying'; this.t = 2.4; W.say('snd', 'down'); } },
    fire() { const p = W.p, n = this.phase > 1.6 ? 4 : 3; this.st = 'orbs'; this.t = 0.45 * n + 0.8; this.n = n; }, slam() { this.st = 'charge'; this.t = 2.5; this.charging = true; W.say('snd', 'chargeUp'); }, mend() { this.heal = 70; this.healT = 1; W.say('snd', 'heal'); },
    update(dt) {
      this.tt += dt; this.t -= dt; this.flash -= dt; this.sf = (this.sf || 0) - dt; let hy = 2.6 + Math.sin(this.tt * 1.4) * 0.35;
      if (this.dead) { if (this.st === 'dying') { this.y -= dt * 0.7; if (Math.random() < 0.3) { V.sparks.burst(this.x + (Math.random() - 0.5) * 3, this.y + Math.random() * 3, 0xff7a30, 16, 7, { life: 0.6 }); V.cam.shake = 0.5; W.say('snd', 'bash'); } if (this.t <= 0) { this.gone = true; for (let i = 0; i < 6; i++) V.sparks.burst(this.x, this.y + 1.5, i % 2 ? 0xffd080 : 0xff5030, 50, 6 + i * 2, { life: 1.2, size: 0.14 }); V.cam.shake = 1.2; W.say('snd', 'boom'); d.open = true; } } return; }
      if (this.st === 'sleep') { if (shield && !W.p.dead && W.p.x > S.x + 5) { this.st = 'rest'; this.t = 1; } }
      else if (this.st === 'mend') { this.hp = Math.min(300, this.hp + 30 * dt); hy = 4.6; if (Math.random() < 0.3) V.sparks.burst(this.x, this.y + 1.5, 0x43f08a, 2, 3, { g: 2 }); }
      else if (this.st === 'rest') { if (this.t <= 0) { if (attack && this.phase === 2) { attack.host.FireOrbs = () => this.fire(); attack.host.Slam = () => this.slam(); attack.host.Repair = () => this.mend(); attack.set('m_attack', this.atk); live(() => attack.call('NextAttack')); } else if (this.atk) this.slam(); else this.fire(); this.atk = 1 - this.atk; } }
      else if (this.st === 'orbs') { const k = Math.floor((this.t - 0.8) / 0.45); if (this.t > 0.8 && k < this.n - 1 + 0 && k !== this.lastK) { this.lastK = k; const p = W.p, a = Math.atan2(p.y + 0.7 - (this.y + 1.5), p.x - this.x + 1.6); for (const s of this.phase > 1.6 ? [-0.22, 0.22] : [0]) W.shoot(this.x - 1.6, this.y + 1.5, a + s, 'enemy', 15, 7.5, true); W.say('snd', 'orb'); } if (this.t <= 0) { this.st = 'rest'; this.t = 0.6; this.lastK = -1; } }
      else if (this.st === 'charge') { hy = 0.8; if (Math.random() < 0.6) { const a = Math.random() * 6.3; V.sparks.one(this.x + Math.cos(a) * 3, this.y + 1.5 + Math.sin(a) * 3, 0.5, -Math.cos(a) * 6, -Math.sin(a) * 6, 0, 0xffffff, 0.45, 0.1); } if (this.t <= 0) { this.st = 'drop'; this.t = 0.18; } }
      else if (this.st === 'drop') { hy = 0.05; this.y = Math.max(S.y + 0.05, this.y - 14 * dt); if (this.t <= 0) { this.charging = false; wave(-9); wave(9); if (this.phase === 2) this.w2 = 0.75; W.say('snd', 'boom'); V.cam.shake = 0.9; V.sparks.burst(this.x, S.y + 0.2, 0xffa050, 40, 9, { life: 0.5 }); this.st = 'rest'; this.t = 1.5; } }
      if (this.w2 > 0) { this.w2 -= dt; if (this.w2 <= 0) wave(-9); }
      if (this.st !== 'drop') this.y += (S.y + hy - this.y) * Math.min(1, dt * 2.4);
      if (shield && this.st !== 'mend') { shield.set('m_isCharging', this.charging); shield.set('m_shieldOn', this.shield); live(() => shield.call('UpdateShield')); this.shield = !!shield.get('m_shieldOn'); }
      if (!W.p.dead && W.touch({ x: this.x, y: this.y + 0.3, w: 2.4, h: 2.4 }, W.p)) W.hurt(20, -9);
    },
    draw(dt) { const v = this.view, c = this.charging; v.rings[0].rotation.z += dt * (c ? 5 : 0.8); v.rings[1].rotation.z -= dt * (c ? 3.5 : 0.5); v.coreMat.color.setRGB(...(this.flash > 0 ? [5, 4, 3] : c ? [3.2 + Math.sin(this.tt * 30), 3, 2.6] : this.st === 'mend' || this.healT > 0 ? [0.3, 2.4, 0.9] : [2.2, 0.35, 0.5])); this.healT = (this.healT || 0) - dt; if (this.heal > 0) { const q = Math.min(this.heal, 80 * dt); this.heal -= q; this.hp = Math.min(300, this.hp + q); } v.shield.material.uniforms.a.value += ((this.shield ? 1 + (this.sf > 0 ? 2 : 0) : 0) - v.shield.material.uniforms.a.value) * Math.min(1, dt * 12); v.b.rotation.z = Math.sin(this.tt * 0.9) * 0.08; } }, V.model.boss());
  const lm = V.lamp(S.x + 22.5, S.y + 4, 2, 0xff4050, 60); V.updaters.push({ x: S.x + 22, f: () => { lm.on = boss.gone ? 0 : boss.charging ? 2 : 0.8; lm.color.set(boss.charging ? 0xffffff : 0xff4050); } });
  S.arena = true; S.focus = [23, 3]; S.goal = () => boss.phase >= 1.5; S.apply = prog => { shield = prog.run(); }; S.boss2 = prog => { attack = prog.run(); boss.phase = 2; boss.st = 'rest'; boss.t = 1.2; boss.atk = 1; }; S.skip = () => { boss.phase = 1.5; boss.st = 'mend'; boss.hp = 220; boss.shield = true; S.passed = true; }; S.kill = () => { boss.gone = true; boss.dead = true; d.open = true; }; return 0;
};
L[31] = S => { const A = W.sections[29]; S.terminal(5.4); S.spawn = 1.6; S.arena = true; S.ents = A.ents; S.focus = [23, 3]; S.exit = 33.4; S.goal = p => W.boss.gone && p.x > S.x + 33.2; S.apply = prog => A.boss2(prog); S.skip = () => A.kill(); return 34; };
L[32] = S => { S.floor(4, 26); S.terminal(9.5); S.spawn = 5.4; const h = V.model.heart(); h.position.x = S.x + 16; h.position.y = S.y; W.solid(S.x + 24, S.x + 25, S.y, S.y + 30); V.block(S.b, S.z, S.x + 24, S.x + 34, S.y, S.y + 14, 0.8); const lm = V.lamp(S.x + 16, S.y + 4, -1, 0xff9a40, 90); lm.on = 0; let on = false, t = 0;
  S.ent({ x: 16, y: 0, w: 1, h: 1, always: true, update(dt) { if (!on) return; t += dt; const k = Math.min(1, t / 2.5); lm.on = k * (1 + Math.sin(t * 5) * 0.08); h.mat.color.setRGB(0.1 + 3.0 * k, 0.07 + 1.1 * k, 0.05 + 0.25 * k); h.rings.forEach((r, i) => { r.position.y = 4 + (i - 1) * 1.9 + Math.sin(t * 1.4 + i) * 0.4; }); if (Math.random() < k) V.sparks.burst(this.x + (Math.random() - 0.5) * 3, S.y + 8, 0xffa040, 4, 9, { dir: 1.57, spread: 1.6, life: 1.6, z: -3 }); if (t > 3.2 && !W.over) { W.over = true; W.say('finished'); } } });
  S.focus = [16, 3.6]; S.goal = () => false; S.exit = 23; S.apply = () => { on = true; W.say('snd', 'heart'); }; return 26; };

/** Builds the whole level. */
function buildLevel() {
  let x = 0, y = 0;
  for (let n = 1; n <= L.length - 1; n++) {
    const S = new Section(n, x, y); W.sections.push(S); const len = L[n](S); S.len = len; S.end = { x: x + len, y: y + S.rise };
    if (n === 30) V.backdrop(S.b, S.z, x - 0, x + 34, y); else if (n !== 31) V.backdrop(S.b, S.z, n === 1 ? x - 14 : x, n === 32 ? x + 40 : x + len, y);
    if (S.rise > 6 && n < 32) V.backdrop(S.b, S.z, x + len - 12, x + len, y + S.rise);
    S.b.done(); x += len; y += S.rise;
  }
  // The world is behind the player: nothing to fall into on the far right
  for (const S of W.sections) if (S.n !== 31) W.snap(S);
}
root.Level = { build: buildLevel };
})(window);
