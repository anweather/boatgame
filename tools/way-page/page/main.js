// The page: it hands the game's rules the hands and the clock, and draws what they answer. No rule of the passage is decided here; what is the page's own is how fast time runs, the eye on the deck and the drawing.
import { cross3, drawn, eyeMatrix, mesh, program, refilled, told } from './gl.js';
import { FarFrag, FarVert, SeaFrag, SeaVert, SkyFrag, SkyVert, SolidFrag, SolidVert, StarFrag, StarVert } from './shaders.js';
import { Helm, Rail, arm, board, hand, homeLand, lowIsland, mate, peg, ribbon, raft, tiller } from './shapes.js';
import { Sound } from './sound.js';
import { chart } from './chart.js';
import { Aboard } from './friends.js';

const Deg = Math.PI / 180, $ = (id) => document.getElementById(id), clamp = (v, a, b) => Math.min(Math.max(v, a), b), by = PassageSigns_Settings$.Usual, sails = WayRaft_Settings$.Usual, at2 = (x, y) => Vector2$.make(x, y), at3 = (x, y, z) => Object.assign(Vector3$.fresh(), { x, y, z });
const Paces = { slip: 3, hand: 5, sails: 20, runs: 60, dusk: 7 }, TurnsSeen = 16, Arrives = 900, ArrivesDark = 420, Gravity = 9.81, FeltTilt = 1.7, canvas = $('see'), gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance' });
if (!gl) document.body.textContent = 'This page needs WebGL 2, which this browser does not offer.';
const sound = new Sound(), keys = new Set();
const sky = program(gl, SkyVert, SkyFrag), sea = program(gl, SeaVert, SeaFrag), solid = program(gl, SolidVert, SolidFrag), star = program(gl, StarVert, StarFrag), far = program(gl, FarVert, FarFrag);

const none = gl.createVertexArray(), solids = [3, 3, 4];
const seaMesh = (() => {
  const rings = 150, round = 200, at = [], index = [];
  for (let r = 0; r <= rings; r++) for (let i = 0; i < round; i++) { const d = 0.4 * Math.pow(4200 / 0.4, r / rings), t = ((i + (r % 2) * 0.5) / round) * 2 * Math.PI; at.push(Math.sin(t) * d, Math.cos(t) * d); }
  for (let r = 0; r < rings; r++) for (let i = 0; i < round; i++) { const a = r * round + i, b = r * round + ((i + 1) % round), c = a + round, d = b + round; index.push(a, b, d, a, d, c); }
  return mesh(gl, [2], new Float32Array(at), new Uint32Array(index));
})();
const raftMesh = mesh(gl, solids, raft()), tillerMesh = mesh(gl, solids, tiller()), pegMesh = mesh(gl, solids, peg(Helm[1] - Rail.high)), handMesh = mesh(gl, solids, hand()), mateMesh = mesh(gl, solids, mate()), armMesh = mesh(gl, solids, arm()), ribbonMesh = mesh(gl, solids, ribbon()), boardMesh = mesh(gl, solids, new Float32Array(10), null, true), shadeMesh = mesh(gl, solids, new Float32Array(10), null, true), farMesh = mesh(gl, [3, 4], new Float32Array(7), null, true), starMesh = mesh(gl, [3, 4], new Float32Array(7), null, true);

let friends = null, p, s, signs, home, isleShape, homeShape, track, moored, ended = false, place = Places[0], clock = 0, wide = 1, tall = 1, reckoned = 0;
const me = { x: 0, z: Helm[2], yaw: 0, pitch: -0.05 }, held = { board: false, turn: 40, notches: [], pegs: [], sits: false, cut: 0 };
const scroll = [0, 0], drift = [0, 0], phases = Array.from({ length: 6 }, () => [0, 0]), heaps = [];
let laid = '';

const wrap = (d) => ((((d + 180) % 360) + 360) % 360) - 180, lerp = (a, b, t) => a + (b - a) * t, soft = (a, b, v) => { const t = clamp((v - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); };
const follows = () => !!friends?.follows, pegsNow = () => [...held.pegs, ...(friends?.other?.pegs ?? [])], notchesNow = () => (friends?.other && friends.other.cut > held.cut ? friends.other.notches : held.notches), atHelm = () => Math.hypot(me.x, me.z - Helm[2]) < 0.75;

function starsOf(seed) {
  const all = [], put = (v, tint, shine) => all.push(v.x, v.y, v.z, tint[0], tint[1], tint[2], shine);
  const figure = NightStars$.Plan(seed), list = NightStars$.All(seed);
  for (const one of list) { const shine = one.Shine; if (shine > 0.10) put(one.place, [0.86, 0.91, 1.0], shine * 0.62); }
  put(figure.pole.place, [1.0, 0.98, 0.90], 7.5);
  for (const one of figure.pointers) put(one.place, [0.92, 0.95, 1.0], 4.2);
  for (const group of StarCompass$.Groups(seed)) for (const one of group.stars) { const t = StarCompass$.Tint(one.hue); put(one.star.place, [t.x, t.y, t.z], 5.2); }
  refilled(gl, starMesh, new Float32Array(all));
}

function opens(to) {
  place = to; ended = false; $('end').hidden = true;
  const other = !p || p.seed !== to.seed || p.number !== to.number;
  if (other) {
    p = WayPassage$.make(to.seed, to.number);
    isleShape = lowIsland(p.radius, p.top, to.seed * 7 + to.number); homeShape = homeLand(WayPassage$.HomeRadius, to.seed);
    if (laid !== `${to.seed}`) { starsOf(to.seed); laid = `${to.seed}`; }
  }
  s = WayRaft$.Begin(p);
  if (to.at) { s.at = at2(...to.at); s.seconds = to.seconds; s.heading = s.shown = to.heading; }
  moored = !!to.moored; track = [at2(s.at.x, s.at.y)]; reckoned = 0;
  Object.assign(me, { x: 0, z: Helm[2], yaw: wrap((to.look ?? s.heading) - s.heading), pitch: to.pitch ?? 0.02 });
  Object.assign(held, { board: false, notches: [], pegs: [], sits: false, turn: 40, cut: 0 });
  heaps.length = 0;
  for (let i = 0; i < 8; i++) { const u = (k) => { const v = Math.sin((to.seed * 31 + i * 7 + k) * 127.1) * 43758.5; return v - Math.floor(v); }; heaps.push({ x: (u(1) - 0.5) * 15000, y: (u(2) - 0.5) * 15000, wide: 900 + 900 * u(3), high: 420 + 620 * u(4), seed: u(5) }); }
  sees(); shows();
}

function sees() { signs = PassageSigns$.At(p, s.at, s.seconds, by); home = PassageSigns$.OfHome(p, s.at, s.seconds, by); }

function shows() {
  $('go').hidden = !moored || follows(); $('point').hidden = !s.friend && !friends?.other; $('friend').hidden = !!friends?.other; $('helm').hidden = !follows(); $('sit').hidden = follows(); $('cut').textContent = held.board ? 'Cut a notch to the bow (P)' : 'Set a peg (P)';
  for (const [id, on] of [['board', held.board], ['friend', s.friend], ['sit', held.sits]]) $(id).setAttribute('aria-pressed', on);
  for (const b of $('places').children) b.setAttribute('aria-pressed', b.dataset.id === place.id);
}

const does = {
  go() { if (follows()) return; moored = false; shows(); },
  board() { held.board = !held.board; held.sits = false; if (held.board) { me.pitch = -0.62; } else me.pitch = Math.max(me.pitch, -0.05); shows(); },
  cut() {
    if (held.board) { held.notches = [wrap(-held.turn)]; held.cut = Date.now(); }
    else held.pegs = [...held.pegs.slice(-5), wrap(me.yaw)];
    shows();
  },
  friend() { if (friends?.other) return; s.friend = !s.friend || !atHelm(); s.shown = s.heading; shows(); },
  helm() { if (!follows()) return; friends.takes(); s.friend = false; Object.assign(me, { x: 0, z: Helm[2] }); shows(); },
  point() { if (friends?.other) friends.points = 3; else if (s.friend) s.shown = (((s.heading + me.yaw) % 360) + 360) % 360; },
  sit() { held.sits = !held.sits; if (held.sits) held.board = false; shows(); },
  over() { ends(false); },
};

function ends(arrived) {
  ended = true; keys.clear(); $('end').hidden = false;
  const minutes = Math.round((s.seconds - (place.seconds ?? 0)) / 60), away = (signs.landAway / 1000).toFixed(1);
  $('how').textContent = arrived ? 'You found it' : signs.land > 0.3 ? 'The island was in sight' : `The island was ${away} km away`;
  $('told').textContent = `${minutes} minutes of the raft's own time, ${(s.run / 1000).toFixed(1)} km through the water. The red line is the way she really went; the dashed one goes straight. Where the sheet is hatched blue the sea itself was moving.`;
  chart($('sheet'), { WayPassage$, at2 }, p, track, arrived);
}

let was2 = '';
function meets() {
  was2 = `${!!friends.other} ${follows()} ${moored}`;
  if (follows() && Math.hypot(me.x, me.z - Helm[2]) < 0.9) Object.assign(me, { x: -0.75, z: -0.5 });
  $('met').textContent = !friends.other ? 'Waiting for a friend: they open this same page and press the same button.' : follows() ? 'Your friend steers. You look about, read the board, set pegs and point.' : 'You steer. Your friend looks about and points.';
  shows();
}

function followed(dt) {
  const [seed, number, x, y, heading, seconds, run, still] = friends.other.raft;
  if (seed !== p.seed || number !== p.number || Math.abs(seconds - s.seconds) > 600) { opens({ id: '', name: '', seed, number, seconds, at: [x, y], heading, look: heading + me.yaw, moored: still === 1 }); Object.assign(me, { x: -0.75, z: -0.5 }); }
  const near = Math.min(1, dt * 5);
  moored = still === 1;
  s.at = at2(lerp(s.at.x, x, near), lerp(s.at.y, y, near)); s.heading = (((s.heading + wrap(heading - s.heading) * near) % 360) + 360) % 360; s.seconds = lerp(s.seconds, seconds, near); s.run = run; s.friend = false;
}

function steps(dt) {
  clock += dt;
  friends?.step(dt);
  if (friends && was2 !== `${!!friends.other} ${follows()} ${moored}`) meets();
  const turn = (keys.has('ArrowRight') ? 1 : 0) - (keys.has('ArrowLeft') ? 1 : 0), walk = [(keys.has('KeyD') ? 1 : 0) - (keys.has('KeyA') ? 1 : 0), (keys.has('KeyW') ? 1 : 0) - (keys.has('KeyS') ? 1 : 0)];
  if (walk[0] || walk[1]) {
    const c = Math.cos(me.yaw * Deg), n = Math.sin(me.yaw * Deg), l = Math.hypot(...walk), v = (1.5 * dt) / l;
    me.x = clamp(me.x + (walk[0] * c + walk[1] * n) * v, -1.5, 1.5); me.z = clamp(me.z + (walk[1] * c - walk[0] * n) * v, -2.45, 2.45);
  } else if (atHelm() && !s.friend && !follows()) { me.x += (0 - me.x) * Math.min(1, dt * 3); me.z += (Helm[2] - me.z) * Math.min(1, dt * 3); }
  const pace = moored ? Paces.slip : held.board || (friends?.other?.board ?? null) !== null ? Paces.hand : held.sits && !follows() ? Paces.runs : lerp(Paces.sails, Paces.dusk, soft(-0.12, -0.04, signs.sunWay.y) * soft(0.34, 0.24, signs.sunWay.y)), world = dt * pace;
  if (held.board) held.turn = wrap(held.turn + turn * 42 * dt);
  const was = s.heading, hands = WayRaft_Hands$.fresh();
  hands.busy = !atHelm() || held.board;
  const helms = !held.board && atHelm() && turn !== 0 && !follows();
  if (helms && s.friend) { s.friend = false; shows(); }
  hands.helm = helms ? (turn * TurnsSeen * dt) / (sails.turns * world) : 0;
  if (follows()) followed(dt);
  else if (moored) s.seconds += world;
  else for (let left = world; left > 1e-6; left -= 2) s = WayRaft$.Step(s, hands, p, sails, Math.min(left, 2));
  held.helm = lerp(held.helm ?? 0, helms ? turn : 0, Math.min(1, dt * 6));
  if (!held.board) me.yaw = wrap(me.yaw);
  sees();
  if (!moored && Math.hypot(s.at.x - track[track.length - 1].x, s.at.y - track[track.length - 1].y) > 40) track.push(at2(s.at.x, s.at.y));
  const gone = Math.min(4.2, moored ? 0 : 1.7 * 2), way = [Math.sin(s.heading * Deg), Math.cos(s.heading * Deg)];
  scroll[0] += way[0] * gone * dt; scroll[1] += way[1] * gone * dt;
  const wind = signs.wind, blow = Math.hypot(wind.x, wind.y);
  for (const h of heaps) { h.x += (wind.x * 1.25 - (moored ? 0 : way[0] * 1.7)) * world; h.y += (wind.y * 1.25 - (moored ? 0 : way[1] * 1.7)) * world; for (const k of ['x', 'y']) h[k] -= 15000 * Math.round(h[k] / 15000); }
  drift[0] -= wind.x * world * 0.00022; drift[1] -= wind.y * world * 0.00022;
  waves().forEach((w, i) => { phases[i][0] = (phases[i][0] - Math.sqrt(Gravity * w[2]) * dt + (w[0] * way[0] + w[1] * way[1]) * w[2] * gone * dt) % (2 * Math.PI); });
  const [, slope] = lifted(0, 0);
  sound.step(clamp((slope[0] * way[0] + slope[1] * way[1]) * 22, 0, 1), Math.max(signs.foam * soft(120, 10, signs.foamAway), soft(1500, 400, signs.landAway) * 0.8), Math.max(signs.birds, home.birds), blow);
  if (!moored && signs.land > 0.3 && signs.landAway < lerp(Arrives, ArrivesDark, signs.night)) ends(true);
}

function waves() {
  const t = signs.swellToward, high = signs.swellHeight * 0.5, w = signs.wind, blow = Math.hypot(w.x, w.y) || 1, u = [w.x / blow, w.y / blow], turned = (v, a) => [v[0] * Math.cos(a) - v[1] * Math.sin(a), v[0] * Math.sin(a) + v[1] * Math.cos(a)], k = (l) => (2 * Math.PI) / l, chop = clamp(blow / 6, 0.35, 1.3);
  return [[t.x, t.y, k(100), high], [t.x, t.y, k(63), high * 0.22], [...turned(u, 0.35), k(17), 0.085 * chop], [...turned(u, -0.5), k(9.5), 0.05 * chop], [...turned(u, 0.1), k(5.6), 0.028 * chop], [...turned(u, 0.9), k(3.4), 0.014 * chop]];
}

function lifted(x, z) {
  let y = 0; const slope = [0, 0];
  waves().forEach((w, i) => { if (w[2] > 1.2) return; const a = (w[0] * x + w[1] * z) * w[2] + phases[i][0], soften = w[2] > 0.3 ? 0.35 : 1; y += w[3] * soften * Math.sin(a); const d = w[2] * w[3] * soften * Math.cos(a); slope[0] += w[0] * d; slope[1] += w[1] * d; });
  return [y, slope];
}

const laidAt = (r, u, a, at) => new Float32Array([...r, 0, ...u, 0, ...a, 0, ...at, 1]), through = (m, v) => [0, 1, 2].map((i) => m[i] * v[0] + m[4 + i] * v[1] + m[8 + i] * v[2] + m[12 + i]);

function raftLaid() {
  const [y, slope] = lifted(0, 0), up = (() => { const v = [-slope[0] * FeltTilt, 1, -slope[1] * FeltTilt], l = Math.hypot(...v); return v.map((c) => c / l); })(), a = [Math.sin(s.heading * Deg), 0, Math.cos(s.heading * Deg)], right = (() => { const v = cross3(up, a), l = Math.hypot(...v); return v.map((c) => c / l); })();
  return laidAt(right, up, cross3(right, up), [0, y + 0.13, 0]);
}

function heapUniforms() {
  const at = new Float32Array(40), more = new Float32Array(40), dayTime = soft(0, 0.2, signs.sunWay.y + 0.12);
  const lay = (i, x, y, wideM, highM, seed, strength, green) => { const d = Math.max(Math.hypot(x, y), 900), foot = 640; at.set([Math.atan2(x, y), Math.atan2(foot, d), clamp(Math.atan2(wideM, d), 0.04, 0.6), strength], i * 4); more.set([Math.atan2(foot + highM, d) - Math.atan2(foot, d), seed, green, clamp(0.12 + d / (p.reach * 7.5), 0.15, 0.6)], i * 4); };
  heaps.forEach((h, i) => { const d = Math.hypot(h.x, h.y); lay(i, h.x, h.y, h.wide, h.high, h.seed, soft(7400, 5600, d) * soft(700, 1500, d) * lerp(0.35, 1, dayTime) * soft(1, 0.8, signs.overcast), 0); });
  const w = signs.isleWay, d = signs.landAway + p.radius, hw = home.way, hd = home.away + WayPassage$.HomeRadius, low = Math.max(signs.cloud, signs.green * 0.92);
  lay(8, w.x * d, w.y * d, 1150, signs.cloud > 0.01 ? 900 : 380, 0.37, low, signs.green);
  lay(9, hw.x * hd, hw.y * hd, 1350, 1050, 0.71, home.cloud, 0);
  return { uHeap: at, uMore: more };
}

function farThings(eye) {
  const out = [], lay = (shape, way, d, strength) => { if (strength < 0.01) return; const r = [way.y, -way.x]; for (const [x, y, z, hue] of shape) out.push(way.x * (d - z) + r[0] * x, y, way.y * (d - z) + r[1] * x, ...hue, strength); };
  lay(homeShape, home.way, Math.max(home.away + 300, 340), home.land); lay(isleShape, signs.isleWay, Math.max(signs.landAway + p.radius * 0.4, 260), signs.land);
  if (home.fire > 0.02) { const w = home.way, d = home.away + 260, r = [w.y, -w.x], y = 9, big = clamp(d * 0.0045, 2.2, 9) * (0.9 + 0.1 * Math.sin(clock * 9)), v = (q, h, k) => out.push(w.x * d + r[0] * q, y + h, w.y * d + r[1] * q, 26 * k, 10 * k, 2.6 * k, home.fire); for (let i = 0; i < 6; i++) { const a = (i / 6) * 6.283, b = ((i + 1) / 6) * 6.283; v(0, 0, 1); v(Math.cos(a) * big, Math.sin(a) * big, 0.25); v(Math.cos(b) * big, Math.sin(b) * big, 0.25); } }
  if (signs.smoke > 0.02) { const w = signs.isleWay, d = signs.landAway + p.radius, r = [w.y, -w.x], lean = (signs.wind.x * r[0] + signs.wind.y * r[1]) * 0.12; for (let i = 0; i < 26; i++) { const y = 8 + i * 8, z = y + 9, x = lean * i * i * 0.05 * 8, x2 = lean * (i + 1) * (i + 1) * 0.05 * 8, a = 3 + i * 1.5, b = 3 + (i + 1) * 1.5, hue = [0.42, 0.42, 0.43, 0.55 * signs.smoke * (1 - i / 26)], v = (q, h) => out.push(w.x * d + r[0] * q, h, w.y * d + r[1] * q, ...hue); v(x - a, y); v(x + a, y); v(x2 + b, z); v(x - a, y); v(x2 + b, z); v(x2 - b, z); } }
  for (const [share, to, who] of [[signs.birds, p.isle, p.seed * 991 + p.number + 5], [home.birds, p.home, 77]]) {
    if (share < 0.05) continue;
    const flock = []; Flying(who, at2(s.at.x - to.x, s.at.y - to.y), to === p.home ? WayPassage$.HomeRadius : p.radius, clock * 1.6 + 5000, flock);
    for (const b of flock) {
      const x = b.at.x - (s.at.x - to.x), z = b.at.z - (s.at.y - to.y), d = Math.hypot(x, z); if (d > 950) continue;
      const g = Math.hypot(b.going.x, b.going.z) || 1, a = [b.going.x / g, b.going.z / g], r = [a[1], -a[0]], big = 0.8 * (1 + clamp(d - 40, 0, 900) / 190), flap = Math.sin(clock * 9 + b.beats * 40) * 0.5 * (Math.sin(clock * 0.9 + b.beats * 17) > -0.2 ? 1 : 0.12), y = b.at.y, hue = [0.10, 0.10, 0.12, share * soft(950, 600, d)], v = (l, f, h) => out.push(x + r[0] * l * big + a[0] * f * big, y + h * big, z + r[1] * l * big + a[1] * f * big, ...hue);
      for (const side of [-1, 1]) { v(0, 0.28, 0); v(0, -0.2, 0); v(side * 0.55, 0.1, 0.12 + flap * 0.5); v(side * 0.55, 0.22, 0.12 + flap * 0.5); v(side * 0.55, 0.0, 0.12 + flap * 0.5); v(side * 1.05, -0.12, flap); }
      v(0.07, 0.5, 0); v(-0.07, 0.5, 0); v(0, -0.45, 0);
    }
  }
  return new Float32Array(out);
}

const Flying = (who, eye, half, world, into) => SeaBirds$.Home_Int64_Vector2_Single_Double_ListOfOne_Single(BigInt(who), eye, half, world, into, 1);

function draws() {
  const dpr = Math.min(devicePixelRatio || 1, window.sharp ?? 1.5), w = Math.round(innerWidth * dpr), h = Math.round(innerHeight * dpr);
  if (canvas.width !== w || canvas.height !== h) { canvas.width = w; canvas.height = h; }
  gl.viewport(0, 0, w, h);
  const aspect = w / h, up = aspect > 1 ? 58 * Deg : 72 * Deg; tall = up; wide = aspect;
  const lay = raftLaid(), eye = through(lay, [me.x, Helm[1], me.z]), yaw = me.yaw * Deg, cp = Math.cos(me.pitch), own = [Math.sin(yaw) * cp, Math.sin(me.pitch), Math.cos(yaw) * cp], turnOnly = (v) => [0, 1, 2].map((i) => lay[i] * v[0] + lay[4 + i] * v[1] + lay[8 + i] * v[2]);
  const ahead = turnOnly(own), right = turnOnly([Math.cos(yaw), 0, -Math.sin(yaw)]), top = cross3(ahead, right), see = eyeMatrix(right, top, ahead, eye, up, aspect, 0.06, 9000), sunWay = signs.sunWay, sun = [sunWay.x, sunWay.y, sunWay.z];
  const list = waves(), blow = Math.hypot(signs.wind.x, signs.wind.y) || 1, line = lineNow(), common = { uSun: sun, uNight: signs.night, uOver: signs.overcast, uMoon: p.moon, uSee: see, uEye: eye, uSunSeen: signs.sun, uTime: clock % 1000, uSwell: [signs.swellToward.x, signs.swellToward.y], uFlow: flowNow(), uClock: clock % 100 };
  gl.disable(gl.BLEND); gl.disable(gl.CULL_FACE); gl.depthMask(true); gl.clear(gl.DEPTH_BUFFER_BIT | gl.COLOR_BUFFER_BIT); gl.enable(gl.DEPTH_TEST); gl.depthFunc(gl.LEQUAL);
  const heaped = heapUniforms();
  gl.useProgram(sky.p); told(gl, sky, { ...common, uRight: right, uUp: top, uAhead: ahead, uWide: [Math.tan(up / 2) * aspect, Math.tan(up / 2)], uDrift: drift, uBank: signs.northBank, ...heaped });
  gl.depthMask(false); gl.bindVertexArray(none); gl.drawArrays(gl.TRIANGLES, 0, 3);
  if (signs.star > 0.01 || signs.night > 0.05) {
    const lat = NightStars$.PoleStands(s.at.y), axis = (v) => { const q = NightStars$.ToWorld(v, signs.hour, lat); return [q.x, q.y, q.z]; };
    gl.enable(gl.BLEND); gl.blendFunc(gl.ONE, gl.ONE);
    gl.useProgram(star.p); told(gl, star, { ...common, uTurnX: axis(at3(1, 0, 0)), uTurnY: axis(at3(0, 1, 0)), uTurnZ: axis(at3(0, 0, 1)), uShown: soft(-0.05, -0.17, sun[1]) * (1 - 0.86 * soft(0.55, 0.85, signs.overcast)), uSize: (h / 900) * 1.5, uBank: signs.northBank, ...heaped });
    drawn(gl, starMesh, gl.POINTS); gl.disable(gl.BLEND);
  }
  gl.depthMask(true);
  refilled(gl, farMesh, farThings(eye)); gl.useProgram(far.p); told(gl, far, common); gl.depthMask(false); drawn(gl, farMesh); gl.depthMask(true);
  gl.useProgram(sea.p);
  told(gl, sea, { ...common, uFrom: [0, 0], uWave: new Float32Array(list.flat()), uPhase: new Float32Array(phases.flat()), uScroll: [scroll[0] % 4000, scroll[1] % 4000], uLine: line, uInStream: signs.stream, uReach: p.reach * lerp(1.5, 1, signs.overcast), uGo: [signs.wind.x / blow, signs.wind.y / blow] });
  drawn(gl, seaMesh);
  gl.useProgram(solid.p);
  const put = (m, at) => { told(gl, solid, { ...common, uLaid: at }); drawn(gl, m); }, on = (r, u, a, at) => { const q = through(lay, at); return laidAt(turnOnly(r), turnOnly(u), turnOnly(a), q); };
  gl.clear(gl.DEPTH_BUFFER_BIT);
  put(raftMesh, lay);
  const t = -held.helm * 0.42 + Math.sin(clock * 0.7) * 0.02; put(tillerMesh, on([Math.cos(t), 0, -Math.sin(t)], [0, 1, 0], [Math.sin(t), 0, Math.cos(t)], [0, 0.98, Rail.stern + 0.05]));
  for (const deg of pegsNow()) { const a = deg * Deg, dx = Math.sin(a), dz = Math.cos(a), far1 = Math.min(Math.abs(dx) > 1e-4 ? Rail.side / Math.abs(dx) : 99, dz > 1e-4 ? (Rail.bow - Helm[2]) / dz : dz < -1e-4 ? (Rail.stern - Helm[2]) / dz : 99); put(pegMesh, on([dz, 0, -dx], [0, 1, 0], [dx, 0, dz], [dx * far1, Rail.high + 0.035, Helm[2] + dz * far1])); }
  const blown = Math.atan2(signs.wind.x, signs.wind.y) - s.heading * Deg, bc = Math.cos(blown), bn = Math.sin(blown);
  put(ribbonMesh, on([bc, 0, -bn], [0, 1, 0], [bn, 0.06 * Math.sin(clock * 5), bc], [1.78, Rail.high + 0.62, 0.9]));
  if (s.friend && !friends?.other) { const t = 0.18; put(mateMesh, on([Math.cos(t), 0, -Math.sin(t)], [0, 1, 0], [Math.sin(t), 0, Math.cos(t)], [0.62, 0.05, -2.38])); put(armMesh, on([0.6, 0, -0.8], [0.45, 0.83, 0.34], [-0.66, -0.56, 0.5], [0.44, 1.38, -2.38])); }
  const o = friends?.other;
  if (o) {
    const [x, z] = o.stands, t = o.body[2] * Deg, r = [Math.cos(t), 0, -Math.sin(t)], a = [Math.sin(t), 0, Math.cos(t)], at = [x, 0.05, z], tip = o.points ? Math.max(o.body[3], 0.3) : -1.35, c = Math.cos(tip), n = Math.sin(tip), turn = (v) => [r[0] * v[0] + a[0] * v[2], v[1], r[2] * v[0] + a[2] * v[2]], hold = turn([0.21, 1.33, 0.02]);
    put(mateMesh, on(r, [0, 1, 0], a, at)); put(armMesh, on(r, turn([0, c, -n]), turn([0, n, c]), [x + hold[0], hold[1] + 0.05, z + hold[2]]));
  }
  if (held.board) {
    const flat = Math.atan2(ahead[0], ahead[2]), at = [eye[0] + Math.sin(flat) * 0.40, eye[1] - 0.285, eye[2] + Math.cos(flat) * 0.40], north = (s.heading + held.turn) * Deg, r = [Math.cos(north), 0, -Math.sin(north)], a = [Math.sin(north), 0, Math.cos(north)];
    refilled(gl, boardMesh, board(WayTools$.Pin, WayTools$.Rim, WayTools$.DayLine(NightStars$.HomeLatitude, WayTools$.Pin), notchesNow())); gl.clear(gl.DEPTH_BUFFER_BIT);
    put(boardMesh, laidAt(r, [0, 1, 0], a, at)); put(handMesh, laidAt([Math.cos(flat), 0, -Math.sin(flat)], [0, 1, 0], [Math.sin(flat), 0, Math.cos(flat)], [at[0] - Math.sin(flat) * 0.10, at[1] - 0.012, at[2] - Math.cos(flat) * 0.10]));
    if (signs.sun > 0.15 && sun[1] > 0.03) {
      const end = WayTools$.ShadowEnd(sunWay, WayTools$.Pin), l = Math.hypot(end.x, end.y), reach = Math.min(l, WayTools$.Rim * 0.985), d = [end.x / l, end.y / l], n = [d[1], -d[0]], y = 0.0022, dark = lerp(0.24, 0.05, signs.sun), hue = [0.66 * dark, 0.5 * dark, 0.36 * dark, 0], v = (f, q) => [d[0] * f + n[0] * q, y, d[1] * f + n[1] * q, 0, 1, 0, ...hue];
      refilled(gl, shadeMesh, new Float32Array([...v(0, 0.0036), ...v(0, -0.0036), ...v(reach, -0.0024), ...v(0, 0.0036), ...v(reach, -0.0024), ...v(reach, 0.0024)]));
      put(shadeMesh, laidAt([1, 0, 0], [0, 1, 0], [0, 0, 1], at));
    }
  }
}

function flowNow() { return Math.sign(p.currents.StreamWay_Vector2(s.at).x) || 1; }

function lineNow() {
  const across = p.belts.Across(s.at), off = (across - Math.floor(across) - 0.5) * p.belts.width, line = off - Math.sign(off) * by.streamLine, e = 60, lean = (p.belts.Edge(s.at.x + e) - p.belts.Edge(s.at.x - e)) / (2 * e);
  return [-line, lean, off > 0 ? -1 : 1];
}

let last = 0, still = false;
function frame(now) {
  const dt = clamp((now - last) / 1000, 0, 0.05); last = now;
  if (!still) { if (!ended && !document.hidden) steps(dt); draws(); }
  requestAnimationFrame(frame);
}

for (const at of Places) { const b = document.createElement('button'); b.textContent = at.name; b.dataset.id = at.id; b.onclick = () => { opens(at); canvas.focus(); }; $('places').append(b); }
$('together').onclick = async () => { sound.begin(); if (friends || !rooms) return; const room = await rooms.join('finding-the-way').catch(() => null); if (!room) { $('met').textContent = 'The page could not reach anybody just now.'; return; } friends = new Aboard(room, () => ({ body: [me.x, me.z, me.yaw, me.pitch], raft: [p.seed, p.number, s.at.x, s.at.y, s.heading, s.seconds, s.run, moored ? 1 : 0], pegs: held.pegs, notches: held.notches, cut: held.cut, board: held.board ? held.turn : null })); $('together').hidden = true; meets(); canvas.focus(); };
let rooms = null;
window.claude?.use?.('room').then((found) => { rooms = found; $('two').hidden = !found; }).catch(() => {});
for (const id in does) $(id).onclick = () => { sound.begin(); does[id](); canvas.focus(); };
$('again').onclick = () => opens({ ...Places[0], seed: p.seed, number: p.number, at: null, look: p.bearing });
$('other').onclick = () => { const next = WayPassage$.make(p.seed + 1, (p.number + 3) % 6); opens({ ...Places[0], seed: next.seed, number: next.number, at: null, look: next.bearing }); };
const Said = { KeyB: 'board', KeyP: 'cut', KeyF: 'friend', KeyG: 'point', KeyT: 'helm', Space: 'sit' };
addEventListener('keydown', (e) => {
  if (ended || e.ctrlKey || e.metaKey || e.altKey) return;
  if (['Space', 'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown'].includes(e.code)) e.preventDefault();
  sound.begin(); keys.add(e.code);
  if (e.repeat) return;
  if (Said[e.code]) does[Said[e.code]]();
  if (e.code === 'KeyH') document.body.classList.toggle('bare');
});
addEventListener('keyup', (e) => keys.delete(e.code)); addEventListener('blur', () => keys.clear());
let drag = null;
canvas.addEventListener('pointerdown', (e) => { drag = [e.clientX, e.clientY]; canvas.setPointerCapture(e.pointerId); sound.begin(); if (e.pointerType === 'touch') document.body.classList.add('touch'); });
canvas.addEventListener('pointermove', (e) => { if (!drag) return; const k = (tall / innerHeight) * 1.15; me.yaw = wrap(me.yaw - ((e.clientX - drag[0]) * k) / Deg); me.pitch = clamp(me.pitch + (e.clientY - drag[1]) * k, -1.35, 1.45); drag = [e.clientX, e.clientY]; });
for (const n of ['pointerup', 'pointercancel']) canvas.addEventListener(n, () => { drag = null; });
for (const [id, key] of [['left', 'ArrowLeft'], ['right', 'ArrowRight']]) { $(id).addEventListener('pointerdown', (e) => { e.preventDefault(); keys.add(key); }); for (const n of ['pointerup', 'pointerleave', 'pointercancel']) $(id).addEventListener(n, () => keys.delete(key)); }
if (matchMedia('(pointer: coarse)').matches) document.body.classList.add('touch');

window.way = { line: () => lineNow(), get friends() { return friends; }, follows,
  still(on = true) { still = on; }, opens(id) { opens(typeof id === 'string' ? Places.find((q) => q.id === id) : id); }, does, me, held, keys, draws,
  runs(seconds, each = 1 / 30) { for (let t = 0; t < seconds && !ended; t += each) steps(each); draws(); },
  get now() { return { heading: s.heading, at: [s.at.x, s.at.y], seconds: s.seconds, run: s.run, signs, home, ended, length: p.length, bearing: p.bearing, moored }; },
};
opens(Places.find((q) => `#${q.id}` === location.hash) ?? Places[0]);
requestAnimationFrame(frame);
