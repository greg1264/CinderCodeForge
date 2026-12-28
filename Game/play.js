// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// The rules of "Broken Build": movement, collisions, fighting. Units are metres and seconds, y is up on the screen
// (the code the player types uses z for up, like CRYENGINE).
(function (root) {
'use strict';
const V = View, G = 25;
const W = { ents: [], sections: [], shots: [], buckets: new Map(), cur: 1, fixed: false, t: 0, cine: null, over: false,
  in: { l: 0, r: 0, u: 0, d: 0, run: 0, jump: 0, fire: 0, melee: 0, use: 0, reload: 0, aim: null }, on: {} };
const say = (name, ...a) => { if (W.on[name]) W.on[name](...a); };
W.say = say;
const freshAb = () => ({ move: false, run: 0, jump: 0, climb: null, health: 0, hammer: false, hammerCode: null, gun: false, fire: false, reload: false, delay: 0.45 });
W.ab = freshAb();

// ---- solids
W.solid = (x0, x1, y0, y1, o) => { const s = Object.assign({ x0, x1, y0, y1 }, o); for (let i = Math.floor(x0 / 8); i <= Math.floor(x1 / 8); i++) { if (!W.buckets.has(i)) W.buckets.set(i, []); W.buckets.get(i).push(s); } return s; };
const seen = new Set();
function near(x0, x1, f) {
  seen.clear();
  for (let i = Math.floor(x0 / 8); i <= Math.floor(x1 / 8); i++) for (const s of W.buckets.get(i) || []) if (!seen.has(s) && s.x1 > x0 && s.x0 < x1) { seen.add(s); f(s); }
  for (const e of W.ents) if (e.solid && !e.gone && e.x + e.w / 2 > x0 && e.x - e.w / 2 < x1) f({ x0: e.x - e.w / 2, x1: e.x + e.w / 2, y0: e.y, y1: e.y + e.h, e, one: e.one });
}
const hits = (b, s) => b.x + b.w / 2 > s.x0 + 1e-4 && b.x - b.w / 2 < s.x1 - 1e-4 && b.y + b.h > s.y0 + 1e-4 && b.y < s.y1 - 1e-4;
const touch = (a, b) => Math.abs(a.x - b.x) < (a.w + b.w) / 2 && a.y < b.y + b.h && b.y < a.y + a.h;
W.touch = touch;
function free(b, me) { let ok = true; near(b.x - b.w / 2, b.x + b.w / 2, s => { if (s.e !== me && !s.one && hits(b, s)) ok = false; }); return ok; }
/** Moves a box and stops it at solids. Returns what it ran into: { wall, ground, roof }. */
function move(b, dx, dy) {
  const r = { wall: null, ground: null, roof: false };
  if (dx) {
    b.x += dx;
    near(b.x - b.w / 2, b.x + b.w / 2, s => {
      if (s.e === b || s.one || !hits(b, s)) return;
      if (b.stepUp && s.y1 - b.y <= (b.ground ? 0.32 : s.e && s.e.crate ? 0 : 0.16) && free({ x: b.x, y: s.y1 + 0.01, w: b.w, h: b.h }, b)) { b.y = s.y1; if (!b.ground && b.vy > 0) b.vy = 0; return; }
      if (s.e && s.e.push && b === W.p && b.ground && b.y < s.y1 - 0.4) { const was = s.e.x; s.e.push(dx); if (s.e.x !== was) { b.x = dx > 0 ? s.e.x - s.e.w / 2 - b.w / 2 : s.e.x + s.e.w / 2 + b.w / 2; b.pushing = 0.1; return; } }
      b.x = dx > 0 ? s.x0 - b.w / 2 : s.x1 + b.w / 2; r.wall = s;
    });
  }
  if (dy) {
    const was = b.y; b.y += dy;
    near(b.x - b.w / 2, b.x + b.w / 2, s => {
      if (s.e === b || !hits(b, s)) return;
      if (s.one && (dy > 0 || was < s.y1 - 0.06)) return;
      if (dy < 0) { if (was >= s.y1 - 0.3) { b.y = s.y1; r.ground = s; } } else if (was + b.h <= s.y0 + 0.3) { b.y = s.y0 - b.h; r.roof = true; }
    });
  }
  return r;
}
W.move = move;
/** Straight line through the world: the first solid in the way, or null. skip = entity to leave out. */
W.ray = (x, y, dx, dy, skip) => {
  const len = Math.hypot(dx, dy), n = Math.max(1, Math.ceil(len / 0.12)); let hit = null;
  for (let i = 1; i < n && !hit; i++) { const px = x + dx * i / n, py = y + dy * i / n; near(px - 0.01, px + 0.01, s => { if (!hit && s.e !== skip && !s.one && py > s.y0 && py < s.y1) hit = { d: len * i / n, x: px, y: py, s }; }); }
  return hit;
};

// ---- entities. x = middle, y = bottom. Plain fields are put back on a restart.
W.ent = (S, o, view) => {
  const e = Object.assign({ x: 0, y: 0, w: 1, h: 1, solid: false, gone: false, S }, o); e.view = view; W.ents.push(e); S.ents.push(e); return e;
};
const isPlain = v => v === null || ['number', 'boolean', 'string'].includes(typeof v);
W.snap = S => { for (const e of S.ents) { e.s0 = {}; for (const k of Object.keys(e)) if (k !== 's0' && isPlain(e[k])) e.s0[k] = e[k]; } };
W.reset = S => { for (const e of S.ents) { if (e.s0) Object.assign(e, e.s0); if (e.onReset) e.onReset(); } };

// ---- shots
W.shoot = (x, y, a, from, dmg, speed = 34, orb) => {
  let s = W.shots.find(q => q.dead && q.orb === !!orb && q.from === from); if (!s) { s = { orb: !!orb, from, m: orb ? V.orb(0xff5a3a) : V.bullet(from === 'player' ? 0xffb040 : from === 'ally' ? 0x59d0ff : 0xff4a3a) }; W.shots.push(s); }
  Object.assign(s, { x, y, vx: Math.cos(a) * speed, vy: Math.sin(a) * speed, dmg, dead: false, l: orb ? 6 : 1.1 }); s.m.visible = true; s.m.rotation.z = a; s.m.position.set(x, y, 0); return s;
};
function stepShots(dt) {
  for (const s of W.shots) {
    if (s.dead) continue;
    s.l -= dt; const n = 2; let kill = s.l <= 0;
    for (let i = 0; i < n && !kill; i++) {
      s.x += s.vx * dt / n; s.y += s.vy * dt / n;
      const b = { x: s.x, y: s.y - 0.08, w: 0.2, h: 0.16 };
      if (s.from !== 'player' && s.from !== 'ally') { if (touch(b, W.p) && !W.p.dead) { W.hurt(s.dmg, Math.sign(s.vx) * 4); kill = true; } }
      else for (const e of W.ents) if (e.hit && !e.gone && touch(b, e.hurt ? e.hurt() : e)) { const r = e.hit(s.dmg, 'shot', Math.sign(s.vx), s); if (r === undefined || r) { kill = true; if (r === 'block') say('snd', 'clank'); break; } }
      if (!kill) near(s.x - 0.02, s.x + 0.02, q => { if (!q.one && s.y > q.y0 && s.y < q.y1 && !(q.e && q.e.hit)) kill = true; });
      if (kill) V.sparks.burst(s.x, s.y, s.orb ? 0xff6a3a : 0xffc060, 7, 5, { life: 0.25 });
    }
    s.m.position.set(s.x, s.y, 0); if (kill) { s.dead = true; s.m.visible = false; }
  }
}

// ---- the player
W.makePlayer = () => { const p = W.p = { x: 0, y: 0, w: 0.56, h: 1.45, vx: 0, vy: 0, face: 1, hp: 0, max: 0, inv: 0, ammo: 0, reserve: 0, stepUp: true, walk: 0, turn: 0, swing: 0, fireT: 0, reloadT: 0, coyote: 0, buffer: 0, calm: 0, deadT: 0, lean: 0, squash: 0, key: false, step: 0, aimA: 0, gunT: 0 }; p.view = V.model.hero(); return p; };
W.full = () => { const p = W.p; p.hp = p.max = W.ab.health; if (W.ab.gun) { p.ammo = 6; p.reserve = 30; } p.reloadT = 0; };
W.spawn = () => { const p = W.p, S = W.S(); W.reset(S); Object.assign(p, { x: S.x + S.spawn, y: S.y + (S.spawnY || 0) + 0.02, vx: 0, vy: 0, dead: false, deadT: 0, inv: 1, swing: 0, ladder: null, face: 1, ground: null, key: false }); W.full(); for (const s of W.shots) { s.dead = true; s.m.visible = false; } p.view.visible = true; say('spawn'); };
W.S = () => W.sections[W.cur - 1];
W.hurt = (n, kx = 0) => {
  const p = W.p; if (p.dead || p.inv > 0 || W.cine) return; if (!W.ab.health) return W.die();
  p.hp -= n; p.calm = 0; p.inv = 0.55; if (kx) { p.vx = kx; p.vy = Math.max(p.vy, 3.5); p.stun = 0.16; } V.cam.shake = Math.max(V.cam.shake, 0.5); V.sparks.burst(p.x, p.y + 0.9, 0xff4030, 10, 5); say('snd', 'hurt'); say('hurt'); if (p.hp <= 0) W.die();
};
W.die = () => { const p = W.p; if (p.dead || W.cine) return; p.dead = true; p.deadT = 1.0; p.hp = 0; p.view.visible = false; V.cam.shake = 0.9; V.sparks.burst(p.x, p.y + 0.8, 0xff8a2a, 46, 8, { life: 0.8 }); V.sparks.burst(p.x, p.y + 0.8, 0xbfd0e0, 14, 5, { life: 0.7 }); say('snd', 'die'); say('died'); };

function stepPlayer(dt) {
  const p = W.p, I = W.in, A = W.ab;
  if (p.dead) { p.deadT -= dt; if (p.deadT <= 0) W.spawn(); return; }
  p.inv -= dt; p.stun = (p.stun || 0) - dt; p.calm += dt; p.pushing = (p.pushing || 0) - dt; p.gunT -= dt;
  if (A.health && p.calm > 4 && p.hp < p.max && !W.S().noHeal) p.hp = Math.min(p.max, p.hp + 9 * dt);
  // standing on something that moves
  if (p.ground && p.ground.e) { const e = p.ground.e; if (e.gone || !e.solid) p.ground = null; else { if (e.dx) move(p, e.dx, 0); if (e.dy) p.y = e.y + e.h; } }
  const dir = I.stop ? 0 : (I.r ? 1 : 0) - (I.l ? 1 : 0), run = I.run && A.run;
  let want = A.move && p.stun <= 0 ? dir * (run ? A.run : 4) : 0; if (p.swing > 0.12 && p.ground) want *= 0.35;
  if (dir && p.swing <= 0 && p.gunT <= 0) p.face = dir;
  // ladder
  const lad = A.climb && W.ents.find(e => e.ladder && Math.abs(e.x - p.x) < 0.5 && p.y < e.y + e.h && p.y + 0.6 > e.y);
  if (!p.ladder && lad && !p.noLad && ((I.u && p.y < lad.y + lad.h - 0.3) || (I.d && p.y > lad.y + 0.2 && !p.ground))) { p.ladder = lad; say('snd', 'step'); }
  p.noLad = Math.max(0, (p.noLad || 0) - dt);
  if (p.ladder) {
    const L = p.ladder, v = A.climb((I.u ? 1 : 0) - (I.d ? 1 : 0)); p.x += (L.x - p.x) * Math.min(1, dt * 14); p.vx = 0; p.vy = 0; const r = move(p, 0, v * dt); p.climbA = (p.climbA || 0) + v * dt * 3;
    if (p.y > L.y + L.h) p.y = L.y + L.h;
    if ((dir && (free({ x: p.x + dir * 0.5, y: p.y + 0.02, w: p.w, h: p.h }, p) && !I.u && !I.d || p.y >= L.y + L.h - 0.05)) || (r.ground && I.d)) { p.ladder = null; p.vx = dir * 4; p.noLad = 0.3; if (p.y >= L.y + L.h - 0.4) p.vy = 3; }
    if (I.jump) { p.ladder = null; p.vy = (A.jump || 4) * 0.8; p.noLad = 0.3; I.jump = 0; }
    p.ground = null;
  } else {
    const acc = p.ground ? 62 : 34; p.vx += Math.max(-acc * dt, Math.min(acc * dt, want - p.vx));
    p.vy = Math.max(-24, p.vy - G * dt);
    p.coyote = p.ground ? 0.1 : p.coyote - dt; p.buffer -= dt; if (I.jump) { p.buffer = 0.12; I.jump = 0; }
    if (p.buffer > 0 && p.coyote > 0 && A.jump && p.stun <= 0) { p.vy = A.jump; p.buffer = p.coyote = 0; p.ground = null; p.squash = -0.18; say('snd', 'jump'); V.sparks.burst(p.x, p.y + 0.05, 0x9fb0c0, 5, 2, { life: 0.3, g: 0, k: 0.7 }); }
    const g0 = p.ground, fall = p.vy, r = move(p, p.vx * dt, 0); if (r.wall) p.vx = 0;
    const q = move(p, 0, (p.vy + (g0 ? 0 : G * dt / 2)) * dt - (g0 && p.vy <= 0 ? 0.02 : 0));
    p.ground = q.ground; if (q.ground) { if (!g0 && fall < -5) { p.squash = Math.min(0.3, -fall / 45); say('snd', 'land'); V.sparks.burst(p.x, p.y + 0.05, 0x9fb0c0, 6, 2.4, { life: 0.3, g: 0, k: 0.7 }); } p.vy = 0; if (q.ground.e && q.ground.e.stood) q.ground.e.stood(); } if (q.roof && p.vy > 0) p.vy = 0;
  }
  // hammer
  p.swing -= dt;
  if (I.melee && A.hammer && p.swing <= 0 && !p.ladder) { p.swing = 0.36; p.struck = false; if (I.aim) p.face = I.aim[0] >= p.x ? 1 : -1; say('snd', 'swing'); }
  if (p.swing > 0 && p.swing < 0.24 && !p.struck) {
    p.struck = true; const box = { x: p.x + p.face * 0.95, y: p.y - 0.1, w: 1.7, h: 2.3 };
    const l = W.ents.filter(e => !e.gone && (e.hit || e.knock) && touch(box, e.hurt ? e.hurt() : e)).sort((a, b) => Math.abs(a.x - p.x) - Math.abs(b.x - p.x));
    const kn = l.find(e => e.knock); if (kn) kn.knock();
    const t = l.find(e => e.hit);
    if (t) { if (A.hammerCode) A.hammerCode(t, d => { const q = t.hit(d, 'hammer', p.face); if (q === 'block') say('snd', 'clank'); else say('snd', 'bash'); }); else say('snd', 'clank'); V.cam.shake = Math.max(V.cam.shake, 0.38); V.sparks.burst(p.x + p.face * 1.2, p.y + 0.8, 0xffb050, 12, 6, { life: 0.3 }); }
  }
  // pistol
  p.fireT -= dt; if (p.reloadT > 0) { p.reloadT -= dt; if (p.reloadT <= 0) { const m = Math.min(6 - p.ammo, p.reserve); p.ammo += m; p.reserve -= m; say('snd', 'loaded'); } }
  if (I.reload && A.reload && p.reloadT <= 0 && p.ammo < 6 && p.reserve > 0) { p.reloadT = 0.75; say('snd', 'reload'); } I.reload = 0;
  if (I.fire && A.gun && A.fire && p.fireT <= 0 && p.reloadT <= 0 && !p.ladder) {
    if (p.ammo > 0) {
      const y = p.y + 0.92; let a;
      if (I.aim) { a = Math.atan2(I.aim[1] - y, I.aim[0] - p.x); p.face = Math.cos(a) >= 0 ? 1 : -1; }
      else { a = p.face > 0 ? 0 : Math.PI; let best = 16; for (const e of W.ents) if (e.aim && !e.gone) { const h = e.hurt ? e.hurt() : e, dx = h.x - p.x, dy = h.y + h.h / 2 - y, d = Math.hypot(dx, dy); if (d < best && dx * p.face > 0 && Math.abs(dy) < Math.abs(dx) * 2.2) { best = d; a = Math.atan2(dy, dx); } } }
      p.ammo--; p.fireT = A.delay; p.gunT = 0.5; p.aimA = a; p.kick = 1; W.shoot(p.x + Math.cos(a) * 0.55, y + Math.sin(a) * 0.55, a, 'player', 20); V.sparks.burst(p.x + Math.cos(a) * 0.7, y + Math.sin(a) * 0.7, 0xffd070, 6, 7, { dir: a, spread: 0.6, life: 0.14, g: 0 }); V.cam.shake = Math.max(V.cam.shake, 0.22); say('snd', 'shot');
    } else { p.fireT = 0.35; say('snd', 'empty'); say('empty'); }
  }
  if (p.y < W.S().y - 9) W.die();
}
function drawPlayer(dt) {
  const p = W.p, g = p.view, on = p.ground, sp = Math.abs(p.vx); p.turn += ((p.face > 0 ? -0.42 : Math.PI + 0.42) - p.turn) * Math.min(1, dt * 14); if (p.ladder) p.turn += (Math.PI / 2 - p.turn) * Math.min(1, dt * 14);
  g.position.set(p.x, p.y, p.ladder ? -0.25 : 0); g.rotation.y = p.turn; g.visible = !p.dead && !(p.inv > 0 && p.inv < 0.5 && Math.floor(p.inv * 16) % 2);
  if (on && sp > 0.5) { const o = p.walk; p.walk += sp * dt * 2.1; if (Math.floor(o / Math.PI) !== Math.floor(p.walk / Math.PI)) say('snd', 'step'); } else p.walk *= 0.9;
  const s = p.ladder ? Math.sin(p.climbA || 0) : Math.sin(p.walk), amp = p.ladder ? 0.7 : on ? Math.min(1, sp / 6) * 0.95 : 0;
  g.legs[0].rotation.z = on || p.ladder ? s * amp : 0.5; g.legs[1].rotation.z = on || p.ladder ? -s * amp : -0.35;
  g.arms[0].rotation.z = -s * amp * 0.8; g.arms[1].rotation.z = s * amp * 0.8; if (!on && !p.ladder) { g.arms[0].rotation.z = 0.9; g.arms[1].rotation.z = 0.9; } if (p.ladder) { g.arms[0].rotation.z = 2.4 + s * 0.5; g.arms[1].rotation.z = 2.4 - s * 0.5; } if (p.pushing > 0) g.arms[0].rotation.z = g.arms[1].rotation.z = 1.4;
  if (!W.ab.move) { g.b.rotation.z = -0.12; g.h.rotation.z = -0.3; } else { p.lean += (Math.max(-0.2, Math.min(0.2, p.vx * p.face * -0.026)) - p.lean) * Math.min(1, dt * 10); g.b.rotation.z = p.lean; g.h.rotation.z = -p.lean * 0.6; }
  p.squash *= Math.exp(-dt * 11); g.b.scale.set(1 + p.squash * 0.5, 1 - p.squash, 1 + p.squash * 0.5); g.b.position.y = on ? Math.abs(Math.sin(p.walk)) * 0.05 * amp : 0;
  g.ham.visible = W.ab.hammer && (p.swing > 0 || !(p.gunT > 0)) && !p.ladder; g.gun.visible = W.ab.gun && !(p.swing > 0) && !p.ladder;
  if (p.swing > 0) { const k = 1 - p.swing / 0.36; g.arms[1].rotation.z = k < 0.3 ? 2.6 * (k / 0.3) : 2.6 - 3.0 * Math.min(1, (k - 0.3) / 0.3); }
  p.kick = (p.kick || 0) * Math.exp(-dt * 16); if (p.gunT > 0) { let a = p.face > 0 ? p.aimA : Math.PI - p.aimA; if (a > Math.PI) a -= 2 * Math.PI; g.arms[0].rotation.z = Math.PI / 2 + a + p.kick * 0.35; } if (g.gun.visible) g.gun.rotation.z = p.gunT > 0 ? -Math.PI / 2 : -0.5;
  g.flame.scale.set(1, (0.8 + Math.random() * 0.5) * (W.ab.move ? 1 : 0.35), 1); g.flame.rotation.z = p.vx * p.face * 0.05; if (W.ab.move && Math.random() < dt * 9) V.sparks.one(p.x - p.face * 0.05, p.y + 1.6, 0, -p.vx * 0.1, 1 + Math.random(), 0, 0xff8a2a, 0.45, 0.07);
}

// ---- one step of the world
W.step = dt => {
  W.t += dt; const p = W.p;
  for (const e of W.ents) if (e.update && !e.gone && (Math.abs(e.x - p.x) < 46 || e.always)) e.update(dt);
  stepPlayer(dt); stepShots(dt); W.in.melee = W.in.use = 0; W.in.jump = 0;
  if (W.fixed && !p.dead && !W.over) { const S = W.S(); if (S.goal ? S.goal(p) : p.x > S.x + S.exit && p.y > S.end.y - 1 && p.ground) say('passed', S); }
};
W.draw = dt => { drawPlayer(dt); for (const e of W.ents) { if (!e.view) continue; const far = Math.abs(e.x - V.cam.x) > 40; e.view.visible = !e.gone && !e.hide && !far; if (far) continue; if (!e.still) { e.view.position.x = e.x; e.view.position.y = e.y + (e.vdy || 0); } if (e.draw) e.draw(dt); } };
W.clearAll = () => { W.ents.length = 0; W.sections.length = 0; W.buckets.clear(); W.shots.length = 0; W.ab = freshAb(); W.over = false; W.cine = null; };
root.World = W;
})(window);
