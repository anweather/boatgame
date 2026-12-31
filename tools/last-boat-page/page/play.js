// The page to try the last boat's rule on: a dark shore walked at the height of an eye, two lamps to carry or to drag on the map, the reef's white water with its gap, and the old man's boat, stepped by the game's own LastBoat and shown by its LastBoatSigns and LastBoatVoice.
const $ = (id) => document.getElementById(id), view = $('view'), g = view.getContext('2d'), map = $('map'), m = map.getContext('2d'), eyes = $('eyes'), e = eyes.getContext('2d');
const V = (x, y) => Vector2$.make(x, y), Eye = 1.62, Near = 0.25, Walks = 2.6, Runs = 5.2, Reach = 2.6, Held = 1.1, Stake = 0.95, Ground = 0.17, Hours = 20.5, Tick = LastBoat$.Tick;
const Does = ['Lost', 'One', 'Seeks', 'Comes', 'Breaks', 'Backs', 'Refuses', 'Inside', 'Ashore'];
let shore, water, rule, lamps, me, carries, world, stepped, showing, shown, run = false, walking = false;
const keys = new Set();

const cell = (u, v) => shore.heights[Math.min(shore.deep - 1, Math.max(0, v)) * shore.wide + Math.min(shore.wide - 1, Math.max(0, u))] / 10;
function height(p) {
  const x = (p.x - shore.left) / shore.step, y = (p.y - shore.back) / shore.step, u = Math.floor(x), v = Math.floor(y), a = x - u, b = y - v;
  return (cell(u, v) * (1 - a) + cell(u + 1, v) * a) * (1 - b) + (cell(u, v + 1) * (1 - a) + cell(u + 1, v + 1) * a) * b;
}
const across = (h) => [h.front[1], -h.front[0]];
function outside(h, p, more = 0) {
  const dx = p.x - h.at[0], dy = p.y - h.at[1], [ax, ay] = across(h);
  return Math.max(Math.abs(dx * ax + dy * ay) - h.wide / 2, Math.abs(dx * h.front[0] + dy * h.front[1]) - h.deep / 2) > more;
}
const housed = (p) => shore.huts.some((h) => !outside(h, p));

function begins(which) {
  shore = Shores[which];
  water = LastBoatWater$.make(LeadingLine$.make(V(0, 0), V(...shore.far)), V(...shore.gap), height, housed, shore.palms.map((p) => BoatPalm$.make(V(...p.foot), V(...p.leans), p.ground, p.high, p.crown)));
  rule = LastBoat$.make(water);
  lamps = [{ x: shore.lamp[0], y: shore.lamp[1], up: Stake, hers: true }, { x: 5, y: -6, up: Ground }];
  me = { x: 2.4, y: -7, turn: 0, tip: -0.02 };
  carries = null;
  showing = 0;
  world = stepped = 1000;
  for (let k = 0; k < 14 && !rule.said.Out; k++) steps();
  for (const b of document.querySelectorAll('[data-world]')) b.setAttribute('aria-pressed', String(Number(b.dataset.world) === which));
  names();
}

const lampAt = (l) => (l === carries ? { x: me.x + Math.sin(me.turn) * 0.5, y: me.y + Math.cos(me.turn) * 0.5, up: Held } : l);
const lampHigh = (l) => Math.max(0, height(l)) + l.up;
function lit() {
  const all = lamps.map((l) => { const at = lampAt(l), b = BoatLamp$.fresh(); b.at = V(at.x, at.y); b.high = lampHigh(at); return b; });
  if (showing > 0 && shore.shows) { const b = BoatLamp$.fresh(); b.at = V(...shore.shows); b.high = height(b.at) + Held; b.shows = true; all.push(b); }
  return all;
}
function steps() {
  stepped += Tick;
  rule.Step(stepped, 1, Hours, true, 1e9, true, lit());
}

function names() {
  const near = nearest();
  $('lamp').textContent = carries ? 'Stand the lamp here (E)' : near ? 'Take up the lamp (E)' : 'No lamp within reach';
  $('lamp').disabled = !carries && !near;
}
function nearest() {
  let best = null, least = Reach;
  for (const l of lamps) { const d = Math.hypot(l.x - me.x, l.y - me.y); if (d < least) [best, least] = [l, d]; }
  return best;
}
function hands() {
  if (carries) { const at = lampAt(carries); Object.assign(carries, { x: at.x, y: at.y, up: carries.hers ? Stake : Ground }); carries = null; } else carries = nearest();
  names();
}

const dry = (x, y) => height({ x, y }) > -0.75 && shore.huts.every((h) => outside(h, { x, y }, 0.35)) && Math.abs(x) < 85 && y > shore.back + 4;
function walks(dt) {
  let f = (keys.has('KeyW') || keys.has('ArrowUp') || walking ? 1 : 0) - (keys.has('KeyS') || keys.has('ArrowDown') ? 1 : 0), s = (keys.has('KeyD') || keys.has('ArrowRight') ? 1 : 0) - (keys.has('KeyA') || keys.has('ArrowLeft') ? 1 : 0);
  if (!f && !s) return;
  const pace = (keys.has('ShiftLeft') || keys.has('ShiftRight') ? Runs : Walks) * dt / Math.hypot(f, s) * (height(me) < 0 ? 0.55 : 1), c = Math.cos(me.turn), n = Math.sin(me.turn), x = me.x + (n * f + c * s) * pace, y = me.y + (c * f - n * s) * pace;
  if (dry(x, me.y)) me.x = x;
  if (dry(me.x, y)) me.y = y;
  names();
}

let W = 1, H = 1, F = 1, eye, cs, sn, ct, st;
function frames() {
  const r = Math.min(2, devicePixelRatio || 1);
  for (const c of [view, map, eyes]) { const w = Math.round(c.clientWidth * r), h = Math.round(c.clientHeight * r); if (c.width !== w || c.height !== h) [c.width, c.height] = [w, h]; }
  [W, H] = [view.width, view.height];
  F = H * 0.95;
}
function looks() {
  eye = { x: me.x, y: me.y, z: Math.max(-0.4, height(me)) + Eye };
  [cs, sn, ct, st] = [Math.cos(me.turn), Math.sin(me.turn), Math.cos(me.tip), Math.sin(me.tip)];
}
function cam(x, y, z) {
  const dx = x - eye.x, dy = y - eye.y, dz = z - eye.z, right = dx * cs - dy * sn, on = dx * sn + dy * cs;
  return [right, dz * ct - on * st, on * ct + dz * st];
}
const flat = (c) => [W / 2 + c[0] / c[2] * F, H / 2 - c[1] / c[2] * F];
function dot(x, y, z) { const c = cam(x, y, z); return c[2] < Near ? null : [...flat(c), c[2]]; }
function poly(points, colour, edge) {
  const cs3 = points.map((p) => cam(...p)), kept = [];
  for (let i = 0; i < cs3.length; i++) {
    const a = cs3[i], b = cs3[(i + 1) % cs3.length];
    if (a[2] >= Near) kept.push(a);
    if (a[2] >= Near !== b[2] >= Near) { const t = (Near - a[2]) / (b[2] - a[2]); kept.push([a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, Near]); }
  }
  if (kept.length < 3) return;
  g.beginPath();
  kept.forEach((c, i) => { const [x, y] = flat(c); i ? g.lineTo(x, y) : g.moveTo(x, y); });
  g.closePath();
  g.fillStyle = colour;
  g.fill();
  if (edge) { g.strokeStyle = edge; g.lineWidth = 1; g.stroke(); }
}
const hash = (a, b) => { const s = Math.sin(a * 127.1 + b * 311.7) * 43758.5453; return s - Math.floor(s); };

const stars = Array.from({ length: 520 }, (_, i) => ({ a: hash(i, 1) * Math.PI * 2, h: Math.asin(hash(i, 2) * 0.98 + 0.01), b: 0.25 + 0.75 * hash(i, 3) ** 3 }));
function sky() {
  const horizon = H / 2 + Math.tan(me.tip) * F, up = g.createLinearGradient(0, horizon - H * 0.9, 0, horizon);
  up.addColorStop(0, '#070c1a'); up.addColorStop(0.75, '#101b33'); up.addColorStop(1, '#1f2d49');
  g.fillStyle = up;
  g.fillRect(0, 0, W, H);
  for (const s of stars) {
    const p = dot(eye.x + Math.sin(s.a) * Math.cos(s.h) * 900, eye.y + Math.cos(s.a) * Math.cos(s.h) * 900, eye.z + Math.sin(s.h) * 900);
    if (!p) continue;
    g.fillStyle = `rgba(214,224,255,${(s.b * Math.min(1, s.h * 5)).toFixed(2)})`;
    const d = (0.7 + s.b) * H / 900;
    g.fillRect(p[0], p[1], d, d);
  }
  const sea = g.createLinearGradient(0, horizon, 0, H);
  sea.addColorStop(0, '#16233b'); sea.addColorStop(0.12, '#0d1728'); sea.addColorStop(1, '#070d18');
  g.fillStyle = sea;
  g.fillRect(0, horizon, W, H - horizon);
}
function glints(t) {
  for (let i = 0; i < 420; i++) {
    const x = (hash(i, 7) - 0.5) * 260, y = 4 + hash(i, 8) ** 1.6 * 330;
    if (height({ x, y: Math.min(y, shore.gap[1] + 74) }) > -0.2) continue;
    const p = dot(x, y, 0), w = Math.sin(t * (0.6 + hash(i, 9)) + i);
    if (!p || w < 0.35) continue;
    g.fillStyle = `rgba(150,175,215,${(0.16 * w).toFixed(3)})`;
    g.fillRect(p[0], p[1], Math.max(2, 1.6 * F / p[2]), Math.max(1, 0.05 * F / p[2] * 0.6));
  }
}
function surf(t) {
  const spots = shore.surf ??= Array.from({ length: shore.wide * shore.deep }, (_, i) => ({ x: shore.left + (i % shore.wide) * shore.step, y: shore.back + Math.floor(i / shore.wide) * shore.step })).filter((p) => p.y > shore.gap[1] - 24 && p.y < shore.gap[1] + 22).map((p) => ({ ...p, h: height(p) })).filter((p) => p.h > -1.25);
  for (const s of spots) {
    const much = Math.min(1, (s.h + 1.35) / 0.6), n = hash(s.x, s.y), swell = 0.45 + 0.55 * Math.sin(t * 0.7 + s.x * 0.06 + n * 1.5);
    const p = dot(s.x + (n - 0.5) * 2, s.y - (t * 0.5 + n * 3) % 3, 0.12 + 0.35 * Math.max(0, swell) * much);
    if (!p) continue;
    g.fillStyle = `rgba(206,220,238,${(0.6 * much * Math.max(0.12, swell)).toFixed(3)})`;
    g.beginPath();
    g.ellipse(p[0], p[1], 2.1 * F / p[2], Math.max(1.2, 0.3 * F / p[2] * (0.6 + swell)), 0, 0, 7);
    g.fill();
  }
}
const lights = [];
function light(x, y, z) {
  let much = 0;
  for (const l of lights) { const d2 = (x - l.x) ** 2 + (y - l.y) ** 2 + (z - l.z) ** 2; much += l.strong * Math.max(0, 1 - Math.sqrt(d2) / l.reach) ** 2 * 1.3; }
  return Math.min(1.2, much);
}
const lands = (r, gr, b, much) => `rgb(${Math.min(255, r + 210 * much) | 0},${Math.min(255, gr + 145 * much) | 0},${Math.min(255, b + 70 * much) | 0})`;
function ground() {
  const all = [], n = shore.step;
  const quad = (x, y, step) => {
    const zs = [height({ x, y }), height({ x: x + step, y }), height({ x: x + step, y: y + step }), height({ x, y: y + step })];
    if (Math.max(...zs) < -0.02) return;
    const cx = x + step / 2, cy = y + step / 2, d = Math.hypot(cx - eye.x, cy - eye.y);
    if (((cx - eye.x) * sn + (cy - eye.y) * cs) < -step * 1.5) return;
    if (step === n && (d < 14 || lights.some((l) => l.reach < 20 && Math.hypot(cx - l.x, cy - l.y) < l.reach))) { for (let k = 0; k < 9; k++) quad(x + (k % 3) * n / 3, y + Math.floor(k / 3) * n / 3, n / 3); return; }
    all.push({ x, y, zs, d, step, cx, cy });
  };
  for (let v = 0; v < shore.deep - 1; v++) for (let u = 0; u < shore.wide - 1; u++) { const y = shore.back + v * n; if (y < shore.gap[1] - 26) quad(shore.left + u * n, y, n); }
  for (const h of shore.huts) all.push({ hut: h, d: Math.hypot(h.at[0] - eye.x, h.at[1] - eye.y) - 1.5 });
  for (const p of shore.palms) if ((p.foot[0] - eye.x) * sn + (p.foot[1] - eye.y) * cs > -4) all.push({ palm: p, d: Math.hypot(p.foot[0] - eye.x, p.foot[1] - eye.y) });
  for (const l of lamps) if (l !== carries) all.push({ lamp: l, d: Math.hypot(l.x - eye.x, l.y - eye.y) - 0.6 });
  all.push({ her: true, d: Math.hypot(shown.x - eye.x, shown.y - eye.y) - 0.6 });
  if (rule.said.does === 8) all.push({ boat: true, d: Math.hypot(water.landing.x - eye.x, water.landing.y - eye.y) - 1 });
  all.sort((a, b) => b.d - a.d);
  for (const q of all) {
    if (q.hut) { house(q.hut); continue; }
    if (q.palm) { palm(q.palm); continue; }
    if (q.lamp) { stands(q.lamp); continue; }
    if (q.her) { her(); continue; }
    if (q.boat) { boat(); continue; }
    const mid = (q.zs[0] + q.zs[1] + q.zs[2] + q.zs[3]) / 4, much = light(q.cx, q.cy, mid), speck = hash(Math.round(q.x * 3), Math.round(q.y * 3)) * 5, grass = Math.min(1, Math.max(0, (mid - 1.4) / 1.2)), wet = mid < 0.35 ? 0.6 : 1;
    const c = lands((25 + speck) * wet * (1 - 0.45 * grass), (29 + speck) * wet * (1 - 0.12 * grass), (38 + speck) * wet * (1 - 0.45 * grass), much * (0.75 - 0.35 * grass));
    poly([[q.x, q.y, Math.max(q.zs[0], -0.05)], [q.x + q.step, q.y, Math.max(q.zs[1], -0.05)], [q.x + q.step, q.y + q.step, Math.max(q.zs[2], -0.05)], [q.x, q.y + q.step, Math.max(q.zs[3], -0.05)]], c, c);
  }
}
function house(h) {
  const [ax, ay] = across(h), [fx, fy] = h.front, base = height({ x: h.at[0], y: h.at[1] }), at = (a, f, z) => [h.at[0] + ax * a * h.wide / 2 + fx * f * h.deep / 2, h.at[1] + ay * a * h.wide / 2 + fy * f * h.deep / 2, base + z];
  const much = light(h.at[0], h.at[1], base + 1) * 0.5, wall = lands(20, 19, 22, much), dark = lands(14, 14, 18, much), roof = lands(17, 19, 25, much * 0.6);
  const sides = [[[-1, 1], [1, 1], wall], [[1, 1], [1, -1], dark], [[1, -1], [-1, -1], wall], [[-1, -1], [-1, 1], dark]].map((s) => ({ s, d: Math.hypot(at(...s[0], 0)[0] + at(...s[1], 0)[0] - 2 * eye.x, at(...s[0], 0)[1] + at(...s[1], 0)[1] - 2 * eye.y) })).sort((a, b) => b.d - a.d);
  for (const { s: [a, b, c] } of sides) {
    poly([at(...a, -0.4), at(...b, -0.4), at(...b, 1.7), at(...a, 1.7)], c);
    if (a[1] === 1 && b[1] === 1) poly([at(-0.16, 1.01, 0), at(0.16, 1.01, 0), at(0.16, 1.01, 1.5), at(-0.16, 1.01, 1.5)], '#5b3516');
    poly([at(a[0] * 1.15, a[1] * 1.15, 1.6), at(b[0] * 1.15, b[1] * 1.15, 1.6), at(b[0] * 0.25, b[1] * 0.25, 3.7), at(a[0] * 0.25, a[1] * 0.25, 3.7)], roof);
  }
}
const bends = (p, up) => [p.foot[0] + p.leans[0] * (1 - (1 - up) ** 2), p.foot[1] + p.leans[1] * (1 - (1 - up) ** 2), p.ground + p.high * up];
function palm(p) {
  const much = light(p.foot[0], p.foot[1], p.ground + 1) * 0.55, bark = lands(17, 17, 20, much), leaf = lands(11, 17, 18, much * 0.5), top = bends(p, 1), thick = 2 * (0.08 + 0.027 * p.high), turned = hash(p.foot[0], p.foot[1]) * 6.3;
  for (let k = 0; k < 6; k++) bar(bends(p, k / 6), bends(p, (k + 1) / 6), thick * (1 - k / 12), bark);
  for (let k = 0; k < 13; k++) {
    const a = turned + k * 0.4833 * (1 + 0.05 * (k % 3)), up = 0.24 - 0.17 * (k % 3), at = (s) => [top[0] + Math.sin(a) * p.crown * s, top[1] + Math.cos(a) * p.crown * s, top[2] + p.crown * (up * s * 2 - 0.75 * s * s)], x = Math.cos(a), y = -Math.sin(a), wide = p.crown * 0.13;
    for (let i = 0; i < 4; i++) { const s = i / 4, t = (i + 1) / 4, b = at(s), c = at(t), w = wide * (1 - s * 0.8), v = wide * (1 - t * 0.8); poly([[b[0] - x * w, b[1] - y * w, b[2] - w], b, c, [c[0] - x * v, c[1] - y * v, c[2] - v]], leaf); poly([[b[0] + x * w, b[1] + y * w, b[2] - w], b, c, [c[0] + x * v, c[1] + y * v, c[2] - v]], leaf); }
  }
}
function glow(x, y, z, metres, strong = 1) {
  const p = dot(x, y, z);
  if (!p) return;
  const r = Math.max(H * 0.012, metres * F / p[2]), c = g.createRadialGradient(p[0], p[1], 0, p[0], p[1], r);
  c.addColorStop(0, `rgba(255,236,190,${strong})`); c.addColorStop(0.12, `rgba(255,190,96,${0.7 * strong})`); c.addColorStop(0.4, `rgba(255,140,50,${0.16 * strong})`); c.addColorStop(1, 'rgba(255,120,40,0)');
  g.globalCompositeOperation = 'lighter';
  g.fillStyle = c;
  g.fillRect(p[0] - r, p[1] - r, r * 2, r * 2);
  g.globalCompositeOperation = 'source-over';
  const d = Math.max(H * 0.0016, 0.06 * F / p[2]);
  g.fillStyle = `rgba(255,240,205,${strong})`;
  g.beginPath(); g.arc(p[0], p[1], d, 0, 7); g.fill();
}
function bar(a, b, wide, colour) {
  const p = dot(...a), q = dot(...b);
  if (!p || !q) return;
  g.strokeStyle = colour; g.lineCap = 'round'; g.lineWidth = Math.max(1, wide * F / ((p[2] + q[2]) / 2));
  g.beginPath(); g.moveTo(p[0], p[1]); g.lineTo(q[0], q[1]); g.stroke();
}
function stands(l) {
  const z = Math.max(0, height(l));
  if (l.up > 0.5) bar([l.x, l.y, z - 0.1], [l.x, l.y, z + l.up - 0.1], 0.045, '#6b4a2c');
  bar([l.x, l.y, z + l.up - 0.12], [l.x, l.y, z + l.up + 0.12], 0.15, '#8f5427');
  glow(l.x, l.y, z + l.up, 1.3);
}
function person(x, y, z, turn, colour, seated, arm) {
  const tall = seated ? 0.78 : 1.5, head = dot(x, y, z + tall + 0.05);
  bar([x, y, z + (seated ? 0.1 : 0)], [x, y, z + tall - 0.28], seated ? 0.42 : 0.36, colour);
  bar([x, y, z + tall - 0.35], [x + arm[0], y + arm[1], z + arm[2]], 0.09, '#4d3526');
  if (!head) return;
  g.fillStyle = '#6d4c35'; g.beginPath(); g.arc(head[0], head[1], Math.max(1, 0.125 * F / head[2]), 0, 7); g.fill();
  g.fillStyle = '#b9b2a6'; g.beginPath(); g.arc(head[0], head[1] - 0.045 * F / head[2], Math.max(1, 0.115 * F / head[2]), Math.PI, 0); g.fill();
}
function her() {
  const z = height(shown), much = light(shown.x, shown.y, z + 1), carriesOne = showing > 0;
  person(shown.x, shown.y, z, 0, lands(52, 36, 34, much * 0.6), false, carriesOne ? [0.3, 0.3, 1.15] : [0.12, 0.1, 1.46]);
  if (carriesOne) glow(shown.x + 0.3, shown.y + 0.3, z + Held, 1.3);
}
function boat() {
  const said = rule.said, at = said.At(world), turn = said.Facing(world), c = Math.cos(turn), s = Math.sin(turn), rock = Math.sin(world * 1.1) * 0.04, z = Math.max(0, height(at)) + rock;
  const P = (a, f, u) => [at.x + c * a + s * f, at.y - s * a + c * f, z + u], stations = [-1, -0.7, -0.3, 0.3, 0.7, 1], beam = (f) => 0.36 * Math.sqrt(1 - Math.abs(f) ** 2.6), sheer = (f) => 0.3 + 0.45 * Math.abs(f) ** 3;
  const lampX = LastBoatSigns$.Swing(said, world), lampUp = LastBoatSigns$.Lifted(said, world), bright = LastBoatSigns$.Bright(said, world), lamp = P(lampX, 0.5, lampUp);
  const hull = (side, colour) => { for (let i = 0; i < 5; i++) { const a = stations[i], b = stations[i + 1]; poly([P(side * beam(a) * 0.6, a * 2.3, -0.05), P(side * beam(b) * 0.6, b * 2.3, -0.05), P(side * beam(b), b * 2.3, sheer(b)), P(side * beam(a), a * 2.3, sheer(a))], colour); } };
  const far = (at.x - eye.x) * c - (at.y - eye.y) * s > 0 ? 1 : -1;
  if (said.does !== 8) { const p = dot(lamp[0], lamp[1], 0), q = dot(lamp[0], lamp[1], lamp[2]); if (p && q) for (let k = 0; k < 9; k++) { const y = p[1] + (p[1] - q[1]) * (0.2 + k * 0.35) + k * H * 0.003, w = Math.max(2, 0.5 * F / p[2]) * (1 + 0.6 * Math.sin(world * 5 + k * 2.1)); g.fillStyle = `rgba(255,176,86,${(0.32 * bright * (1 - k / 9)).toFixed(3)})`; g.fillRect(p[0] - w / 2 + Math.sin(world * 3 + k) * w * 0.4, y, w, Math.max(1, H * 0.0018)); } }
  hull(far, '#2a1c12');
  if (said.does !== 8) person(...P(0, -0.35, 0), turn, '#5d5138', true, [lamp[0] - P(0, -0.35, 0)[0], lamp[1] - P(0, -0.35, 0)[1], lampUp - 0.05]);
  hull(-far, '#3f2a19');
  glow(...lamp, 1.5, bright);
  if (said.does === 8) person(at.x + 0.9, at.y - 1.4, Math.max(0, height({ x: at.x, y: at.y - 1.4 })), 0, '#5d5138', false, [0.25, 0, 1.0]);
}

function above() {
  const w = map.width, h = map.height, wide = 150, k = w / wide, y0 = shore.gap[1] + 62, px = (x) => w / 2 + x * k, py = (y) => (y0 - y) * k;
  if (!shore.drawn || shore.drawn.width !== w) {
    const c = shore.drawn = document.createElement('canvas'); [c.width, c.height] = [w, h];
    const o = c.getContext('2d');
    for (let y = 0; y < h; y += 3) for (let x = 0; x < w; x += 3) {
      const at = { x: (x - w / 2) / k, y: y0 - y / k }, z = height(at);
      o.fillStyle = z > 1.6 ? '#263528' : z > 0 ? '#5b523f' : at.y > shore.gap[1] - 24 && z > -1.25 ? '#a9bdd0' : z > -1.6 ? '#22405a' : z > -5 ? '#193049' : '#0e1c30';
      o.fillRect(x, y, 3, 3);
    }
    for (const t of shore.huts) { const [ax, ay] = across(t), q = [[-1, -1], [1, -1], [1, 1], [-1, 1]].map(([a, f]) => [px(t.at[0] + ax * a * t.wide / 2 + t.front[0] * f * t.deep / 2), py(t.at[1] + ay * a * t.wide / 2 + t.front[1] * f * t.deep / 2)]); o.fillStyle = '#120f12'; o.beginPath(); q.forEach((p, i) => i ? o.lineTo(...p) : o.moveTo(...p)); o.fill(); }
  }
  m.drawImage(shore.drawn, 0, 0);
  m.fillStyle = 'rgba(16,30,20,.8)';
  for (const p of shore.palms) { m.beginPath(); m.arc(px(p.foot[0] + p.leans[0]), py(p.foot[1] + p.leans[1]), p.crown * 0.6 * k, 0, 7); m.fill(); }
  const all = lit(), at = rule.said.At(world);
  if (rule.HasAPair) {
    const near = rule.Pair.near, far = rule.Pair.far, l = Math.hypot(near.x - far.x, near.y - far.y), on = 220 / l;
    m.strokeStyle = 'rgba(255,200,120,.55)'; m.lineWidth = w / 200; m.setLineDash([w / 50, w / 60]);
    m.beginPath(); m.moveTo(px(far.x), py(far.y)); m.lineTo(px(far.x + (near.x - far.x) * on), py(far.y + (near.y - far.y) * on)); m.stroke(); m.setLineDash([]);
  }
  for (const l of all) { m.fillStyle = l.shows ? '#d98a4a' : '#ffc873'; m.beginPath(); m.arc(px(l.at.x), py(l.at.y), w / 55, 0, 7); m.fill(); }
  m.fillStyle = '#fff3d6'; m.beginPath(); m.arc(px(at.x), py(at.y), w / 75, 0, 7); m.fill();
  const f = rule.said.Facing(world); m.strokeStyle = '#d8b88a'; m.lineWidth = w / 110; m.beginPath(); m.moveTo(px(at.x - Math.sin(f) * 4), py(at.y - Math.cos(f) * 4)); m.lineTo(px(at.x + Math.sin(f) * 4), py(at.y + Math.cos(f) * 4)); m.stroke();
  m.save(); m.translate(px(me.x), py(me.y)); m.rotate(me.turn); m.fillStyle = '#9fd0ff'; m.beginPath(); m.moveTo(0, -w / 40); m.lineTo(w / 70, w / 70); m.lineTo(-w / 70, w / 70); m.fill(); m.restore();
  map.toWorld = (x, y) => ({ x: (x - w / 2) / k, y: y0 - y / k });
}
function hisEyes() {
  const w = eyes.width, h = eyes.height, at = rule.said.At(world), k = w / 24;
  e.fillStyle = '#060a13'; e.fillRect(0, 0, w, h);
  e.fillStyle = '#0c1320'; e.fillRect(0, h * 0.62, w, h);
  const seen = lit().filter((l) => water.Sees(at, l.at, l.high)), mid = Math.atan2(-at.x, -at.y);
  for (const l of seen) {
    let a = Math.atan2(l.at.x - at.x, l.at.y - at.y) - mid; a = Math.atan2(Math.sin(a), Math.cos(a)) * 57.3;
    const up = Math.atan2(l.high - 0.9, Math.hypot(l.at.x - at.x, l.at.y - at.y)) * 57.3, x = w / 2 + a * k, y = Math.max(h * 0.07, h * 0.62 - up * k * 1.1), c = e.createRadialGradient(x, y, 0, x, y, h * 0.13);
    c.addColorStop(0, '#fff0cc'); c.addColorStop(0.2, 'rgba(255,190,96,.85)'); c.addColorStop(1, 'rgba(255,140,50,0)');
    e.fillStyle = c; e.fillRect(x - h * 0.2, y - h * 0.2, h * 0.4, h * 0.4);
  }
}

let audio = null;
function hears() {
  audio = audio ? (audio.close(), null) : new AudioContext();
  $('sound').setAttribute('aria-pressed', String(!!audio));
  if (!audio) return;
  const noise = audio.createBuffer(1, audio.sampleRate * 4, audio.sampleRate), d = noise.getChannelData(0);
  for (let i = 0, b = 0; i < d.length; i++) d[i] = (b = b * 0.97 + (Math.random() * 2 - 1) * 0.06) * 2;
  const sea = audio.createBufferSource(), low = audio.createBiquadFilter(), much = audio.createGain(), slow = audio.createOscillator(), by = audio.createGain();
  sea.buffer = noise; sea.loop = true; low.frequency.value = 620; much.gain.value = 0.1; slow.frequency.value = 0.11; by.gain.value = 0.05;
  sea.connect(low).connect(much).connect(audio.destination); slow.connect(by).connect(much.gain); sea.start(); slow.start();
  audio.noise = noise;
}
function placed() {
  const at = rule.said.At(world), dx = at.x - me.x, dy = at.y - me.y, d = Math.hypot(dx, dy), p = audio.createStereoPanner(), v = audio.createGain();
  p.pan.value = Math.max(-1, Math.min(1, (dx * cs - dy * sn) / Math.max(1, d)));
  v.gain.value = Math.min(0.6, 14 / Math.max(14, d));
  p.connect(v).connect(audio.destination);
  return p;
}
function calls(call) {
  const to = placed(), throat = audio.createBiquadFilter(); throat.type = 'bandpass'; throat.frequency.value = 520; throat.Q.value = 1.1; throat.connect(to);
  for (const n of LastBoatVoice$.Notes(call)) {
    const o = audio.createOscillator(), v = audio.createGain(), from = audio.currentTime + 0.05 + n.at; o.type = 'sawtooth';
    o.frequency.setValueAtTime(112 * n.pitch * 0.96, from); o.frequency.linearRampToValueAtTime(112 * n.pitch, from + n.seconds * 0.4); o.frequency.linearRampToValueAtTime(112 * n.pitch * (n.pitch > 1 ? 1.05 : 0.9), from + n.seconds);
    v.gain.setValueAtTime(0, from); v.gain.linearRampToValueAtTime(n.loud * 1.3, from + 0.07); v.gain.setValueAtTime(n.loud * 1.3, from + n.seconds * 0.6); v.gain.linearRampToValueAtTime(0, from + n.seconds);
    o.connect(v).connect(throat); o.start(from); o.stop(from + n.seconds + 0.05);
  }
}
function dips() {
  const s = audio.createBufferSource(), f = audio.createBiquadFilter(), v = audio.createGain(), at = audio.currentTime; s.buffer = audio.noise; f.type = 'bandpass'; f.frequency.setValueAtTime(900, at); f.frequency.linearRampToValueAtTime(350, at + 0.3);
  v.gain.setValueAtTime(0, at); v.gain.linearRampToValueAtTime(1.6, at + 0.04); v.gain.exponentialRampToValueAtTime(0.01, at + 0.45); s.connect(f).connect(v).connect(placed()); s.start(at, Math.random() * 3, 0.5);
}

let last = 0;
function frame(ms) {
  const dt = Math.min(0.1, (ms - last) / 1000 || 0); last = ms;
  goes(dt);
  requestAnimationFrame(frame);
}
function goes(dt) {
  const was = world;
  world += dt; showing = Math.max(0, showing - dt);
  while (stepped + Tick <= world) steps();
  walks(dt);
  draws();
  if (!audio) return;
  const call = LastBoatSigns$.Calls(rule.said, was, world);
  if (call) calls(call);
  if (LastBoatSigns$.Strokes(rule.said, was, world)) dips();
}
function draws() {
  frames(); looks();
  const s = showing > 0 && shore.shows ? shore.shows : shore.stands; shown = { x: s[0], y: s[1] };
  lights.length = 0;
  for (const l of lamps) { const at = lampAt(l); lights.push({ x: at.x, y: at.y, z: lampHigh(at), reach: 9, strong: 1 }); }
  if (showing > 0) lights.push({ x: shown.x + 0.3, y: shown.y + 0.3, z: height(shown) + Held, reach: 9, strong: 1 });
  lights.push({ x: shore.fire[0], y: shore.fire[1], z: height({ x: shore.fire[0], y: shore.fire[1] }) + 0.6, reach: 24, strong: 0.7 });
  sky(); glints(world);
  const away = Math.hypot(rule.said.At(world).x - me.x, rule.said.At(world).y - me.y), beyond = rule.said.At(world).y > shore.gap[1];
  if (rule.said.does !== 8 && beyond) boat();
  surf(world);
  if (rule.said.does !== 8 && !beyond && away >= 0) boat();
  ground();
  if (carries) { const at = lampAt(carries), z = lampHigh(at); glow(at.x + cs * 0.28, at.y - sn * 0.28, z + 0.05, 0.6, 0.8); }
  if (!$('side').hidden) { above(); hisEyes(); }
}

let drags = null, pulled = null;
view.addEventListener('pointerdown', (ev) => { drags = [ev.clientX, ev.clientY]; view.setPointerCapture(ev.pointerId); });
view.addEventListener('pointermove', (ev) => { if (!drags) return; me.turn -= (ev.clientX - drags[0]) / innerHeight * 1.5; me.tip = Math.max(-0.7, Math.min(0.6, me.tip + (ev.clientY - drags[1]) / innerHeight * 1.5)); drags = [ev.clientX, ev.clientY]; });
view.addEventListener('pointerup', () => { drags = null; });
const onMap = (ev) => { const b = map.getBoundingClientRect(); return map.toWorld((ev.clientX - b.left) * map.width / b.width, (ev.clientY - b.top) * map.height / b.height); };
map.addEventListener('pointerdown', (ev) => { const p = onMap(ev); let least = 12; for (const l of lamps) { const d = Math.hypot(l.x - p.x, l.y - p.y); if (l !== carries && d < least) [pulled, least] = [l, d]; } if (pulled) map.setPointerCapture(ev.pointerId); });
map.addEventListener('pointermove', (ev) => { if (!pulled) return; const p = onMap(ev); if (height(p) > 0.25 && !housed(p)) Object.assign(pulled, p); names(); });
map.addEventListener('pointerup', () => { pulled = null; });
addEventListener('keydown', (ev) => { if (ev.code === 'KeyE' && !ev.repeat) hands(); keys.add(ev.code); });
addEventListener('keyup', (ev) => keys.delete(ev.code));
addEventListener('blur', () => keys.clear());
$('go').addEventListener('pointerdown', () => { walking = true; });
for (const end of ['pointerup', 'pointerleave', 'pointercancel']) $('go').addEventListener(end, () => { walking = false; });
$('lamp').addEventListener('click', hands);
$('shows').addEventListener('click', () => { showing = 26; });
$('sound').addEventListener('click', hears);
$('help').addEventListener('click', () => { const s = $('side'); s.hidden = !s.hidden; s.style.display = s.hidden ? 'none' : ''; $('help').setAttribute('aria-pressed', String(!s.hidden)); });
$('again').addEventListener('click', () => begins(Shores.indexOf(shore)));
const open = (x, y) => { for (let r = 0; r < 14; r += 0.5) for (let k = 0; k < 12; k++) { const p = { x: x + Math.cos(k) * r, y: y + Math.sin(k) * r }; if (dry(p.x, p.y)) return p; } return { x, y }; };
for (const b of document.querySelectorAll('button[data-place]')) b.addEventListener('click', () => { const [x, y] = { low: [2.4, -7], up: [1.5, -32], wade: [3, 4] }[b.dataset.place]; Object.assign(me, open(x, y), { turn: 0, tip: -0.02 }); names(); });
for (const b of document.querySelectorAll('button[data-world]')) b.addEventListener('click', () => begins(Number(b.dataset.world)));
for (const b of document.querySelectorAll('button')) b.addEventListener('click', () => b.blur());
begins(0);
const passes = (seconds) => { for (const until = world + seconds; world < until;) { world += Tick; while (stepped + Tick <= world) steps(); } draws(); return Does[rule.said.does]; };
const clear = () => { const x = lamps[0].x; return { x, y: [-26, -30, -34, -22, -18, -14].find((y) => [0, 15, 30, 45].every((on) => water.Sees(water.Place(water.outside - on, x), V(x, y), height({ x, y }) + Ground))) }; };
window.lastBoat = { open: clear, goes, passes, draws, begins, get rule() { return rule; }, get lamps() { return lamps; }, get me() { return me; }, does: () => Does[rule.said.does], get world() { return world; } };
requestAnimationFrame(frame);
