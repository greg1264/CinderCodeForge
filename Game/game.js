// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// "Broken Build": menus, code panel, sound, saving, and the main loop.
(function () {
'use strict';
const $ = id => document.getElementById(id), W = World, V = View, I = W.in, N = Objectives.list.length;
const host = window.chrome && window.chrome.webview;      // inside CinderCode
const SAVE = 'broken-build-1';
let save = { mode: 'easy', lang: 'cpp', cur: { easy: 0, hard: 0 }, max: { easy: 0, hard: 0 }, code: { easy: {}, hard: {} }, stats: {}, gfx: 'high', snd: true };
try { save = Object.assign(save, JSON.parse(localStorage.getItem(SAVE) || '{}')); } catch (e) { /* first run, or no storage here */ }
if (!Objectives.sets[save.lang]) save.lang = 'cpp';
Objectives.use(save.lang);
const OBJ = () => Objectives.list, sets = Object.values(Objectives.sets);
/** Progress is kept per language and mode. C++ keeps the names of the first version. */
const slot = (m = save.mode) => save.lang === 'cpp' ? m : save.lang + '-' + m;
const store = () => { try { localStorage.setItem(SAVE, JSON.stringify(save)); } catch (e) { /* plays on without saving */ } };
const stats = () => save.stats[slot()] = save.stats[slot()] || { time: 0, builds: 0, failed: 0, restarts: 0, hints: 0 };
let screen = 'menu', panel = null, built = false, tipT = 0;

// ---------------------------------------------------------------- sound: small synth, no files
const Snd = (() => {
  let ac, out, nb; const T0 = () => ac.currentTime;
  const start = () => { if (ac) { if (ac.state === 'suspended') ac.resume(); return; } try { ac = new AudioContext(); } catch (e) { return; } out = ac.createGain(); out.gain.value = save.snd ? 0.5 : 0; out.connect(ac.destination); nb = ac.createBuffer(1, ac.sampleRate, ac.sampleRate); const d = nb.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1; hum(); };
  const hum = () => { const g = ac.createGain(), f = ac.createBiquadFilter(); f.type = 'lowpass'; f.frequency.value = 190; g.gain.value = 0.055; for (const q of [41, 41.4, 61.8]) { const o = ac.createOscillator(); o.type = 'sawtooth'; o.frequency.value = q; o.connect(f); o.start(); } const l = ac.createOscillator(), lg = ac.createGain(); l.frequency.value = 0.13; lg.gain.value = 70; l.connect(lg); lg.connect(f.frequency); l.start(); f.connect(g); g.connect(out); };
  const tone = (f0, f1, d, v = 0.2, type = 'square', at = 0) => { const o = ac.createOscillator(), g = ac.createGain(), t = T0() + at; o.type = type; o.frequency.setValueAtTime(f0, t); o.frequency.exponentialRampToValueAtTime(Math.max(20, f1), t + d); g.gain.setValueAtTime(v, t); g.gain.exponentialRampToValueAtTime(0.0008, t + d); o.connect(g); g.connect(out); o.start(t); o.stop(t + d + 0.02); };
  const noise = (d, f0, f1, v = 0.3, q = 0.8, at = 0, type = 'lowpass') => { const s = ac.createBufferSource(), g = ac.createGain(), f = ac.createBiquadFilter(), t = T0() + at; s.buffer = nb; s.loop = true; f.type = type; f.Q.value = q; f.frequency.setValueAtTime(f0, t); f.frequency.exponentialRampToValueAtTime(Math.max(40, f1), t + d); g.gain.setValueAtTime(v, t); g.gain.exponentialRampToValueAtTime(0.0008, t + d); s.connect(f); f.connect(g); g.connect(out); s.start(t, Math.random() * 0.5); s.stop(t + d + 0.02); };
  const S = {
    step: () => noise(0.05, 900, 300, 0.07), land: () => { noise(0.12, 500, 90, 0.22); }, jump: () => tone(190, 420, 0.13, 0.09, 'triangle'), hurt: () => { tone(220, 70, 0.22, 0.2, 'sawtooth'); noise(0.12, 1800, 300, 0.2); }, die: () => { tone(300, 40, 0.6, 0.2, 'sawtooth'); noise(0.5, 2400, 80, 0.35); },
    swing: () => noise(0.16, 700, 2600, 0.14, 1.5, 0, 'bandpass'), bash: () => { tone(150, 50, 0.16, 0.3, 'triangle'); noise(0.14, 2200, 200, 0.3); }, clank: () => { tone(1250, 1150, 0.16, 0.08); tone(1870, 1800, 0.12, 0.05); noise(0.05, 5000, 2000, 0.12); }, bell: () => { for (const [f, v] of [[523, 0.2], [1046, 0.1], [1570, 0.07], [2210, 0.04]]) tone(f, f * 0.995, 1.6, v, 'sine'); },
    shot: () => { noise(0.13, 5200, 260, 0.34); tone(520, 90, 0.1, 0.2, 'square'); }, shot2: () => { noise(0.08, 3600, 400, 0.12); tone(700, 200, 0.08, 0.07); }, empty: () => tone(1400, 1300, 0.03, 0.09), reload: () => { noise(0.05, 3000, 1200, 0.15); noise(0.06, 2000, 900, 0.18, 1, 0.3); }, loaded: () => noise(0.06, 3800, 1500, 0.22), ping: () => { tone(1320, 1320, 0.25, 0.12, 'triangle'); noise(0.06, 5000, 2500, 0.12); }, charge: k => tone(300 + 500 * (k || 0), 340 + 600 * (k || 0), 0.14, 0.13, 'triangle'),
    boom: () => { noise(0.6, 1500, 50, 0.55); tone(110, 32, 0.5, 0.4, 'sine'); }, thud: () => { noise(0.12, 420, 70, 0.3); tone(90, 45, 0.14, 0.25, 'sine'); }, door: () => { noise(0.5, 300, 900, 0.16, 3); tone(70, 110, 0.4, 0.1, 'sawtooth'); }, crack: () => noise(0.12, 1800, 500, 0.13, 2), click: () => tone(700, 500, 0.05, 0.12), zap: () => { for (let i = 0; i < 5; i++) tone(1500 + Math.random() * 1500, 200, 0.06, 0.1, 'sawtooth', i * 0.03); }, fire: () => noise(0.3, 500, 1400, 0.09),
    growl: () => tone(70, 120, 0.5, 0.22, 'sawtooth'), orb: () => tone(420, 160, 0.22, 0.12, 'triangle'), chargeUp: () => tone(70, 520, 2.3, 0.13, 'sawtooth'), heal: () => { [392, 494, 587].forEach((f, i) => tone(f, f, 0.22, 0.09, 'sine', i * 0.08)); }, bossHit: () => { noise(0.07, 2600, 500, 0.2); tone(240, 150, 0.08, 0.14, 'square'); }, down: () => tone(500, 60, 1.0, 0.16, 'triangle'),
    pick: () => { [660, 880, 1320].forEach((f, i) => tone(f, f, 0.12, 0.11, 'triangle', i * 0.06)); }, key: () => noise(0.025, 3200, 1500, 0.06), fail: () => { tone(160, 150, 0.14, 0.14); tone(120, 110, 0.2, 0.14, 'square', 0.13); }, ok: () => { [523, 659, 784, 1046].forEach((f, i) => tone(f, f, 0.24, 0.12, 'triangle', i * 0.075)); }, pass: () => { [392, 523, 659].forEach((f, i) => tone(f, f, 0.3, 0.1, 'triangle', i * 0.09)); }, open: () => tone(300, 620, 0.1, 0.08, 'triangle'), heart: () => { tone(40, 160, 3, 0.35, 'sawtooth'); noise(3, 80, 900, 0.3); [262, 330, 392, 523, 659, 784].forEach((f, i) => tone(f, f, 2.4, 0.09, 'triangle', 2.4 + i * 0.12)); },
  };
  return { start, set(on) { if (out) out.gain.value = on ? 0.5 : 0; }, play(n, a) { if (ac && save.snd && S[n]) S[n](a); } };
})();

// ---------------------------------------------------------------- messages from the world
let noteT;
const note = t => { const n = $('note'); n.textContent = t; n.classList.add('on'); clearTimeout(noteT); noteT = setTimeout(() => n.classList.remove('on'), 2600); };
const later = (f, ms) => setTimeout(f, ms);
W.on = {
  snd: (n, a) => Snd.play(n, a), note,
  hurt() { const f = $('flash'); f.style.transition = 'none'; f.style.opacity = 0.55; requestAnimationFrame(() => { f.style.transition = 'opacity .5s'; f.style.opacity = 0; }); },
  died() { stats().restarts++; },
  empty() { note(W.ab.reload ? 'Empty. Reload with R' : W.p.reserve > 0 ? 'Empty. Take the ammo box' : 'Empty'); if (!W.ab.reload) W.p.wantAmmo = true; },
  passed(S) { if (S.passed) return; S.passed = true; Snd.play('pass'); next(S.n + 1); },
  finished() { store(); later(showEnd, 1600); },
};
function next(n) {
  if (n > N) return; W.cur = n; W.fixed = false; W.full(); W.S().show('bad'); save.cur[slot()] = n; save.max[slot()] = Math.max(save.max[slot()] || 0, n); store(); hud(true);
  const z = Objectives.zones.find(q => q.from === n); if (z) { $('zone').textContent = z.name; $('zone').classList.add('on'); later(() => $('zone').classList.remove('on'), 2100); }
}
function hud(flash) {
  const S = W.S(), o = S.o; $('num').textContent = String(o.n).padStart(2, '0'); $('ttl').textContent = o.title; const t = $('todo'); t.className = W.fixed ? 'do' : ''; t.textContent = W.fixed ? o.use : 'Find the red terminal and press E';
  const A = W.ab, k = [['A D', 'walk']]; if (A.run) k.push(['Shift', 'run']); if (A.jump) k.push(['Space', 'jump']); if (A.climb) k.push(['W S', 'climb']); if (A.hammer) k.push(['F', 'hammer']); if (A.fire) k.push(['Left mouse', 'shoot']); if (A.reload) k.push(['R', 'reload']); k.push(['T', 'restart here']);
  $('keys').innerHTML = k.map(([a, b]) => `<b>${a}</b>${b}`).join(''); void flash;
}

// ---------------------------------------------------------------- the code panel
const esc = s => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
let types = null, lang = null;
const paint = s => lang.paint(s, types).map(([t, k]) => k === 'ws' || k === 'id' || k === 'op' ? esc(t) : `<i class="${k}" style="font-style:normal">${esc(t)}</i>`).join('');
const goText = o => Objectives.words(o).go + ' <kbd>Enter</kbd>';
function openPanel(S) {
  const o = S.o, mode = save.mode, old = W.fixed && (save.code[slot()] || {})[o.n]; lang = o.lang; types = new Set([...(o.decl + o.code).matchAll(/\b(?:class|struct|enum class|enum)\s+(\w+)/g)].map(m => m[1]));
  panel = { S, o, inputs: [], fails: 0, ok: false, ghosts: [], shown: mode === 'easy' }; clearKeys();
  $('tab').textContent = o.file; $('goal').textContent = o.goal; $('teach').textContent = mode === 'easy' ? o.teach : ''; $('out').innerHTML = ''; $('hint').hidden = true; $('build').innerHTML = goText(o); $('code').className = '';
  $('use').innerHTML = o.names.length ? '<span>You can use</span>' + o.names.map(n => `<code>${esc(n)}</code>`).join('') : '';
  const code = $('code'); code.innerHTML = ''; let h = 0;
  o.code.split('\n').forEach((line, i) => {
    const row = document.createElement('div'); row.className = 'ln'; row.dataset.n = i + 1; row.innerHTML = `<u>${i + 1}</u>`; let at = 0, m; const re = new RegExp(Objectives.HOLE.source, 'g');
    while ((m = re.exec(line))) {
      const pre = line.slice(at, m.index), k = h++, q = o.holes[k]; row.insertAdjacentHTML('beforeend', `<span>${paint(pre)}</span>`);
      const g = document.createElement('div'); g.className = 'ln ghost'; const col = pre.length; g.innerHTML = `<u>type</u><span style="padding-left:${col}ch"><span></span></span>`; g.hidden = !panel.shown; code.append(g); panel.ghosts.push(g);
      const box = document.createElement('span'); box.className = 'hole'; box.innerHTML = '<span></span><input autocomplete="off" autocapitalize="off" spellcheck="false" aria-label="Your code, line ' + (i + 1) + '">'; const inp = box.lastChild, show = box.firstChild; inp.value = old ? old[k] : q.start; box.style.setProperty('--w', Math.max(q.answer.length, q.start.length, 9) + 1 + 'ch');
      const upd = () => { show.innerHTML = paint(inp.value) || '&nbsp;'; show.style.minWidth = inp.value.length + 1 + 'ch'; const a = q.answer, v = inp.value; let bad = false; g.querySelector('span span').innerHTML = [...a].map((c, j) => { if (j < v.length && !bad && v[j] === c) return `<s class="y">${esc(c)}</s>`; if (j < v.length && !bad) { bad = true; return `<s class="n">${c === ' ' ? '&nbsp;' : esc(c)}</s>`; } return `<s>${esc(c)}</s>`; }).join(''); };
      inp.addEventListener('input', () => { upd(); Snd.play('key'); if (panel.ok) { panel.ok = false; $('build').innerHTML = goText(o); $('code').className = ''; } });
      inp.addEventListener('keydown', e => { if (e.key === 'Enter') { e.preventDefault(); e.stopPropagation(); const nx = panel.inputs[k + 1]; if (panel.ok) closePanel(); else if (nx && !nx.value.trim()) nx.focus(); else build(); } else if (e.key === 'ArrowDown' && panel.inputs[k + 1]) panel.inputs[k + 1].focus(); else if (e.key === 'ArrowUp' && panel.inputs[k - 1]) panel.inputs[k - 1].focus(); });
      row.append(box); panel.inputs.push(inp); upd(); at = m.index + m[0].length;
    }
    row.insertAdjacentHTML('beforeend', `<span>${paint(line.slice(at)) || (at ? '' : ' ')}</span>`); code.append(row);
  });
  const longest = Math.max(...o.source(o.holes.map(q => q.answer)).split('\n').map(l => l.length)); $('panel').hidden = false; $('keys').hidden = true;
  code.style.setProperty('--fs', Math.max(12.5, Math.min(18, (code.clientWidth - 24) / (longest + 7.5) / 0.6)).toFixed(1) + 'px');
  for (let f = parseFloat(code.style.getPropertyValue('--fs')); f > 11 && code.scrollWidth > code.clientWidth; ) code.style.setProperty('--fs', (f -= .25) + 'px');
  const f = panel.inputs[0]; f.focus(); f.setSelectionRange(f.value.length, f.value.length); screen = 'code'; $('zone').classList.remove('on'); Snd.play('open');
}
function build() {
  const p = panel, o = p.o, texts = p.inputs.map(i => i.value), r = Objectives.build(o, texts), out = $('out'), st = stats(); st.builds++;
  document.querySelectorAll('.ln.bad').forEach(l => l.classList.remove('bad')); const w = Objectives.words(o); let h = `<p>${w.start(o.file)}</p>`;
  if (r.ok) {
    h += `<p class="good">${w.ok}</p>` + (r.info ? `<p>${esc(r.info)}</p>` : ''); p.ok = true; (save.code[slot()] = save.code[slot()] || {})[o.n] = texts; $('code').className = 'done'; $('teach').textContent = o.teach; $('build').innerHTML = 'Continue <kbd>Enter</kbd>'; $('hint').hidden = true; Snd.play('ok'); p.prog = r.prog;
  } else {
    st.failed++; p.fails++; Snd.play('fail'); if (r.ran && r.errors.length) h += `<p class="good">${w.half}</p>`;
    for (const e of r.errors.slice(0, 3)) { const last = o.code.split('\n').length, n = Math.min(e.line, last); h += `<p class="err">${esc(w.error(o.file, { line: n, code: e.code, msg: e.msg }))}</p>` + (e.plain ? `<p class="plain">${esc(e.plain)}</p>` : ''); const l = document.querySelector(`.ln[data-n="${n}"]`); if (l) l.classList.add('bad'); }
    if (r.fail) h += `<p class="good">${w.half}</p><p class="err">Test failed</p><p class="plain">${esc(r.fail)}${r.hint ? '<br>' + esc(r.hint) : ''}</p>`;
    if (!p.shown && p.fails >= 2) $('hint').hidden = false;
  }
  out.innerHTML = h; out.scrollTop = 0; const act = document.querySelector('.ln.bad') || document.activeElement.closest('.ln'); if (act) act.scrollIntoView({ block: 'nearest' }); store();
}
function closePanel() {
  const p = panel; if (!p) return; panel = null; $('panel').hidden = true; $('keys').hidden = false; screen = 'play'; clearKeys(); $('view').focus();
  if (p.ok) { p.S.apply(p.prog, true); W.fixed = true; W.snap(p.S); p.S.show('ok'); hud(true); tipT = 0; const f = p.S.focus; if (f) W.cine = { x: p.S.x + f[0], y: p.S.y + f[1], t: 1.7 }; }
}
$('build').onclick = () => { if (panel.ok) closePanel(); else build(); };
$('shut').onclick = closePanel;
$('hint').onclick = () => { panel.shown = true; panel.ghosts.forEach(g => { g.hidden = false; }); $('teach').textContent = panel.o.teach; $('hint').hidden = true; stats().hints++; panel.inputs[0].focus(); };

// ---------------------------------------------------------------- start, menu, end
function world() { if (built) { for (const o of [...V.scene.children]) if (!V.base.has(o)) { V.scene.remove(o); o.traverse(q => { if (q.geometry) q.geometry.dispose(); }); } V.clear(); W.clearAll(); } Level.build(); W.makePlayer(); built = true; }
function start(mode, n, lg) {
  Snd.start(); save.mode = mode; if (lg) save.lang = lg; W.lang = save.lang; Objectives.use(save.lang); const codes = save.code[slot()] = save.code[slot()] || {}; n = Math.max(1, Math.min(N, n || 1)); if (n === 1) { save.stats[slot()] = null; save.code[slot()] = {}; } stats(); world();
  for (let k = 1; k < n; k++) { const S = W.sections[k - 1], o = S.o; let r = codes[k] ? Objectives.build(o, codes[k]) : { ok: false }; if (!r.ok || S.retune) r = Objectives.build(o, o.holes.map(h => h.answer)); W.cur = k; if (k === 32) break; S.apply(r.prog); if (S.skip) S.skip(); S.passed = true; W.snap(S); S.show('ok'); }
  next(n); W.spawn(); screen = 'play'; $('menu').hidden = $('end').hidden = true; $('hud').hidden = $('keys').hidden = false; document.activeElement.blur(); W.cine = null; camera(0, true); if (n === 1) later(() => { if (screen === 'play' && W.cur === 1 && !W.fixed) openPanel(W.S()); }, 1500);
}
function menu() {
  screen = 'menu'; clearKeys(); $('menu').hidden = false; $('hud').hidden = true; $('end').hidden = $('panel').hidden = true; $('pick').hidden = true; panel = null;
  const c = save.cur[slot()] || 0, playing = built && W.p && W.playing; $('langs').innerHTML = sets.map(s => `<button data-l="${s.id}" aria-pressed="${s.id === save.lang}">${s.name}</button>`).join(''); const g = $('go'); g.hidden = !playing && c < 2; g.textContent = playing ? 'Resume' + (W.lang === save.lang ? '' : ' ' + Objectives.sets[W.lang].name) : `Continue at ${c}: ${OBJ()[c - 1] ? OBJ()[c - 1].title : ''} (${save.mode})`; g.classList.toggle('main', true);
  $('gfx').textContent = 'Graphics: ' + save.gfx; $('snd').textContent = 'Sound: ' + (save.snd ? 'on' : 'off'); later(() => { if (!$('langs').contains(document.activeElement)) (g.hidden ? $('easy') : g).focus(); }, 30);
}
$('langs').onclick = e => { const b = e.target.closest('button'); if (!b) return; save.lang = b.dataset.l; if (!W.playing) Objectives.use(save.lang); store(); menu(); $('langs').querySelector('[aria-pressed=true]').focus(); };
$('go').onclick = () => { if (W.playing) { save.lang = W.lang; screen = 'play'; $('menu').hidden = true; $('hud').hidden = false; document.activeElement.blur(); Snd.start(); } else begin(save.mode, save.cur[slot()]); };
const begin = (m, n, lg) => { W.playing = true; start(m, n, lg); };
$('easy').onclick = () => begin('easy', 1); $('hard').onclick = () => begin('hard', 1);
$('gfx').onclick = () => { save.gfx = save.gfx === 'high' ? 'low' : 'high'; V.setQuality(save.gfx); store(); $('gfx').textContent = 'Graphics: ' + save.gfx; };
$('snd').onclick = () => { save.snd = !save.snd; Snd.start(); Snd.set(save.snd); store(); $('snd').textContent = 'Sound: ' + (save.snd ? 'on' : 'off'); };
$('picker').onclick = () => { const p = $('pick'); if (!p.hidden) { p.hidden = true; return; } const top = Math.max(1, save.max[slot()] || 0), list = Objectives.sets[save.lang].list; p.innerHTML = Objectives.zones.map((z, i) => `<h3>${z.name}</h3><div>${list.filter(o => o.zone === i).map(o => `<button data-n="${o.n}" ${o.n > top ? 'disabled' : ''}><b>${o.n}</b>${o.title}</button>`).join('')}</div>`).join(''); p.hidden = false; };
$('pick').onclick = e => { const b = e.target.closest('button'); if (b && !b.disabled) begin(save.mode, +b.dataset.n); };
function showEnd() {
  screen = 'end'; $('note').classList.remove('on'); $('hud').hidden = true; $('end').hidden = false; W.playing = false; const s = stats(), m = Math.floor(s.time / 60); const w = Objectives.words(OBJ()[0]); $('endttl').innerHTML = w.end; $('endline').textContent = `All ${N} objectives fixed in ${Objectives.sets[save.lang].name} on ${save.mode}. The forge runs again, on your code.`; save.cur[slot()] = 0; save.max[slot()] = N; store();
  $('stats').innerHTML = [['Time', m + ' min ' + Math.floor(s.time % 60) + ' s'], [w.stats[0], s.builds], [w.stats[1], s.failed], ['Restarts', s.restarts], ['Lines shown', save.mode === 'easy' ? 'all' : s.hints]].map(([a, b]) => `<dt>${a}</dt><dd>${b}</dd>`).join(''); $('again').textContent = save.mode === 'easy' ? 'Play it on hard' : 'Play again';
}
$('again').onclick = () => begin('hard', 1); $('home').onclick = () => menu();

// ---------------------------------------------------------------- keys and mouse
const K = { KeyA: 'l', ArrowLeft: 'l', KeyD: 'r', ArrowRight: 'r', KeyW: 'u', ArrowUp: 'u', KeyS: 'd', ArrowDown: 'd', ShiftLeft: 'run', ShiftRight: 'run', KeyK: 'fire' };
const down = new Set();      // the keys that are down now (by key, so letting go of D while the arrow is still down keeps you walking)
const clearKeys = () => { down.clear(); rep.code = null; for (const k of ['l', 'r', 'u', 'd', 'run', 'fire', 'jump', 'melee', 'use', 'reload']) I[k] = 0; };
// A browser can lose the "key up" (another window takes the focus, a pop-up, a key hook). Then the player would walk on by himself.
// The key pressed last repeats while it is held. When it was repeating and goes quiet without a key up, it isn't down any more.
const rep = { code: null, n: 0, gap: 0, quiet: 0 };
function lostKeys(dt) {
  if (api.bot || !down.size) return;
  if (!document.hasFocus()) return clearKeys();
  rep.quiet += dt; if (rep.code && rep.n > 2 && rep.quiet > Math.max(0.7, rep.gap * 2.5)) clearKeys();
}
addEventListener('keydown', e => {
  if (e.code === 'F11') { e.preventDefault(); if (host) host.postMessage('fullscreen'); else if (document.fullscreenElement) document.exitFullscreen(); else document.documentElement.requestFullscreen().catch(() => {}); return; }
  if (e.code === 'Escape') { e.preventDefault(); if (screen === 'code') { if (panel.ok) panel.ok = panel.ok && true; closePanel(); } else if (screen === 'play') menu(); else if (screen === 'menu' && W.playing) $('go').click(); return; }
  if (screen === 'code' && e.key === 'Enter' && e.target.tagName !== 'BUTTON') { e.preventDefault(); if (panel.ok) closePanel(); return; }
  if (screen !== 'play') return;
  if (e.altKey || e.metaKey) return;
  if (e.repeat && e.code === rep.code) { if (rep.n++) rep.gap = Math.max(rep.gap, rep.quiet); rep.quiet = 0; } else if (!e.repeat) { rep.code = K[e.code] ? e.code : null; rep.n = rep.gap = rep.quiet = 0; }
  if (K[e.code]) { e.preventDefault(); if (e.repeat && !down.has(e.code)) return; if (e.code === 'KeyK') I.aim = null; down.add(e.code); I[K[e.code]] = 1; }   // a repeat never starts a move: the key was let go for us
  if (e.repeat) return;
  if (e.code === 'Space' || ((e.code === 'KeyW' || e.code === 'ArrowUp') && !nearLadder())) { I.jump = 1; e.preventDefault(); }
  if (e.code === 'KeyF' || e.code === 'KeyJ') { I.melee = 1; if (e.code === 'KeyJ') I.aim = null; }
  if (e.code === 'KeyR') I.reload = 1;
  if (e.code === 'KeyE') { e.preventDefault(); use(); }   // or the e lands in the code box that opens
  if (e.code === 'KeyT' && !W.over) { stats().restarts++; W.spawn(); }
  if (e.code === 'KeyM') $('snd').click();
});
addEventListener('keyup', e => { const k = K[e.code]; rep.n = 0; if (e.code === rep.code) rep.code = null; if (!k) return; down.delete(e.code); if (![...down].some(c => K[c] === k)) I[k] = 0; });
addEventListener('blur', clearKeys); document.addEventListener('visibilitychange', clearKeys);
const nearLadder = () => W.ab.climb && W.ents.some(e => e.ladder && Math.abs(e.x - W.p.x) < 0.5 && Math.abs(e.y + e.h / 2 - W.p.y) < e.h);
let mouse = null;
addEventListener('mousemove', e => { mouse = [e.clientX, e.clientY]; });
$('view').tabIndex = -1;
$('view').addEventListener('mousedown', e => { if (screen !== 'play') return; e.preventDefault(); mouse = [e.clientX, e.clientY]; I.aim = V.toWorld(...mouse); if (e.button === 0) I.fire = 1; if (e.button === 2) I.melee = 1; });
addEventListener('mouseup', e => { if (e.button === 0) I.fire = 0; });
addEventListener('contextmenu', e => e.preventDefault());
function target() {
  const p = W.p, S = W.S(); if (!p || p.dead || W.cine || W.over) return null;
  if (S.term && Math.abs(S.term.x - p.x) < 1.35 && Math.abs(S.term.y - p.y) < 1.6 && (!W.fixed || S.retune)) return { x: S.term.x, y: S.term.y + 2.15, text: W.fixed ? 'E  change the code' : 'E  fix the code', use: () => openPanel(S) };
  const u = (S.uses || []).find(q => Math.abs(q.x - p.x) < 1.5 && q.on()); return u ? { x: u.x - 0.5, y: p.y + 2.3, text: u.text, use: u.use } : null;
}
function use() { const t = target(); if (t) t.use(); }

// ---------------------------------------------------------------- camera and loop
let look = 0;
function camera(dt, snap) {
  const c = V.cam, p = W.p, S = W.S(); if (!p) return;
  if (screen === 'menu' && !W.playing) { c.tx = 4.2; c.ty = 1.9; c.td = 9.5; c.tox = -0.36; return; }
  if (screen === 'code') { c.tx = panel.S.term.x + 0.9; c.ty = panel.S.term.y + 1.6; c.td = 11.5; c.tox = 0.47; return; }
  c.tox = screen === 'end' ? -0.3 : 0; if (screen === 'end' || (W.over && W.cur === N)) { c.tx = S.x + 16; c.ty = S.y + 3.4; c.td = 21; return; }
  if (W.cine) { c.tx = W.cine.x; c.ty = W.cine.y + 1.4; c.td = 16; return; }
  look += ((p.face * 2.2) - look) * Math.min(1, dt * 1.8); const y = Math.max(p.y, S.y - 3);
  if (S.arena && p.x > S.x + 6 && p.x < S.x + 30) { c.tx = S.x + 16.5 + (p.x - S.x - 16) * 0.35; c.ty = S.y + 3.6; c.td = 24; } else { c.tx = p.x + look + 0.8; c.ty = y + 2.5; c.td = 18.5; }
  if (snap) { look = 2.2; c.tx = p.x + 3; }
}
const HP = $('hp'), AM = $('ammo'); let hpWas = -1, amWas = '';
function overlay() {
  const p = W.p, A = W.ab; const hv = A.health ? Math.max(0, Math.round(p.hp)) : -1; if (hv !== hpWas) { hpWas = hv; HP.hidden = hv < 0; HP.style.setProperty('--v', hv + '%'); HP.lastChild.textContent = hv; HP.classList.toggle('low', hv < 35); }
  const am = A.gun ? p.ammo + '/' + p.reserve + (p.reloadT > 0) : ''; if (am !== amWas) { amWas = am; AM.hidden = !am; AM.innerHTML = Array.from({ length: 6 }, (_, i) => `<i class="${i < p.ammo ? '' : 'off'}"></i>`).join('') + `<span>${p.reloadT > 0 ? 'reloading' : p.reserve}</span>`; }
  const b = W.boss, B = $('bosshp'), on = b && !b.gone && W.S().arena && b.st !== 'sleep'; B.hidden = !on; if (on) B.querySelector('b').style.width = b.hp / b.max * 100 + '%';
  const t = screen === 'play' && target(), P = $('prompt'); P.hidden = !t; if (t) { const [x, y] = V.toScreen(t.x, t.y, -0.6); P.style.left = x + 'px'; P.style.top = y + 'px'; if (P.textContent !== t.text) P.textContent = t.text; }
}
let last = 0, acc = 0; const DT = 1 / 120;
function tick(dt) {
  lostKeys(dt);
  if (screen === 'play' || screen === 'end') {
    if (mouse && I.aim && !api.bot) I.aim = V.toWorld(...mouse); I.stop = !!W.cine; if (W.cine) { W.cine.t -= dt; if (W.cine.t <= 0) W.cine = null; }
    if (W.p.wantAmmo && !W.ab.reload && W.p.ammo === 0 && W.p.reserve > 0) { W.p.wantAmmo = false; W.p.reloadT = 1.1; Snd.play('reload'); note('Slow reload. You will fix that next'); }
    acc += dt; while (acc >= DT) { W.step(DT); acc -= DT; } stats().time += screen === 'play' ? dt : 0;
    const S = W.S(); if (W.fixed && S.tip && screen === 'play') { tipT += dt; if (tipT > 7) { tipT = -6; const s = S.tip(); if (s) note(s); } }
  }
}
function frame(now) {
  const dt = Math.min(0.05, (now - last) / 1000 || 0); last = now; if (api.pause) return requestAnimationFrame(frame);
  tick(dt); draw(dt); requestAnimationFrame(frame);
}
function draw(dt, snap) { camera(dt, snap); W.draw(dt); V.frame(dt, W.S().z, snap); overlay(); V.draw(); }

V.init($('view'), save.gfx); V.sky(); V.base = new Set(V.scene.children);
world(); W.cur = 1; W.S().show('bad'); W.p.x = 5.4; W.p.y = 0; W.p.ground = {}; W.p.face = -1; W.p.turn = Math.PI + 0.42; menu(); camera(0); V.frame(0, 0, true);
const api = window.__game = { W, V, tick, draw, begin, openPanel, build, closePanel, target, save, get screen() { return screen; }, get panel() { return panel; }, stats, pause: false, hud };
requestAnimationFrame(frame);
})();
