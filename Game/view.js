// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// Everything you SEE in "Broken Build": renderer, materials, models, backdrops, particles, camera. No game rules here.
(function (root) {
'use strict';
const T = THREE;
const rnd = (() => { let s = 7; const f = (a = 1, b) => { s = (s * 16807) % 2147483647; const r = s / 2147483647; return b === undefined ? r * a : a + r * (b - a); }; f.seed = v => { s = v * 7919 + 13; }; return f; })();

// wall = the metal, back = backdrop metal, fog = far colour, key = main light, glow = accent
const LOOK = [
  { wall: 0x5b6b80, back: 0x2b3646, fog: 0x141d2a, key: 0xffd9b0, sky: 0x7f9cc4, gnd: 0x2a2320, glow: 0xff8a2a, power: 2.4 },
  { wall: 0x4e7472, back: 0x20393b, fog: 0x0c2226, key: 0xffe6c4, sky: 0x6fc0b8, gnd: 0x14201f, glow: 0x35e0c2, power: 2.3 },
  { wall: 0x75564a, back: 0x3a2722, fog: 0x2a120a, key: 0xffc089, sky: 0xc07a50, gnd: 0x5a1c08, glow: 0xff5a1a, power: 2.3 },
  { wall: 0x77765a, back: 0x35362b, fog: 0x1b1c13, key: 0xfff0c8, sky: 0xb9b48a, gnd: 0x25231a, glow: 0xffcf3f, power: 2.5 },
  { wall: 0x5d6b94, back: 0x222a48, fog: 0x1a2142, key: 0xcfdcff, sky: 0x7d92d8, gnd: 0x2a2f4a, glow: 0x8fb4ff, power: 2.2 },
  { wall: 0x75505a, back: 0x331a22, fog: 0x260b13, key: 0xffd0c4, sky: 0xc05a6c, gnd: 0x3a0c12, glow: 0xff3d55, power: 2.4 },
];

let renderer, scene, camera, composer, bloom, key, hemi, lamps = [], lampPool = [], time = { value: 0 }, mats = {}, quality = 'high', canvas;
const updaters = [];
const V = { LOOK, rnd, time, updaters };

function canvasTex(w, h, draw, srgb = true) { const c = document.createElement('canvas'); c.width = w; c.height = h; draw(c.getContext('2d'), w, h); const t = new T.CanvasTexture(c); if (srgb) t.colorSpace = T.SRGBColorSpace; t.anisotropy = 8; return t; }
function panelTex(rough) {
  rnd.seed(3);
  const t = canvasTex(512, 512, (g, w) => {
    g.fillStyle = rough ? '#8c8c8c' : '#c9c9c9'; g.fillRect(0, 0, w, w);
    for (let i = 0; i < 2600; i++) { const v = rough ? 90 + rnd(120) : 160 + rnd(80); g.fillStyle = `rgba(${v},${v},${v},.10)`; g.fillRect(rnd(w), rnd(w), 2 + rnd(26), 1 + rnd(2)); }
    const cells = [[0, 0, 256, 256], [256, 0, 256, 128], [256, 128, 256, 128], [0, 256, 128, 256], [128, 256, 384, 256]];
    for (const [x, y, cw, ch] of cells) {
      const v = rough ? 130 + rnd(50) : 185 + rnd(45); g.fillStyle = `rgba(${v},${v},${v},.45)`; g.fillRect(x, y, cw, ch);
      g.strokeStyle = rough ? '#e8e8e8' : '#5a5a5a'; g.lineWidth = 5; g.strokeRect(x, y, cw, ch);
      g.strokeStyle = rough ? '#777' : '#ececec'; g.lineWidth = 1.5; g.strokeRect(x + 5, y + 5, cw - 10, ch - 10);
      g.fillStyle = rough ? '#555' : '#6d6d6d'; for (const [a, b] of [[16, 16], [cw - 16, 16], [16, ch - 16], [cw - 16, ch - 16]]) { g.beginPath(); g.arc(x + a, y + b, 4, 0, 7); g.fill(); }
    }
    for (let i = 0; i < 26; i++) { const x = rnd(w), y = rnd(w), l = 20 + rnd(90), gr = g.createLinearGradient(x, y, x, y + l); gr.addColorStop(0, rough ? 'rgba(255,255,255,.25)' : 'rgba(60,45,35,.28)'); gr.addColorStop(1, 'rgba(0,0,0,0)'); g.fillStyle = gr; g.fillRect(x, y, 2 + rnd(8), l); }
  }, !rough);
  t.wrapS = t.wrapT = T.RepeatWrapping; return t;
}
const std = (color, o = {}) => new T.MeshStandardMaterial(Object.assign({ color, metalness: 0.55, roughness: 0.5 }, o));
const glow = (color, k = 2.2) => new T.MeshBasicMaterial({ color: new T.Color(color).multiplyScalar(k) });

const NOISE = `float h(vec2 p){return fract(sin(dot(p,vec2(41.3,289.1)))*43758.5453);} float n(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+vec2(1,1)),f.x),f.y);} float fbm(vec2 p){float a=.5,s=0.;for(int i=0;i<4;i++){s+=a*n(p);p=p*2.03+7.1;a*=.5;}return s;}`;
function lavaMat() {
  return new T.ShaderMaterial({ uniforms: { t: time }, vertexShader: 'varying vec3 w; void main(){vec4 p=modelMatrix*vec4(position,1.);w=p.xyz;gl_Position=projectionMatrix*viewMatrix*p;}',
    fragmentShader: NOISE + 'uniform float t; varying vec3 w; void main(){vec2 p=vec2(w.x*.55,w.z*.55+w.y*.5); float a=fbm(p+vec2(t*.10,t*.05)+fbm(p*1.7-t*.08)); float c=smoothstep(.36,.72,a); vec3 col=mix(vec3(.16,.02,.01),vec3(1.5,.34,.04),c); col=mix(col,vec3(3.2,1.5,.35),smoothstep(.66,.92,a)); gl_FragColor=vec4(col,1.);}' });
}
function fallMat() {   // molten metal falling at the back of the smithy
  return new T.ShaderMaterial({ uniforms: { t: time }, side: T.DoubleSide, vertexShader: 'varying vec2 u; void main(){u=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',
    fragmentShader: NOISE + 'uniform float t; varying vec2 u; void main(){float a=fbm(vec2(u.x*5.,u.y*7.+t*1.5)); float e=smoothstep(0.,.18,u.x)*smoothstep(1.,.82,u.x); vec3 c=mix(vec3(.7,.1,.01),vec3(2.6,1.0,.2),smoothstep(.3,.75,a)); if(e*(.55+a)<.3)discard; gl_FragColor=vec4(c*(.26+.34*e),1.);}' });
}
function jetMat(color, dens = 1) {
  return new T.ShaderMaterial({ uniforms: { t: time, c: { value: new T.Color(color) }, a: { value: 1 }, d: { value: dens } }, transparent: true, depthWrite: false, side: T.DoubleSide, blending: T.AdditiveBlending,
    vertexShader: 'varying vec2 u; void main(){u=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',
    fragmentShader: NOISE + 'uniform float t,a,d; uniform vec3 c; varying vec2 u; void main(){float x=abs(u.x-.5)*2.; float f=fbm(vec2(u.x*4.,u.y*3.-t*5.)); float e=smoothstep(1.,.15,x+f*.45-.1)*smoothstep(1.,.55,u.y+f*.25)*smoothstep(0.,.05,u.y); gl_FragColor=vec4(c*(.6+f*1.3)*d,e*a*.8);}' });
}

/** What the metal mirrors: a dim hall, a row of ceiling lamps, a soft light in front, one warm and one cool window. Only used for reflections. */
function shine() {
  const s = new T.Scene(); s.add(new T.Mesh(new T.SphereGeometry(20, 48, 32), new T.ShaderMaterial({ side: T.BackSide, vertexShader: 'varying vec3 d; void main(){d=normalize(position);gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',
    fragmentShader: `varying vec3 d; float pane(float v,float c,float w){return smoothstep(w,w*.6,abs(v-c));}
      void main(){ vec3 n=normalize(d); float a=atan(n.x,n.z); vec3 c=mix(vec3(.16,.13,.11),vec3(.62,.66,.74),smoothstep(-.5,.8,n.y));
        if(n.y>.25){ vec2 p=n.xz/n.y; c+=vec3(9.,8.6,8.)*pane(p.y,.35,.28)*pane(fract(p.x*.6+.5),.5,.34)*step(abs(p.x),2.6); }
        c+=vec3(7.,4.6,2.6)*pane(a,-1.15,.34)*pane(n.y,.22,.3); c+=vec3(2.4,3.4,5.)*pane(a,1.5,.26)*pane(n.y,.18,.34); c+=vec3(2.1,1.95,1.8)*pane(a,0.,.95)*pane(n.y,.12,.62); gl_FragColor=vec4(c,1.); }` })));
  return s;
}

V.init = (cv, q) => {
  canvas = cv; quality = q || 'high';
  renderer = new T.WebGLRenderer({ canvas, antialias: false, powerPreference: 'high-performance' });
  renderer.toneMapping = T.ACESFilmicToneMapping; renderer.toneMappingExposure = 1.12;
  renderer.shadowMap.enabled = true; renderer.shadowMap.type = T.PCFShadowMap;
  scene = new T.Scene(); scene.background = new T.Color(LOOK[0].fog); scene.fog = new T.Fog(LOOK[0].fog, 20, 64);
  const pm = new T.PMREMGenerator(renderer); scene.environment = pm.fromScene(shine(), 0.03).texture; scene.environmentIntensity = 0.32;
  camera = new T.PerspectiveCamera(38, 16 / 9, 0.5, 170);
  hemi = new T.HemisphereLight(0x8899bb, 0x222222, 1.0); scene.add(hemi);
  key = new T.DirectionalLight(0xffffff, 2.4); key.castShadow = true; key.shadow.mapSize.set(2048, 2048);
  Object.assign(key.shadow.camera, { left: -18, right: 18, top: 14, bottom: -14, near: 1, far: 60 }); key.shadow.bias = -0.0006; key.shadow.normalBias = 0.03; scene.add(key, key.target);
  for (let i = 0; i < 5; i++) { const l = new T.PointLight(0xffffff, 0, 13, 1.7); scene.add(l); lampPool.push(l); }
  const map = panelTex(false), rough = panelTex(true);
  mats.wall = std(0xffffff, { vertexColors: true, map, roughnessMap: rough, roughness: 0.95, metalness: 0.45, bumpMap: map, bumpScale: 1.4 });
  mats.back = std(0xffffff, { vertexColors: true, map, roughness: 0.85, metalness: 0.3 });
  mats.glow = new T.MeshBasicMaterial({ vertexColors: true });
  mats.lava = lavaMat(); mats.fall = fallMat();
  mats.hero = std(0x343b47, { metalness: 0.7, roughness: 0.35 }); mats.hero2 = std(0xd9dde2, { metalness: 0.35, roughness: 0.4 }); mats.joint = std(0x15181d, { roughness: 0.7 });
  mats.ember = glow(0xff7a1c, 2.6); mats.eye = glow(0xfff0d0, 2.0); mats.red = glow(0xff2a2a, 2.4); mats.green = glow(0x43f08a, 1.9); mats.white = glow(0xffffff, 2.6); mats.blue = glow(0x59b7ff, 2.2); mats.off = std(0x1c2027, { roughness: 0.8 });
  mats.bad = std(0x6b2f2f, { metalness: 0.6, roughness: 0.42 }); mats.bad2 = std(0x2a2023, { metalness: 0.7, roughness: 0.4 }); mats.steel = std(0x9aa4b0, { metalness: 0.85, roughness: 0.28 }); mats.brass = std(0xc58a35, { metalness: 0.85, roughness: 0.3 }); mats.wood = std(0x8a5a30, { metalness: 0.05, roughness: 0.8, map }); mats.yellow = std(0xe0a21c, { metalness: 0.4, roughness: 0.45 }); mats.crack = std(0x8d8378, { metalness: 0.05, roughness: 0.95, map: crackTex() });
  V.mats = mats; V.scene = scene; V.camera = camera; V.renderer = renderer;
  mats.screens = { bad: screenMat('bad'), idle: screenMat('idle'), ok: screenMat('ok') };
  mats.hazard = std(0xffffff, { map: stripeTex(), metalness: 0.3, roughness: 0.6 });
  V.sparks = makeSparks(1800);
  buildPost(); V.resize(); addEventListener('resize', V.resize);
};
function crackTex() {
  rnd.seed(11);
  const t = canvasTex(256, 256, (g, w) => { g.fillStyle = '#d8cfc4'; g.fillRect(0, 0, w, w); g.strokeStyle = '#7b7067'; g.lineWidth = 3; for (let y = 0; y < 8; y++) for (let x = 0; x < 5; x++) g.strokeRect(x * 64 - (y % 2) * 32, y * 32, 64, 32); g.strokeStyle = '#1a1512'; for (let i = 0; i < 9; i++) { let x = 128 + rnd(-20, 20), y = 128 + rnd(-20, 20), a = i * 0.7 + rnd(.5); g.lineWidth = 5; g.beginPath(); g.moveTo(x, y); for (let k = 0; k < 7; k++) { x += Math.cos(a) * 20 + rnd(-9, 9); y += Math.sin(a) * 20 + rnd(-9, 9); g.lineTo(x, y); } g.stroke(); } });
  t.wrapS = t.wrapT = T.RepeatWrapping; return t;
}
function stripeTex() { const t = canvasTex(128, 128, (g, w) => { g.fillStyle = '#e0a21c'; g.fillRect(0, 0, w, w); g.fillStyle = '#17181b'; for (let i = -1; i < 3; i++) { g.beginPath(); g.moveTo(i * 64, 128); g.lineTo(i * 64 + 32, 128); g.lineTo(i * 64 + 160, 0); g.lineTo(i * 64 + 128, 0); g.fill(); } }); t.wrapS = t.wrapT = T.RepeatWrapping; return t; }
function screenMat(kind) {
  const col = { bad: '#ff5147', idle: '#5b6675', ok: '#5cf0a0' }[kind]; rnd.seed(5);
  const tex = canvasTex(256, 192, (g, w, h) => { g.fillStyle = kind === 'bad' ? '#2a0b0a' : kind === 'ok' ? '#06251a' : '#10151d'; g.fillRect(0, 0, w, h); g.fillStyle = col; for (let i = 0; i < 9; i++) { const ind = [0, 0, 1, 2, 2, 1, 1, 0, 0][i] * 22; g.globalAlpha = 0.85; g.fillRect(18 + ind, 18 + i * 18, 40 + rnd(110), 7); } g.globalAlpha = 1; if (kind === 'bad') { g.fillRect(150, 100, 80, 70); g.fillStyle = '#2a0b0a'; g.fillRect(184, 110, 12, 34); g.fillRect(184, 150, 12, 11); } if (kind === 'ok') { g.strokeStyle = col; g.lineWidth = 16; g.beginPath(); g.moveTo(150, 125); g.lineTo(180, 155); g.lineTo(232, 92); g.stroke(); } });
  return new T.MeshBasicMaterial({ map: tex, color: new T.Color(1.5, 1.5, 1.5) });
}
function buildPost() {
  if (quality === 'low') { composer = null; return; }
  composer = new T.EffectComposer(renderer); composer.renderTarget1.samples = composer.renderTarget2.samples = 4;
  composer.addPass(new T.RenderPass(scene, camera)); bloom = new T.UnrealBloomPass(new T.Vector2(640, 360), 0.42, 0.55, 1.0); composer.addPass(bloom); composer.addPass(new T.OutputPass());
}
V.setQuality = q => { quality = q; key.shadow.mapSize.set(q === 'low' ? 1024 : 2048, q === 'low' ? 1024 : 2048); if (key.shadow.map) { key.shadow.map.dispose(); key.shadow.map = null; } buildPost(); V.resize(); };
V.resize = () => { const w = innerWidth, h = innerHeight; renderer.setPixelRatio(quality === 'low' ? 1 : Math.min(devicePixelRatio, 1.5)); renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); if (composer) { composer.setPixelRatio(renderer.getPixelRatio()); composer.setSize(w, h); } };
V.draw = () => composer ? composer.render() : renderer.render(scene, camera);

// ---- boxes: collected per section, merged to a few meshes
function box(w, h, d, uv = 0.25) {
  const g = new T.BoxGeometry(w, h, d), p = g.attributes.uv, s = [[d, h], [d, h], [w, d], [w, d], [w, h], [w, h]];
  for (let f = 0; f < 6; f++) for (let i = 0; i < 4; i++) p.setXY(f * 4 + i, p.getX(f * 4 + i) * s[f][0] * uv, p.getY(f * 4 + i) * s[f][1] * uv); return g;
}
V.box = box;
class Batch {
  constructor(zone) { this.zone = zone; this.by = {}; this.o = new T.Group(); scene.add(this.o); }
  add(mat, geo, x, y, z, color, k = 1, rot) {
    if (rot) { if (rot[0]) geo.rotateX(rot[0]); if (rot[1]) geo.rotateY(rot[1]); if (rot[2]) geo.rotateZ(rot[2]); }
    geo.translate(x, y, z); if (geo.index) { const g2 = geo.toNonIndexed(); geo.dispose(); geo = g2; }
    const c = new T.Color(color).multiplyScalar(k), n = geo.attributes.position.count, a = new Float32Array(n * 3); for (let i = 0; i < n; i++) { a[i * 3] = c.r; a[i * 3 + 1] = c.g; a[i * 3 + 2] = c.b; }
    geo.setAttribute('color', new T.BufferAttribute(a, 3)); (this.by[mat] = this.by[mat] || []).push(geo);
  }
  box(mat, x0, x1, y0, y1, z0, z1, color, k) { this.add(mat, box(x1 - x0, y1 - y0, z1 - z0), (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2, color, k); }
  cyl(mat, r, h, x, y, z, color, k, rot, seg = 14, r2) { this.add(mat, new T.CylinderGeometry(r2 === undefined ? r : r2, r, h, seg), x, y, z, color, k, rot); }
  mesh(m) { this.o.add(m); return m; }
  done() { for (const [m, l] of Object.entries(this.by)) { const g = T.mergeGeometries(l, false); l.forEach(x => x.dispose()); const me = new T.Mesh(g, mats[m]); me.receiveShadow = m !== 'glow'; me.castShadow = m === 'wall'; this.o.add(me); } this.by = {}; }
}
V.Batch = Batch;
V.lamp = (x, y, z, color, power = 26, live) => { const l = { x, y, z, color: new T.Color(color), power, on: 1, live }; lamps.push(l); return l; };
V.clear = () => { lamps.length = 0; updaters.length = 0; };

// ---- walkable pieces
V.floor = (b, z, x0, x1, y, depth = 12, o = {}) => {
  const L = LOOK[z]; b.box('wall', x0, x1, y - depth, y, -3, 2.2, L.wall, 0.78); b.box('wall', x0 - 0.03, x1 + 0.03, y - 0.28, y + 0.001, -3.05, 2.3, L.wall, 1.22);
  if (!o.plain) b.box('glow', x0 + 0.1, x1 - 0.1, y - 0.2, y - 0.13, 2.3, 2.33, L.glow, 0.95);
  for (let x = Math.ceil(x0 / 4) * 4; x < x1 - 0.6; x += 4) if (x > x0 + 0.6) b.box('wall', x - 0.22, x + 0.22, y - depth, y - 0.28, 2.2, 2.42, L.wall, 0.55);
};
V.block = (b, z, x0, x1, y0, y1, k = 0.95) => { const L = LOOK[z]; b.box('wall', x0, x1, y0, y1, -3, 1.9, L.wall, k); b.box('glow', x0 + 0.06, x1 - 0.06, y1 - 0.14, y1 - 0.08, 1.9, 1.93, L.glow, 0.7); };
V.ledge = (b, z, x0, x1, y) => { const L = LOOK[z]; b.box('wall', x0, x1, y - 0.3, y, -2.2, 1.7, L.wall, 1.2); b.box('glow', x0 + 0.05, x1 - 0.05, y - 0.2, y - 0.13, 1.7, 1.73, L.glow, 0.9); for (const x of [x0 + 0.3, x1 - 0.3]) b.box('wall', x - 0.08, x + 0.08, y - 0.3 - (0.9), y - 0.3, -2.2, -1.9, L.wall, 0.6); };
V.lava = (b, x0, x1, y) => { const m = new T.Mesh(new T.PlaneGeometry(x1 - x0, 6.4), mats.lava); m.rotation.x = -Math.PI / 2; m.position.set((x0 + x1) / 2, y, -0.4); b.mesh(m); const f = new T.Mesh(new T.PlaneGeometry(x1 - x0, 6), mats.lava); f.position.set((x0 + x1) / 2, y - 3, 2.75); b.mesh(f); for (let x = x0 + 2; x < x1; x += 6) V.lamp(x, y + 0.8, 0.6, 0xff5a18, 24); };

// ---- backdrops, one per zone
V.backdrop = (b, z, x0, x1, y) => {
  const L = LOOK[z], w = x1 - x0; rnd.seed(Math.round(x0) + 5);
  const spin = (o, s) => updaters.push({ x: o.position.x, f: dt => { o.rotation.z += s * dt; } });
  if (z !== 4) { b.box('back', x0, x1, y - 14, y + 15, -9.5, -9, L.back, 0.8); for (let x = Math.ceil(x0 / 6) * 6; x < x1; x += 6) b.box('back', x - 0.5, x + 0.5, y - 14, y + 15, -9, -7.8, L.back, 1.25); }
  if (z === 0) {
    for (let x = Math.ceil(x0 / 6) * 6 + 1; x < x1 - 4; x += 6) { b.box('back', x, x + 3.6, y, y + 5.2, -8.8, -7, L.back, 0.7); for (let r = 0; r < 8; r++) for (let c = 0; c < 5; c++) if (rnd() < 0.55) b.box('glow', x + 0.35 + c * 0.6, x + 0.62 + c * 0.6, y + 0.5 + r * 0.56, y + 0.58 + r * 0.56, -7, -6.97, rnd() < 0.7 ? 0xff9a3a : 0x58c8ff, 0.4 + rnd(1.1)); }
    for (const [yy, r] of [[7.2, 0.42], [8.4, 0.25]]) b.cyl('back', r, w, x0 + w / 2, y + yy, -7.3, L.back, 1.9, [0, 0, Math.PI / 2]);
    for (let x = x0 + 5; x < x1; x += 9) { b.box('back', x - 0.9, x + 0.9, y + 8.7, y + 8.95, -3.4, -2.2, L.back, 1.6); b.box('glow', x - 0.75, x + 0.75, y + 8.62, y + 8.7, -3.2, -2.4, 0xffd8a8, 2.2); V.lamp(x, y + 6.8, -1.8, 0xffb877, 30); }
  } else if (z === 1) {
    for (let x = Math.ceil(x0 / 6) * 6 + 3; x < x1; x += 6) { for (let i = 0; i < 7; i++) { const y0 = y - 10 + i * 3.6; b.add('back', box(0.22, 5.1, 0.22), x, y0 + 1.8, -7.6, L.back, 1.8, [0, 0, 0.78 * (i % 2 ? 1 : -1)]); } b.box('back', x - 2, x - 1.75, y - 14, y + 15, -7.7, -7.4, L.back, 1.7); b.box('back', x + 1.75, x + 2, y - 14, y + 15, -7.7, -7.4, L.back, 1.7); }
    for (let x = x0 + 6; x < x1 - 2; x += 14) { const g = new T.Group(); for (let i = 0; i < 5; i++) { const m = new T.Mesh(box(0.7, 2.3, 0.08), mats.hero); m.position.set(Math.sin(i * 1.257) * 1.3, Math.cos(i * 1.257) * 1.3, 0); m.rotation.set(0.35, 0, -i * 1.257); g.add(m); } g.position.set(x, y + 5.6, -7.1); b.mesh(g); spin(g, 0.9); const ring = new T.Mesh(new T.TorusGeometry(2.75, 0.18, 8, 40), mats.steel); ring.position.set(x, y + 5.6, -7.0); b.mesh(ring); V.lamp(x, y + 5, -5.6, 0x35e0c2, 30); }
    for (let x = x0 + 2; x < x1; x += 5 + rnd(4)) { b.cyl('back', 0.05, 16, x, y + 9 + rnd(3), -5.4, 0x0b1012, 1); }
    for (let x = x0 + 3; x < x1; x += 10) { b.box('glow', x - 0.05, x + 0.05, y + 2.4, y + 4.6, -7.4, -7.35, 0x35e0c2, 1.4); V.lamp(x, y + 4.6, -1.4, 0xbffff0, 16); }
  } else if (z === 2) {
    for (let x = x0 + 5; x < x1 - 1; x += 13) { const f = new T.Mesh(new T.PlaneGeometry(2.6, 26), mats.fall); f.position.set(x, y + 1, -7.65); b.mesh(f); b.box('back', x - 1.9, x + 1.9, y + 9.2, y + 10, -9, -7.1, L.back, 1.5); V.lamp(x, y + 3, -6.6, 0xff6a20, 60); }
    for (let x = x0 + 11; x < x1; x += 13) { const g = gear(2.3, 14); g.position.set(x, y + 5.5, -7.35); b.mesh(g); spin(g, 0.35); const g2 = gear(1.4, 9); g2.position.set(x + 3.35, y + 3.9, -7.25); b.mesh(g2); spin(g2, -0.55); }
    for (let x = x0 + 3; x < x1; x += 7) { const l = 3 + rnd(3); b.cyl('back', 0.06, l, x, y + 12 - l / 2 - 1, -4.6, 0x0c0908, 1); b.add('back', new T.TorusGeometry(0.3, 0.07, 6, 12, 4.6), x, y + 10.7 - l, -4.6, L.back, 1.6); }
    b.box('back', x0, x1, y - 14, y - 2.2, -9, -3.4, L.back, 0.8);
  } else if (z === 3) {
    for (let x = x0 + 6; x < x1 - 2; x += 11) { for (const [r, c, k] of [[2.1, 0xd8cfae, 0.42], [1.55, 0x9a2f22, 0.6], [1.0, 0xd8cfae, 0.42], [0.45, 0x9a2f22, 0.8]]) b.add('back', new T.CylinderGeometry(r, r, 0.1, 40), x, y + 4.6, -7.7 + (2.2 - r) * 0.12, c, k * 2, [Math.PI / 2, 0, 0]); }
    for (let x = x0 + 1; x < x1; x += 5.5) { b.box('back', x - 0.9, x + 0.9, y + 8.7, y + 8.95, -3.4, -2.2, L.back, 1.6); b.box('glow', x - 0.75, x + 0.75, y + 8.62, y + 8.7, -3.2, -2.4, 0xfff0c0, 2.0); if (rnd() < 0.7) V.lamp(x, y + 6.6, -1.8, 0xffe4a0, 26); }
    for (let x = x0 + 1; x < x1 - 3; x += 6 + rnd(3)) for (let i = 0; i < 5; i++) b.add('back', new T.CapsuleGeometry(0.28, 0.7, 4, 8), x + (i % 3) * 0.95 + (i > 2 ? 0.45 : 0), y + 0.3 + (i > 2 ? 0.5 : 0), -5.6, 0x8c7a50, 0.7, [0, 0, Math.PI / 2]);
  } else if (z === 4) {
    b.box('back', x0, x1, y - 14, y - 0.4, -26, -3.05, 0xaab8dc, 0.55);           // snow field
    for (let i = 0; i < w / 2.4; i++) { const x = x0 + rnd(w), zz = -6 - rnd(16), s = 0.8 + rnd(0.9); for (let k = 0; k < 3; k++) b.add('back', new T.ConeGeometry((1.5 - k * 0.38) * s, 1.9 * s, 8), x, y + (0.9 + k * 1.15) * s, zz, k === 2 ? 0x8fa6d8 : 0x2c3f5e, 0.95); b.cyl('back', 0.16 * s, 0.9 * s, x, y, zz, 0x30242a, 1); }
    for (let x = x0; x < x1; x += 17) { const h = 9 + rnd(8); b.box('back', x, x + 7, y - 2, y + h, -34, -28, 0x161c38, 1); b.cyl('back', 0.9, h + 9, x + 9.5, y + (h + 5) / 2, -31, 0x161c38, 1.1, null, 12, 0.6); for (let r = 0; r < h / 2 - 1; r++) for (let c = 0; c < 4; c++) if (rnd() < 0.4) b.box('glow', x + 0.8 + c * 1.6, x + 1.6 + c * 1.6, y + 1.5 + r * 1.9, y + 2.4 + r * 1.9, -28, -27.95, 0xffb45a, 0.8 + rnd(0.6)); }
    for (let x = x0 + 4; x < x1; x += 11) { b.cyl('back', 0.09, 6.4, x, y + 3.2, -3.4, 0x2a3252, 1); b.box('back', x - 0.1, x + 1.3, y + 6.3, y + 6.42, -3.5, -3.3, 0x2a3252, 1); b.add('glow', new T.SphereGeometry(0.22, 12, 8), x + 1.2, y + 6.1, -3.4, 0xffc878, 2.4); V.lamp(x + 1.2, y + 5.6, -2.0, 0xffbe70, 38); }
  } else {
    for (let x = x0 + 8; x < x1; x += 22) { for (let i = 0; i < 3; i++) { const r = new T.Mesh(new T.TorusGeometry(5.4 - i * 1.3, 0.22, 8, 60, 5.2), i === 1 ? mats.red : mats.steel); r.position.set(x, y + 5.5, -7.5 + i * 0.3); b.mesh(r); spin(r, [0.2, -0.45, 0.7][i]); } V.lamp(x, y + 5, -5.6, 0xff3a50, 70); }
    for (let x = x0 + 2; x < x1; x += 7) { b.box('glow', x - 0.06, x + 0.06, y - 1, y + 13, -7.75, -7.7, 0xff3d55, 1.5); V.lamp(x, y + 5.5, -1.2, 0xffc2b0, 20); }
  }
};
function gear(r, n) { const g = new T.Group(), p = [new T.CylinderGeometry(r, r, 0.5, 32).toNonIndexed()]; p[0].rotateX(Math.PI / 2); for (let i = 0; i < n; i++) { const t = new T.BoxGeometry(r * 0.24, r * 0.3, 0.5).toNonIndexed(); t.translate(0, r + r * 0.12, 0); t.rotateZ(i / n * Math.PI * 2); p.push(t); } g.add(new T.Mesh(T.mergeGeometries(p), mats.brass)); const h = new T.Mesh(new T.CylinderGeometry(r * 0.35, r * 0.35, 0.7, 20), mats.joint); h.rotation.x = Math.PI / 2; g.add(h); return g; }
V.gear = gear;

// sky of the yard: moon + stars, follows the camera
V.sky = () => { const g = new T.Group(), n = 500, p = new Float32Array(n * 3); rnd.seed(21); for (let i = 0; i < n; i++) { p[i * 3] = rnd(-90, 90); p[i * 3 + 1] = rnd(2, 62); p[i * 3 + 2] = -74; } const bg = new T.BufferGeometry(); bg.setAttribute('position', new T.BufferAttribute(p, 3)); g.add(new T.Points(bg, new T.PointsMaterial({ color: 0xdfe8ff, size: 1.8, sizeAttenuation: false, fog: false, transparent: true, opacity: 0.8 }))); const m = new T.Mesh(new T.CircleGeometry(4.6, 48), new T.MeshBasicMaterial({ color: new T.Color(1.25, 1.28, 1.4), fog: false })); m.position.set(24, 24, -72); g.add(m); g.visible = false; scene.add(g); V.skyG = g; };

// ---- particles: one buffer for all sparks, smoke, snow
function makeSparks(max) {
  const pos = new Float32Array(max * 3), col = new Float32Array(max * 4), size = new Float32Array(max), st = Array.from({ length: max }, () => ({ l: 0 })); let next = 0;
  const g = new T.BufferGeometry(); g.setAttribute('position', new T.BufferAttribute(pos, 3)); g.setAttribute('color', new T.BufferAttribute(col, 4)); g.setAttribute('size', new T.BufferAttribute(size, 1));
  const m = new T.ShaderMaterial({ transparent: true, depthWrite: false, blending: T.AdditiveBlending, vertexShader: 'attribute vec4 color; attribute float size; varying vec4 c; void main(){c=color; vec4 p=modelViewMatrix*vec4(position,1.); gl_PointSize=size*620./-p.z; gl_Position=projectionMatrix*p;}', fragmentShader: 'varying vec4 c; void main(){float d=length(gl_PointCoord-.5)*2.; float a=smoothstep(1.,.0,d); gl_FragColor=vec4(c.rgb,c.a*a);}' });
  const pts = new T.Points(g, m); pts.frustumCulled = false; scene.add(pts); const c = new T.Color();
  const one = (x, y, z, vx, vy, vz, color, life, sz, grav = 0, drag = 0, k = 2.2) => { const i = next; next = (next + 1) % max; c.set(color).multiplyScalar(k); Object.assign(st[i], { l: life, m: life, vx, vy, vz, g: grav, d: drag }); pos[i * 3] = x; pos[i * 3 + 1] = y; pos[i * 3 + 2] = z; col[i * 4] = c.r; col[i * 4 + 1] = c.g; col[i * 4 + 2] = c.b; size[i] = sz; };
  return { one,
    burst(x, y, color, n = 14, sp = 5, o = {}) { for (let i = 0; i < n; i++) { const a = o.dir !== undefined ? o.dir + (Math.random() - 0.5) * (o.spread || 1) : Math.random() * 6.283, s = sp * (0.35 + Math.random() * 0.9); one(x, y, (o.z || 0) + (Math.random() - 0.5) * 0.4, Math.cos(a) * s, Math.sin(a) * s, (Math.random() - 0.5) * s * 0.8, color, (o.life || 0.5) * (0.5 + Math.random()), (o.size || 0.09) * (0.6 + Math.random() * 0.8), o.g === undefined ? -12 : o.g, o.drag || 0.5, o.k); } },
    step(dt) { for (let i = 0; i < max; i++) { const s = st[i]; if (s.l <= 0) { col[i * 4 + 3] = 0; continue; } s.l -= dt; const f = Math.exp(-s.d * dt); s.vx *= f; s.vy = s.vy * f + s.g * dt; s.vz *= f; pos[i * 3] += s.vx * dt; pos[i * 3 + 1] += s.vy * dt; pos[i * 3 + 2] += s.vz * dt; col[i * 4 + 3] = Math.max(0, Math.min(1, s.l / s.m * 1.6)); } g.attributes.position.needsUpdate = g.attributes.color.needsUpdate = g.attributes.size.needsUpdate = true; } };
}

// ---- models. All face +x.
const M = (geo, mat, x = 0, y = 0, z = 0, parent) => { const m = new T.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; m.receiveShadow = true; if (parent) parent.add(m); return m; };
const R = (w, h, d, r = 0.08) => new T.RoundedBoxGeometry(w, h, d, 3, Math.min(r, w / 2, h / 2, d / 2));
const cyl = (r, h, s = 16, r2) => new T.CylinderGeometry(r2 === undefined ? r : r2, r, h, s);
const group = p => { const g = new T.Group(); if (p) p.add(g); return g; };
V.M = M; V.R = R; V.cyl = cyl;
V.add = o => { scene.add(o); return o; };
V.model = {
  hero() {
    const g = group(), b = group(g); g.b = b;
    M(R(0.5, 0.56, 0.52, 0.16), mats.hero, 0, 0.72, 0, b); M(R(0.42, 0.2, 0.44, 0.08), mats.joint, 0, 0.44, 0, b);
    const core = M(cyl(0.13, 0.06, 20), mats.ember, 0.25, 0.75, 0, b); core.rotation.z = Math.PI / 2; const cr = M(new T.TorusGeometry(0.15, 0.03, 8, 24), mats.steel, 0.25, 0.75, 0, b); cr.rotation.y = Math.PI / 2;
    const h = group(b); h.position.y = 1.03; g.h = h; M(R(0.58, 0.44, 0.6, 0.17), mats.hero2, 0, 0.2, 0, h); M(R(0.14, 0.24, 0.5, 0.07), mats.joint, 0.25, 0.2, 0, h);
    g.eyes = [-0.11, 0.11].map(z => M(R(0.05, 0.13, 0.08, 0.02), mats.eye, 0.32, 0.21, z, h));
    for (const z of [-0.31, 0.31]) { const e = M(cyl(0.09, 0.05, 14), mats.ember, -0.02, 0.2, z, h); e.rotation.x = Math.PI / 2; }
    g.flame = M(new T.ConeGeometry(0.1, 0.3, 10), mats.ember, -0.06, 0.55, 0, h); g.flame.castShadow = false;
    g.legs = [-0.14, 0.14].map(z => { const l = group(b); l.position.set(0, 0.42, z); M(R(0.13, 0.3, 0.13, 0.05), mats.joint, 0, -0.14, 0, l); M(R(0.28, 0.15, 0.19, 0.06), mats.hero2, 0.05, -0.34, 0, l); return l; });
    g.arms = [-0.34, 0.34].map(z => { const a = group(b); a.position.set(0, 0.88, z); M(R(0.14, 0.16, 0.14, 0.06), mats.hero2, 0, 0, 0, a); M(R(0.11, 0.3, 0.11, 0.04), mats.joint, 0, -0.18, 0, a); M(R(0.16, 0.16, 0.16, 0.06), mats.hero, 0, -0.38, 0, a); return a; });
    const ham = group(g.arms[1]); ham.position.y = -0.38; const st = M(cyl(0.035, 0.8, 8), mats.wood, 0.3, 0, 0, ham); st.rotation.z = Math.PI / 2; M(R(0.26, 0.5, 0.26, 0.04), mats.steel, 0.68, 0, 0, ham); M(R(0.1, 0.52, 0.28, 0.02), mats.ember, 0.68, 0, 0, ham); ham.visible = false; g.ham = ham;
    const gun = group(g.arms[0]); gun.position.y = -0.4; M(R(0.46, 0.13, 0.1, 0.03), mats.steel, 0.2, 0.06, 0, gun); M(R(0.1, 0.2, 0.09, 0.02), mats.joint, 0.02, -0.06, 0, gun); M(R(0.2, 0.05, 0.11, 0.01), mats.ember, 0.22, 0.06, 0, gun); gun.visible = false; g.gun = gun;
    return V.add(g);
  },
  terminal() { const g = group(); M(R(0.7, 0.12, 0.7, 0.04), mats.hero, 0, 0.06, 0, g); M(R(0.2, 0.9, 0.26, 0.04), mats.steel, 0, 0.55, 0, g); const s = group(g); s.position.set(0, 1.3, 0); s.rotation.set(-0.12, -0.12, 0); M(R(1.24, 0.92, 0.14, 0.05), mats.hero, 0, 0, 0, s); g.scr = M(new T.PlaneGeometry(1.1, 0.78), mats.screens.idle, 0, 0, 0.08, s); g.scr.castShadow = false; g.bulb = M(new T.SphereGeometry(0.08, 12, 8), mats.off, 0, 0.56, 0, s); g.position.z = -1.15; return V.add(g); },
  door(h, z) { const g = group(); const L = LOOK[z]; const m = std(L.wall, { metalness: 0.6, roughness: 0.4 }); M(box(0.5, h, 4.6), m, 0, h / 2, -0.4, g); M(box(0.56, 0.35, 4.62), mats.hazard, 0, 0.2, -0.4, g); M(box(0.56, 0.2, 4.62), mats.hazard, 0, h - 0.12, -0.4, g); g.lights = [M(R(0.6, 0.12, 0.5, 0.03), mats.red, 0, Math.min(h * 0.62, 2.1), 1.5, g)]; return V.add(g); },
  plank(w) { const g = group(); M(R(w - 0.06, 0.24, 3.4, 0.04), mats.steel, 0, -0.12, 0, g); M(R(w - 0.3, 0.05, 3.42, 0.02), mats.ember, 0, -0.16, 0, g); return V.add(g); },
  platform(w) { const g = group(); M(R(w, 0.3, 3.2, 0.08), mats.yellow, 0, -0.15, 0, g); M(R(w - 0.4, 0.14, 2.8, 0.05), mats.joint, 0, -0.36, 0, g); for (const s of [-1, 1]) M(cyl(0.16, 0.2, 14), mats.blue, s * (w / 2 - 0.45), -0.5, 0.6, g); return V.add(g); },
  tile(w) { const g = group(); M(R(w - 0.05, 0.35, 3.6, 0.05), mats.hazard, 0, -0.18, 0, g); return V.add(g); },
  crate(s) { const g = group(); M(R(s, s, s, 0.06), mats.wood, 0, s / 2, 0, g); for (const z of [-1, 1]) for (const [w, h, x, y] of [[s, 0.14, 0, 0.09], [s, 0.14, 0, s - 0.09], [0.14, s, -s / 2 + 0.07, s / 2], [0.14, s, s / 2 - 0.07, s / 2]]) M(R(w + 0.03, h, 0.06, 0.02), mats.steel, x, y, z * s / 2, g); return V.add(g); },
  key() { const g = group(); M(new T.TorusGeometry(0.2, 0.06, 10, 24), mats.ember, 0, 0.25, 0, g); M(R(0.09, 0.5, 0.09, 0.02), mats.ember, 0, -0.18, 0, g); M(R(0.2, 0.08, 0.09, 0.02), mats.ember, 0.1, -0.36, 0, g); M(R(0.16, 0.08, 0.09, 0.02), mats.ember, 0.08, -0.2, 0, g); return V.add(g); },
  crusher(w, h) { const g = group(); M(R(w, h, 2.6, 0.08), mats.steel, 0, h / 2, 0, g); M(box(w + 0.04, 0.3, 2.64), mats.hazard, 0, 0.16, 0, g); M(cyl(0.28, 12, 14), mats.joint, 0, h + 6, 0, g); return V.add(g); },
  ladder(h) { const g = group(); for (const x of [-0.34, 0.34]) M(cyl(0.05, h, 8), mats.steel, x, h / 2, 0, g); for (let y = 0.25; y < h; y += 0.42) { const r = M(cyl(0.035, 0.68, 6), mats.brass, 0, y, 0, g); r.rotation.z = Math.PI / 2; } g.position.z = -0.75; return V.add(g); },
  jet(w, h, color, side) { const g = group(), mt = jetMat(color, color === 0xdfe9f2 ? 0.34 : 1.5); g.mat = mt; for (const r of [0, 1.05, -1.05]) { const m = new T.Mesh(new T.PlaneGeometry(w * 1.7, h), mt); m.position.y = h / 2; m.rotation.y = r; g.add(m); } M(cyl(w * 0.42, 0.22, 16), mats.joint, 0, 0.08, 0, g); if (side) g.rotation.z = Math.PI / 2; return V.add(g); },
  lever() { const g = group(); M(R(0.6, 0.5, 0.6, 0.06), mats.hero, 0, 0.25, 0, g); const a = group(g); a.position.y = 0.45; M(cyl(0.05, 1.0, 8), mats.steel, 0, 0.5, 0, a); M(new T.SphereGeometry(0.15, 14, 10), mats.red, 0, 1.0, 0, a); a.rotation.z = 0.7; g.arm = a; return V.add(g); },
  wall(w, h) { const g = group(); const n = Math.ceil(h / 1); g.parts = []; for (let i = 0; i < n; i++) { const m = M(box(w, h / n - 0.03, 4.2, 0.5), mats.crack, 0, (i + 0.5) * h / n, -0.4, g); g.parts.push(m); } return V.add(g); },
  bell() { const g = group(); M(cyl(0.05, 3, 8), mats.joint, 0, 2.2, 0, g); M(cyl(0.62, 0.9, 24, 0.3), mats.brass, 0, 0.3, 0, g); M(new T.TorusGeometry(0.62, 0.07, 8, 28), mats.brass, 0, -0.14, 0, g).rotation.x = Math.PI / 2; M(new T.SphereGeometry(0.15, 12, 8), mats.steel, 0, -0.2, 0, g); g.dots = [-0.3, 0, 0.3].map(x => M(new T.SphereGeometry(0.08, 10, 8), mats.off, x, 1.2, 0.35, g)); return V.add(g); },
  scuttler() { const g = group(), b = group(g); g.b = b; const d = M(new T.SphereGeometry(0.46, 20, 12, 0, 6.3, 0, 1.6), mats.bad, 0, 0.3, 0, b); d.scale.y = 0.85; M(cyl(0.47, 0.12, 20), mats.bad2, 0, 0.28, 0, b); M(new T.SphereGeometry(0.12, 12, 8), mats.red, 0.36, 0.42, 0, b); g.legs = []; for (let i = 0; i < 6; i++) { const l = group(g); l.position.set(-0.3 + (i % 3) * 0.3, 0.28, i < 3 ? -0.3 : 0.3); M(R(0.07, 0.34, 0.07, 0.02), mats.bad2, 0, -0.12, (i < 3 ? -1 : 1) * 0.12, l); g.legs.push(l); } return V.add(g); },
  guard() { const g = group(), b = group(g); g.b = b; M(R(0.62, 0.9, 0.8, 0.14), mats.bad, 0, 1.25, 0, b); M(R(0.44, 0.38, 0.44, 0.12), mats.bad2, 0, 1.92, 0, b); M(R(0.05, 0.08, 0.3, 0.02), mats.red, 0.22, 1.94, 0, b); M(R(0.1, 0.5, 0.4, 0.04), mats.ember, -0.33, 1.3, 0, b); g.legs = [-0.22, 0.22].map(z => { const l = group(b); l.position.set(0, 0.82, z); M(R(0.24, 0.8, 0.24, 0.06), mats.bad2, 0, -0.38, 0, l); return l; }); const s = group(b); s.position.set(0.55, 1.15, 0); M(R(0.12, 1.9, 1.3, 0.05), mats.steel, 0, 0, 0, s); M(R(0.14, 1.5, 0.14, 0.02), mats.blue, 0.02, 0, 0, s); g.shield = s; return V.add(g); },
  brute() { const g = group(), b = group(g); g.b = b; M(R(1.4, 1.1, 1.3, 0.28), mats.bad, -0.1, 0.95, 0, b); M(R(0.9, 0.5, 1.0, 0.16), mats.bad2, -0.2, 1.5, 0, b); const r = M(R(0.35, 0.95, 1.15, 0.1), mats.steel, 0.78, 0.8, 0, b); r.rotation.z = -0.12; for (const z of [-0.25, 0.25]) M(new T.SphereGeometry(0.1, 10, 8), mats.red, 0.6, 1.38, z, b); for (const z of [-0.3, 0.3]) { const c = M(cyl(0.12, 0.5, 10, 0.09), mats.joint, -0.7, 1.7, z, b); c.rotation.z = 0.4; } g.legs = []; for (const x of [-0.45, 0.35]) for (const z of [-0.45, 0.45]) { const l = group(g); l.position.set(x, 0.5, z); M(R(0.3, 0.5, 0.3, 0.08), mats.bad2, 0, -0.24, 0, l); g.legs.push(l); } return V.add(g); },
  turret() { const g = group(); M(cyl(0.5, 0.3, 20), mats.steel, 0, 0.1, 0, g); const h = group(g); h.position.y = -0.3; M(new T.SphereGeometry(0.44, 20, 14), mats.hero, 0, 0, 0, h); for (const z of [-0.14, 0.14]) { const c = M(cyl(0.07, 0.9, 10), mats.steel, 0.55, 0, z, h); c.rotation.z = Math.PI / 2; } g.eye = M(new T.SphereGeometry(0.13, 12, 8), mats.red, 0.36, 0.2, 0, h); g.head = h; return V.add(g); },
  drone(w, carrier) { const g = group(), b = group(g); g.b = b; M(R(w, 0.26, 1.5, 0.12), carrier ? mats.yellow : mats.bad2, 0, -0.13, 0, b); M(new T.SphereGeometry(0.34, 18, 12), carrier ? mats.hero : mats.bad, 0, -0.34, 0, b); g.eye = M(new T.SphereGeometry(0.12, 12, 8), carrier ? mats.blue : mats.red, 0.28, -0.36, 0.12, b); g.rot = []; for (const x of [-1, 1]) for (const z of [-1, 1]) { const r = M(cyl(0.34, 0.03, 18), mats.steel, x * (w / 2 - 0.05), -0.02, z * 0.95, b); g.rot.push(r); } return V.add(g); },
  target() { const g = group(); for (const [r, m, z] of [[0.5, mats.hero2, 0], [0.36, mats.red, 0.03], [0.2, mats.hero2, 0.06], [0.09, mats.red, 0.09]]) { const d = M(cyl(r, 0.08, 28), m, 0, 0, z, g); d.rotation.x = Math.PI / 2; } return V.add(g); },
  cell() { const g = group(); M(cyl(0.7, 0.25, 24), mats.steel, 0, -1.0, 0, g); M(cyl(0.7, 0.25, 24), mats.steel, 0, 1.0, 0, g); g.core = M(cyl(0.42, 1.8, 24), new T.MeshBasicMaterial({ color: 0x223344 }), 0, 0, 0, g); for (let i = 0; i < 4; i++) M(cyl(0.05, 1.9, 8), mats.brass, Math.cos(i * 1.57 + 0.78) * 0.6, 0, Math.sin(i * 1.57 + 0.78) * 0.6, g); M(R(0.9, 0.9, 0.9, 0.05), mats.hero, 0, -1.5, 0, g); return V.add(g); },
  scanner() { const g = group(); M(R(0.5, 0.7, 0.9, 0.1), mats.hero, 0.1, 0, 0, g); const e = M(new T.SphereGeometry(0.24, 18, 12), mats.red, -0.2, 0, 0, g); g.eye = e; g.beam = new T.Mesh(new T.BoxGeometry(1, 0.05, 0.05), glow(0xff2a2a, 2.6)); V.add(g.beam); g.beam.visible = false; return V.add(g); },
  pistol() { const g = group(); M(R(0.7, 0.2, 0.15, 0.04), mats.steel, 0, 0, 0, g); M(R(0.16, 0.34, 0.14, 0.03), mats.joint, -0.24, -0.22, 0, g); M(R(0.36, 0.06, 0.17, 0.02), mats.ember, 0.06, 0.02, 0, g); return V.add(g); },
  hammer() { const g = group(); M(cyl(0.05, 1.0, 8), mats.wood, 0, 0, 0, g); M(R(0.6, 0.32, 0.32, 0.04), mats.steel, 0, 0.5, 0, g); M(R(0.62, 0.1, 0.34, 0.02), mats.ember, 0, 0.5, 0, g); g.rotation.z = -0.4; return V.add(g); },
  ammo() { const g = group(); M(R(0.7, 0.4, 0.45, 0.05), mats.yellow, 0, 0.2, 0, g); M(R(0.72, 0.08, 0.47, 0.02), mats.joint, 0, 0.3, 0, g); for (const x of [-0.2, 0, 0.2]) M(cyl(0.05, 0.24, 8), mats.brass, x, 0.5, 0, g); return V.add(g); },
  repair() { const g = group(); M(cyl(0.6, 0.2, 24), mats.hero, 0, 0.1, 0, g); M(cyl(0.12, 1.6, 12), mats.steel, 0, 0.9, 0, g); for (const [w, h] of [[0.7, 0.2], [0.2, 0.7]]) M(R(w, h, 0.2, 0.04), mats.green, 0, 2.0, 0, g); g.position.z = -1.3; return V.add(g); },
  boss() {
    const g = group(), b = group(g); g.b = b; M(new T.IcosahedronGeometry(1.35, 1), mats.bad2, 0, 0, 0, b); g.coreMat = glow(0xff3048, 2); g.core = M(new T.SphereGeometry(0.72, 24, 18), g.coreMat, -0.85, 0, 0.25, b);
    g.rings = [1.95, 2.35].map((r, i) => { const q = group(b); M(new T.TorusGeometry(r, 0.13, 10, 48, 5.4), i ? mats.steel : mats.brass, 0, 0, 0, q); for (let k = 0; k < 4; k++) { const s = M(R(0.5, 0.3, 0.6, 0.06), mats.bad, Math.cos(k * 1.35) * r, Math.sin(k * 1.35) * r, 0, q); s.rotation.z = k * 1.35; } return q; });
    for (const s of [-1, 1]) { const a = M(R(0.5, 1.5, 0.6, 0.14), mats.bad, 0.2, s * 1.55, 0, b); a.rotation.z = s * 0.3; }
    g.shield = new T.Mesh(new T.SphereGeometry(2.75, 36, 24), new T.ShaderMaterial({ transparent: true, depthWrite: false, blending: T.AdditiveBlending, uniforms: { t: time, a: { value: 1 } }, vertexShader: 'varying vec3 n,v; void main(){vec4 p=modelViewMatrix*vec4(position,1.); n=normalize(normalMatrix*normal); v=normalize(-p.xyz); gl_Position=projectionMatrix*p;}', fragmentShader: 'uniform float t,a; varying vec3 n,v; void main(){float f=pow(1.-abs(dot(n,v)),2.2); gl_FragColor=vec4(vec3(.25,.65,1.6)*(f*1.6+.1),a*(.35+f)*.9);}' })); g.add(g.shield); return V.add(g);
  },
  heart() { const g = group(); M(cyl(3.4, 1.0, 40, 2.8), mats.hero, 0, 0.5, 0, g); M(cyl(2.4, 0.6, 40), mats.steel, 0, 7.6, 0, g); g.mat = new T.MeshBasicMaterial({ color: 0x1a1210 }); g.core = M(cyl(1.5, 6.4, 36), g.mat, 0, 4.2, 0, g); g.core.castShadow = false; g.rings = [2.0, 3.9, 5.8].map(y => { const r = M(new T.TorusGeometry(2.1, 0.16, 10, 48), mats.brass, 0, y, 0, g); r.rotation.x = Math.PI / 2; return r; }); g.position.z = -4.6; return V.add(g); },
};
V.bullet = color => { const m = new T.Mesh(new T.CapsuleGeometry(0.06, 0.4, 4, 8).rotateZ(Math.PI / 2), glow(color, 3)); m.visible = false; return V.add(m); };
V.orb = color => { const m = new T.Mesh(new T.SphereGeometry(0.24, 16, 12), glow(color, 2.6)); return V.add(m); };
V.rain = (x0, x1, y0, h, color) => { const n = Math.round((x1 - x0) * 9), m = new T.InstancedMesh(new T.BoxGeometry(0.035, 0.55, 0.035), glow(color, 1.5), n), o = new T.Object3D(), d = Array.from({ length: n }, () => [x0 + Math.random() * (x1 - x0), Math.random() * h, (Math.random() - 0.5) * 3.4, 12 + Math.random() * 5]); m.frustumCulled = false; V.add(m);
  updaters.push({ x: (x0 + x1) / 2, f: dt => { d.forEach((q, i) => { q[1] -= q[3] * dt; if (q[1] < 0.2) { if (Math.random() < 0.12) V.sparks.burst(q[0], y0 + 0.05, color, 2, 2, { life: 0.2, z: q[2] }); q[1] = h - Math.random() * 0.5; } o.position.set(q[0], y0 + q[1], q[2]); o.updateMatrix(); m.setMatrixAt(i, o.matrix); }); m.instanceMatrix.needsUpdate = true; } }); };
V.wave = () => { const g = new T.Group(), mt = jetMat(0xff6a3a, 1.6); for (const z of [-0.8, 0, 0.8]) { const m = new T.Mesh(new T.PlaneGeometry(1.5, 1.3), mt); m.position.set(0, 0.65, z); g.add(m); } return V.add(g); };
V.wires = (b, x0, x1, y) => { for (const z of [-1.2, 0, 1.2]) b.cyl('back', 0.05, x1 - x0, (x0 + x1) / 2, y, z, 0x222831, 1, [0, 0, Math.PI / 2], 6); for (const x of [x0, x1]) b.box('wall', x - 0.15, x + 0.15, y - 0.3, y + 4, -1.6, 1.6, 0x444c58, 1); const mt = new T.LineBasicMaterial({ color: new T.Color(0.7, 1.5, 3.2) }), n = Math.round((x1 - x0) * 3), geo = new T.BufferGeometry(); geo.setAttribute('position', new T.BufferAttribute(new Float32Array((n + 1) * 3), 3)); const l = new T.Line(geo, mt); l.frustumCulled = false; b.mesh(l); let c = 0; updaters.push({ x: (x0 + x1) / 2, f: dt => { c -= dt; if (c > 0) return; c = 0.05; const p = geo.attributes.position; for (let i = 0; i <= n; i++) p.setXYZ(i, x0 + (x1 - x0) * i / n, y - 0.05 + (Math.random() - 0.5) * 0.45, (Math.random() - 0.5) * 0.4); p.needsUpdate = true; } }); V.lamp((x0 + x1) / 2, y - 0.6, 0.5, 0x5aa8ff, 26); };

// ---- camera and light each frame
const cur = { zone: -1, fog: new T.Color(LOOK[0].fog), key: new T.Color(LOOK[0].key), sky: new T.Color(LOOK[0].sky), gnd: new T.Color(LOOK[0].gnd), p: 2.4 }, tc = new T.Color();
const cam = V.cam = { x: 0, y: 3, d: 19, tx: 0, ty: 3, td: 19, shake: 0, ox: 0, tox: 0 };
V.frame = (dt, zone, snap) => {
  time.value += dt; const k = snap ? 1 : 1 - Math.exp(-dt * 5), L = LOOK[zone], q = snap ? 1 : 1 - Math.exp(-dt * 1.6);
  cam.x += (cam.tx - cam.x) * k; cam.y += (cam.ty - cam.y) * k; cam.d += (cam.td - cam.d) * (snap ? 1 : 1 - Math.exp(-dt * 3)); cam.ox += (cam.tox - cam.ox) * (snap ? 1 : 1 - Math.exp(-dt * 6)); cam.shake = Math.max(0, cam.shake - dt * 1.8);
  const s = cam.shake * cam.shake * 0.5, sx = (Math.random() - 0.5) * s, sy = (Math.random() - 0.5) * s;
  const half = Math.tan(camera.fov * Math.PI / 360) * cam.d * camera.aspect;
  const px = cam.x + cam.ox * half;                                   // ox: moves the picture left when the code panel is open
  camera.position.set(px + sx, cam.y + 1.9 + sy, cam.d); camera.lookAt(px + sx, cam.y + sy * 0.5, 0);
  cur.fog.lerp(tc.set(L.fog), q); cur.key.lerp(tc.set(L.key), q); cur.sky.lerp(tc.set(L.sky), q); cur.gnd.lerp(tc.set(L.gnd), q); cur.p += (L.power - cur.p) * q;
  scene.background.copy(cur.fog); scene.fog.color.copy(cur.fog); scene.fog.near = cam.d + 4; scene.fog.far = cam.d + (zone === 4 ? 62 : 44); hemi.color.copy(cur.sky); hemi.groundColor.copy(cur.gnd); hemi.intensity = 1.15; key.color.copy(cur.key); key.intensity = cur.p;
  const gx = Math.round(cam.x), gy = Math.round(cam.y); key.position.set(gx - 7, gy + 17, 13); key.target.position.set(gx + 1, gy, -1);
  const near = lamps.filter(l => Math.abs(l.x - cam.x) < 24 && Math.abs(l.y - cam.y) < 16 && l.on > 0).sort((a, b) => Math.hypot(a.x - cam.x, a.y - cam.y) - Math.hypot(b.x - cam.x, b.y - cam.y));
  lampPool.forEach((p, i) => { const l = near[i]; if (!l) { p.intensity = 0; return; } p.position.set(l.x, l.y, l.z); p.color.copy(l.color); p.intensity = l.power * l.on; });
  for (const u of updaters) if (Math.abs(u.x - cam.x) < 34) u.f(dt);
  if (V.skyG) { V.skyG.visible = zone === 4; V.skyG.position.set(cam.x, cam.y - 6, 0); }
  if (zone === 4 && dt > 0) for (let i = 0; i < 2; i++) if (Math.random() < 0.8) V.sparks.one(cam.x + (Math.random() - 0.5) * 34, cam.y + 10, 3 - Math.random() * 16, -0.8 + Math.random() * 0.5, -1.6 - Math.random(), 0, 0xe8f0ff, 9, 0.07, 0, 0, 0.9);
  if (zone !== 4 && dt > 0 && Math.random() < (zone === 2 ? 0.35 : zone === 5 ? 0.2 : 0.06)) V.sparks.one(cam.x + (Math.random() - 0.5) * 30, cam.y - 5, -2 - Math.random() * 5, (Math.random() - 0.5) * 0.6, 1 + Math.random() * 1.5, 0, L.glow, 5, 0.06, 0, 0, 1.6);
  V.sparks.step(dt);
};
const v3 = new T.Vector3();
V.toScreen = (x, y, z = 0) => { v3.set(x, y, z).project(camera); return [(v3.x + 1) / 2 * innerWidth, (1 - v3.y) / 2 * innerHeight]; };
V.toWorld = (sx, sy) => { v3.set(sx / innerWidth * 2 - 1, 1 - sy / innerHeight * 2, 0.5).unproject(camera).sub(camera.position); const t = -camera.position.z / v3.z; return [camera.position.x + v3.x * t, camera.position.y + v3.y * t]; };
root.View = V;
})(window);
