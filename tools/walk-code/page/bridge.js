// The rope bridge walked in the browser on the game's own rule (#203): RopeBridge, turned from its C# by bridge.mjs, with one walker, a friend who can make it swing, and the pool under the missing planks. Arrows or a thumb's drag walk and lean; F the friend; space a leap.
const { sin, cos, max, min, hypot, PI } = Math;
const view = document.getElementById('view'), said = document.getElementById('said'), pen = view.getContext('2d');
const A = Vector3$.make_Single_Single_Single(0, 24, 0), B = Vector3$.make_Single_Single_Single(27, 23.4, 0);
const bridge = RopeBridge$.make(A, B, 7), Every = RopeBridge$.PlankEvery, Half = RopeBridge$.HalfWide, Rail = RopeBridge$.RailWide, High = RopeBridge$.RailHigh;
const place = (along, side, up) => bridge.Place_Single_Single_Single(along, side, up);
const keys = new Set(), me = { along: 1.2, side: 0, high: 0, rise: 0, falls: null }, friend = { on: false, along: 0, side: 0, leaning: 0 };
let was = performance.now(), clock = 0, drag = null, laughs = 0, landed = 0;

addEventListener('keydown', (e) => { keys.add(e.key); if (e.key === 'f') asked(); if (e.key === ' ') leap(); });
addEventListener('keyup', (e) => keys.delete(e.key));
view.addEventListener('pointerdown', (e) => { drag = { x: e.clientX, y: e.clientY, dx: 0, dy: 0 }; });
view.addEventListener('pointermove', (e) => { if (drag) { drag.dx = (e.clientX - drag.x) / 70; drag.dy = (drag.y - e.clientY) / 70; } });
addEventListener('pointerup', () => { drag = null; });
document.getElementById('friend').onclick = asked;
document.getElementById('leap').onclick = leap;
function asked() { friend.on = !friend.on; friend.along = bridge.length * 0.62; }
function leap() { if (!me.falls && me.high === 0) me.rise = 4; }

function step(dt) {
  clock += dt;
  const held = (a, b) => (keys.has(b) ? 1 : 0) - (keys.has(a) ? 1 : 0), clip = (v) => max(-1, min(1, v));
  const ahead = clip(held('ArrowDown', 'ArrowUp') + (drag?.dy ?? 0)), aside = clip(held('ArrowLeft', 'ArrowRight') + (drag?.dx ?? 0));
  if (me.falls) {
    me.falls.t += dt;
    me.falls.y = max(0, me.falls.from - 4.905 * me.falls.t ** 2);
    if (me.falls.y === 0 && !me.falls.wet) { me.falls.wet = me.falls.t; laughs++; }
    if (me.falls.wet && me.falls.t > me.falls.wet + 2.6) { me.falls = null; me.along = 1.2; me.side = 0; }
  } else {
    const before = me.side;
    me.along = max(0.2, min(bridge.length - 0.2, me.along + ahead * dt * 1.5));
    me.side = bridge.KeptBetweenTheRopes(me.side + aside * dt * 0.8);
    me.sideways = dt ? (me.side - before) / dt : 0;
    me.rise -= 9.81 * dt;
    me.high += me.rise * dt;
    if (me.high <= 0) { if (me.rise < -2) landed = 0.1; me.high = 0; me.rise = 0; }
    if (me.high === 0 && !bridge.Holds(me.along, me.side)) me.falls = { t: 0, from: place(me.along, me.side, 0).y, y: 0, wet: 0 };
  }
  const loads = [], load = (o) => Object.assign(BridgeLoad$.fresh(), o);
  if (!me.falls && me.high < 0.35) loads.push(load({ along: me.along, side: me.side, sideways: me.sideways, lands: landed > 0 }));
  landed = max(0, landed - dt);
  if (friend.on) {
    const side = 0.36 * sin(2.35 * clock);
    loads.push(load({ along: friend.along, side, sideways: 0.85 * cos(2.35 * clock), lands: false }));
    friend.side = side;
  }
  bridge.Until(clock, loads, 6);
}

function draw() {
  const w = (view.width = view.clientWidth * devicePixelRatio), h = (view.height = view.clientHeight * devicePixelRatio), wide = h * 0.95;
  const on = place(me.along, me.side, 0), eye = me.falls ? { x: on.x, y: max(me.falls.y, 0) + (me.falls.wet ? 0.25 : 1.6), z: on.z } : { x: on.x, y: on.y + 1.62 + me.high, z: on.z };
  const down = me.falls ? (me.falls.wet ? -0.35 : 1.1) : 0.42, c = cos(down), s = sin(down);
  const seen = (x, y, z) => { const ax = x - eye.x, ay = y - eye.y, far = ax * c - ay * s, up = ax * s + ay * c; return far < 0.12 ? null : [w / 2 - ((z - eye.z) / far) * wide, h / 2 - (up / far) * wide, far]; };
  const face = (points, colour) => { const p = points.map((q) => seen(...q)); if (p.some((q) => !q)) return; pen.fillStyle = colour; pen.beginPath(); p.forEach((q, i) => (i ? pen.lineTo(q[0], q[1]) : pen.moveTo(q[0], q[1]))); pen.fill(); };
  const line = (points, colour, thick) => { pen.strokeStyle = colour; for (let k = 1; k < points.length; k++) { const a = seen(...points[k - 1]), b = seen(...points[k]); if (!a || !b) continue; pen.lineWidth = max(1, (thick * wide) / a[2]); pen.beginPath(); pen.moveTo(a[0], a[1]); pen.lineTo(b[0], b[1]); pen.stroke(); } };
  const sky = pen.createLinearGradient(0, 0, 0, h);
  sky.addColorStop(0, '#7fa6c4'); sky.addColorStop(0.6, '#c4d2d2'); sky.addColorStop(1, '#55605a');
  pen.fillStyle = sky; pen.fillRect(0, 0, w, h);
  for (const [z, far] of [[40, 0], [24, 1]]) for (const side of [-1, 1]) for (let x = 54; x > -12; x -= 3) face([[x, 0, side * z * 0.32], [x + 3, 0, side * z * 0.32], [x + 3, 24 + far + 3 * sin(x), side * z * 0.55], [x, 24 + far + 3 * sin(x - 3), side * z * 0.55]], `hsl(${95 + 25 * sin(x * 1.3)} ${far ? 14 : 8}% ${(far ? 22 : 38) + 6 * sin(x * 2.1 + side)}%)`);
  for (let x = 48; x > -12; x -= 1.5) face([[x, 0, -7], [x + 1.5, 0, -7], [x + 1.5, 0, 7], [x, 0, 7]], `hsl(178 34% ${13 + 3 * sin(x * 2 + clock * 1.4)}%)`);
  if (me.falls?.wet) for (let k = 0; k < 40; k++) { const a = k * 2.4, r = (me.falls.t - me.falls.wet) * (1.5 + (k % 5) * 0.5), y = max(0, (3 + (k % 4)) * (me.falls.t - me.falls.wet) - 4.9 * (me.falls.t - me.falls.wet) ** 2); face([[on.x + 1 + r * cos(a), y, on.z + r * sin(a)], [on.x + 1.1 + r * cos(a), y, on.z + r * sin(a)], [on.x + 1.1 + r * cos(a), y + 0.12, on.z + 0.1 + r * sin(a)]], '#e8f2f2'); }
  const p3 = (along, side, up) => { const p = place(along, side, up); return [p.x, p.y, p.z]; };
  for (let k = bridge.planks - 1; k >= 0; k--) {
    const at = (k + 0.5) * Every;
    if (k !== bridge.gone && k !== bridge.gone + 1) face([p3(at - 0.13, -Half, 0), p3(at + 0.13, -Half, 0), p3(at + 0.13, Half, 0), p3(at - 0.13, Half, 0)], `hsl(32 ${14 + (k * 7) % 9}% ${40 + (k * 13) % 14}%)`);
    if (k % 4 === 2) for (const side of [-1, 1]) line([p3(at, side * Half, 0), p3(at, side * Rail, High)], '#7d6a49', 0.02);
  }
  for (const side of [-1, 1]) for (const [out, up] of [[Rail, High], [Half * 0.86, -0.05]]) line(Array.from({ length: 60 }, (_, k) => p3((bridge.length * k) / 59, side * out, up)), '#a8946a', 0.035);
  if (friend.on && !me.falls) { const f = (up, side = 0) => p3(friend.along, friend.side + side, up); line([f(0, -0.1), f(0.85), f(0, 0.1)], '#2f4a63', 0.13); line([f(0.85), f(1.42)], '#b4552f', 0.3); line([f(1.35), f(High, -0.45)], '#b4552f', 0.08); line([f(1.35), f(High, 0.45)], '#b4552f', 0.08); line([f(1.52), f(1.72)], '#c99a72', 0.2); }
  const pose = bridge.Pose;
  said.textContent = me.falls ? (me.falls.wet ? 'Ha!' : '') : `swing ${pose.swing1.toFixed(2)} m, give ${(-pose.give1).toFixed(2)} m${laughs ? `, in the pool ${laughs}` : ''}`;
}

function frame(now) {
  step(min(0.05, (now - was) / 1000));
  was = now;
  draw();
  requestAnimationFrame(frame);
}
window.bridge = { bridge, me, friend, step, draw };
requestAnimationFrame(frame);
