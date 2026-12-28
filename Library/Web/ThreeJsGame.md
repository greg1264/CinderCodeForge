# JavaScript: three.js side scroller game (index.html + modules)
tags: javascript, js, three.js, threejs, 3d, game, side scroller, platformer, melee, module, importmap, webgl, keyboard, mouse, enemy, level, html
about: A small complete three.js game in four files: page with HUD, input, player, main loop with enemies, levels, win, lose and restart. Copy its structure.
status: run in Chromium with three.js 0.160.0, no errors
---
- The importmap stands before the module script. three.js comes from a CDN with a fixed version.
- `player.js`: the constructor makes `this.group` FIRST, then calls `reset()`, which uses it.
- `main.js` holds the state (`play`, `won`, `lost`) and one loop. Things that end are removed from the scene AND from their list.
- The time step is capped at 0.05 s. Keys are cleared on `blur`.
- For more levels add lines to `LEVELS`; for more enemy kinds add lines to `KINDS`.

```html
<!-- index.html -->
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Forge Runner</title>
  <style>
    html, body { margin: 0; height: 100%; overflow: hidden; background: #10131a; font-family: system-ui, sans-serif; color: #fff; }
    canvas { display: block; }
    #hud { position: fixed; left: 16px; top: 12px; pointer-events: none; text-shadow: 0 1px 3px #000; }
    #bar { width: 200px; height: 12px; margin-top: 6px; background: #0008; }
    #hp { height: 100%; background: #3ecf6e; }
    #msg { position: fixed; inset: 35% 0 auto; text-align: center; font-size: 34px; pointer-events: none; text-shadow: 0 2px 6px #000; white-space: pre-line; }
    #help { position: fixed; bottom: 10px; width: 100%; text-align: center; font-size: 13px; opacity: .75; pointer-events: none; }
  </style>
  <script type="importmap">
    { "imports": { "three": "https://cdn.jsdelivr.net/npm/three@0.160.0/build/three.module.js" } }
  </script>
</head>
<body>
  <div id="hud"><div id="level"></div><div id="bar"><div id="hp"></div></div></div>
  <div id="msg"></div>
  <div id="help">A / D or arrows: move &middot; Space: jump &middot; Left click: light hit &middot; Right click: heavy hit</div>
  <script type="module" src="./js/main.js"></script>
</body>
</html>
```

```js
// js/input.js
const JUMP = ["Space", "KeyW", "ArrowUp"];

export class Input {
  constructor(target) {
    this.down = new Set();       // held now
    this.jump = false;           // pressed since the last frame
    this.light = false;
    this.heavy = false;
    addEventListener("keydown", (e) => {
      if (e.code === "Space" || e.code.startsWith("Arrow")) e.preventDefault();
      if (!e.repeat && JUMP.includes(e.code)) this.jump = true;
      this.down.add(e.code);
    });
    addEventListener("keyup", (e) => this.down.delete(e.code));
    addEventListener("blur", () => this.down.clear());       // the key up is lost when the window loses the focus
    target.addEventListener("mousedown", (e) => {
      if (e.button === 0) this.light = true;
      if (e.button === 2) this.heavy = true;
    });
    addEventListener("contextmenu", (e) => e.preventDefault());
  }

  get dir() {
    const right = this.down.has("KeyD") || this.down.has("ArrowRight");
    const left = this.down.has("KeyA") || this.down.has("ArrowLeft");
    return (right ? 1 : 0) - (left ? 1 : 0);
  }

  endFrame() {
    this.jump = this.light = this.heavy = false;
  }
}
```

```js
// js/player.js
import * as THREE from "three";

export const HITS = {
  light: { time: 0.28, from: 0.06, to: 0.18, damage: 12, range: 1.7 },
  heavy: { time: 0.6, from: 0.25, to: 0.42, damage: 32, range: 2.3 },
};

export class Player {
  constructor() {
    // make everything first, then reset(): it uses the group
    this.group = new THREE.Group();
    const body = new THREE.Mesh(new THREE.BoxGeometry(0.7, 1.2, 0.5), new THREE.MeshStandardMaterial({ color: 0x3b6fd4 }));
    body.position.y = 0.6;
    const head = new THREE.Mesh(new THREE.BoxGeometry(0.45, 0.45, 0.45), new THREE.MeshStandardMaterial({ color: 0xf1c27d }));
    head.position.y = 1.45;
    this.arm = new THREE.Group();                            // turns at the shoulder
    this.arm.position.set(0.3, 1.05, 0.3);
    const sword = new THREE.Mesh(new THREE.BoxGeometry(0.1, 1.2, 0.1), new THREE.MeshStandardMaterial({ color: 0xd5d8dc }));
    sword.position.y = 0.6;
    this.arm.add(sword);
    this.group.add(body, head, this.arm);
    this.maxHp = 100;
    this.reset();
  }

  reset() {
    this.x = 2; this.y = 0; this.vy = 0;
    this.face = 1;
    this.ground = true;
    this.hp = this.maxHp;
    this.safe = 0;                                           // seconds nothing can hurt him
    this.hit = null;                                         // { kind, t, done: Set of enemies }
    this.group.visible = true;
  }

  update(dt, input, level) {
    const dir = input.dir;
    if (dir) this.face = dir;
    if (this.hit) {
      this.hit.t += dt;
      if (this.hit.t >= HITS[this.hit.kind].time) this.hit = null;
    } else if (input.light || input.heavy) {
      this.hit = { kind: input.light ? "light" : "heavy", t: 0, done: new Set() };
    }

    if (input.jump && this.ground) this.vy = 11;
    const before = this.y;
    this.x = THREE.MathUtils.clamp(this.x + dir * (this.hit ? 2.5 : 6.5) * dt, 0.5, level.length);
    this.vy -= 28 * dt;
    this.y += this.vy * dt;
    this.ground = false;
    if (this.y <= 0) this.land(0);
    else if (this.vy <= 0) {
      for (const [px, top, width] of level.platforms)        // from above only
        if (Math.abs(this.x - px) < width / 2 + 0.3 && before >= top && this.y <= top) this.land(top);
    }

    this.safe = Math.max(0, this.safe - dt);
    this.group.position.set(this.x, this.y, 0);
    this.group.rotation.y = this.face > 0 ? 0 : Math.PI;
    this.group.visible = Math.floor(this.safe * 14) % 2 === 0;
    const swing = this.hit ? this.hit.t / HITS[this.hit.kind].time : 0;
    this.arm.rotation.z = 0.5 - Math.sin(swing * Math.PI) * 2;
  }

  land(y) {
    this.y = y; this.vy = 0; this.ground = true;
  }

  /** Can the running hit reach this enemy now? Each enemy only once per hit. */
  reaches(enemy) {
    if (!this.hit || this.hit.done.has(enemy)) return 0;
    const h = HITS[this.hit.kind], dx = (enemy.x - this.x) * this.face;
    if (this.hit.t < h.from || this.hit.t > h.to || dx < -0.3 || dx > h.range || Math.abs(enemy.y - this.y) > 1.5) return 0;
    this.hit.done.add(enemy);
    return h.damage;
  }

  hurt(damage) {
    if (this.safe > 0) return;
    this.hp = Math.max(0, this.hp - damage);
    this.safe = 0.9;
  }
}
```

```js
// js/main.js
import * as THREE from "three";
import { Input } from "./input.js";
import { Player } from "./player.js";

const KINDS = {
  grunt: { hp: 30, speed: 1.6, damage: 10, size: 1, color: 0xc0453b },
  brute: { hp: 90, speed: 0.9, damage: 25, size: 1.6, color: 0x7a3bb0 },
};
const LEVELS = [
  { name: "Level 1 - Yard", length: 30, sky: 0x9fd8ef, platforms: [[10, 2, 3], [16, 3.4, 3]], enemies: [[9, "grunt"], [18, "grunt"], [26, "grunt"]] },
  { name: "Level 2 - Forge", length: 38, sky: 0x40262a, platforms: [[9, 2, 3], [22, 2.4, 4]], enemies: [[10, "grunt"], [18, "grunt"], [27, "brute"], [34, "grunt"]] },
];

const $ = (id) => document.getElementById(id);
const renderer = new THREE.WebGLRenderer({ antialias: true });
document.body.append(renderer.domElement);
const scene = new THREE.Scene();
const camera = new THREE.PerspectiveCamera(45, 1, 0.1, 100);
const sun = new THREE.DirectionalLight(0xffffff, 2);
sun.position.set(4, 10, 8);
scene.add(sun, new THREE.HemisphereLight(0xffffff, 0x445566, 1.4));

const input = new Input(renderer.domElement);
const player = new Player();
scene.add(player.group);

let state = "play", number = 0, level = null, enemies = [], world = null;

function box(w, h, d, color) {
  return new THREE.Mesh(new THREE.BoxGeometry(w, h, d), new THREE.MeshStandardMaterial({ color }));
}

function remove(thing) {                                     // out of the scene and out of the graphics memory
  scene.remove(thing);
  thing.traverse((o) => { if (o.isMesh) { o.geometry.dispose(); o.material.dispose(); } });
}

function load(n) {
  if (world) remove(world);
  enemies.forEach((e) => remove(e.mesh));
  number = n;
  level = LEVELS[n];
  scene.background = new THREE.Color(level.sky);
  world = new THREE.Group();
  const ground = box(level.length + 20, 1, 6, 0x57705a);
  ground.position.set(level.length / 2, -0.5, 0);
  world.add(ground);
  for (const [x, top, width] of level.platforms) {
    const p = box(width, 0.3, 2, 0x8d6e63);
    p.position.set(x, top - 0.15, 0);
    world.add(p);
  }
  scene.add(world);
  enemies = level.enemies.map(([x, kind]) => {
    const k = KINDS[kind], mesh = box(0.8 * k.size, 1.2 * k.size, 0.6, k.color);
    scene.add(mesh);
    return { x, y: 0, kind: k, hp: k.hp, stun: 0, mesh };
  });
  const hp = player.hp;
  player.reset();
  if (n > 0) player.hp = Math.min(player.maxHp, hp + 30);
  $("level").textContent = level.name;
  $("msg").textContent = "";
  state = "play";
}

function updateEnemies(dt) {
  for (const e of enemies) {
    const dx = player.x - e.x, near = Math.abs(dx);
    e.stun = Math.max(0, e.stun - dt);
    if (e.stun === 0 && near < 9 && near > 0.6) e.x += Math.sign(dx) * e.kind.speed * dt;
    if (e.stun === 0 && near < 0.8 && Math.abs(player.y - e.y) < 1) player.hurt(e.kind.damage);
    const damage = player.reaches(e);
    if (damage) {
      e.hp -= damage;
      e.stun = 0.35;
      e.x += player.face * 0.6;
    }
    e.mesh.position.set(e.x, e.y + 0.6 * e.kind.size, 0);
    e.mesh.material.emissive.setHex(e.stun > 0 ? 0x662222 : 0);
  }
  enemies.filter((e) => e.hp <= 0).forEach((e) => remove(e.mesh));
  enemies = enemies.filter((e) => e.hp > 0);
}

function update(dt) {
  if (state === "play") {
    player.update(dt, input, level);
    updateEnemies(dt);
    $("hp").style.width = (100 * player.hp) / player.maxHp + "%";
    if (player.hp <= 0) end("lost", "You fell.\nClick to try this level again");
    else if (enemies.length === 0) end("won", number + 1 < LEVELS.length ? "Level done!\nClick for the next one" : "You won the game!\nClick to play again");
  } else if (input.light) {
    if (state === "lost") { player.hp = player.maxHp; load(number); }
    else load((number + 1) % LEVELS.length);
  }
  input.endFrame();
}

function end(how, text) {
  state = how;
  $("msg").textContent = text;
}

function resize() {
  renderer.setSize(innerWidth, innerHeight);
  renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
  camera.aspect = innerWidth / innerHeight;
  camera.updateProjectionMatrix();
}
addEventListener("resize", resize);
resize();

let last = performance.now();
function frame(now) {
  const dt = Math.min(0.05, (now - last) / 1000);            // a slow frame must not throw things through walls
  last = now;
  update(dt);
  camera.position.set(player.x + 2, 3.2 + player.y * 0.3, 12);
  camera.lookAt(player.x + 2, 1.8 + player.y * 0.3, 0);
  renderer.render(scene, camera);
  requestAnimationFrame(frame);
}
load(0);
requestAnimationFrame(frame);
```
