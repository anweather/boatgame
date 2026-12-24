// The black river, to go down on one's own raft: the water, the raft's touch on rock, the crew's two hands and the body ashore are the game's own rules (rules.js); this file is the eyes, what the hands look like, what floats and sprays, and the friends on the same raft.
import { BlackRiver$, BodyAsks$, PassageBody$, PassageRock$, PassageWalker$, RiverCrew$, RiverLamp$, RiverPilot$, RiverRaft$, RiverRun$, Vector3$ } from './rules.js';
import { River, Still, unpacked } from './river.js';
import { bodyOf, facesOf, furled, lantern, mastAt, onDeck, paddle, pole, times } from './raft.js';
import { Shapes, handed, luck, torch as stick } from './cave/tubes.js';
import { person } from './looks.js';
import { Heard } from './heard.js';
import * as theirs from './walk/shaders.js';
import { linked, program } from './walk/gl.js';
import { Crowd, Figure, Folk } from './walk/people.js';
import { Friend } from './walk/friends.js';
import { Aboard } from './aboard.js';

const RiverHeld = { Nothing: 0, Lamp: 1, Pole: 2, Paddle: 3, Rope: 4 }, RiverWhere = { Aboard: 0, Ashore: 1, Swims: 2 }, RiverDoes = { Nothing: 0, Poles: 1, Fends: 2, Strokes: 3, PressesTheRoof: 4, PushesTheWall: 5, HoldsTheLine: 6, LowersTheMast: 7, BlowsTheEmber: 8, Reaches: 9 };
const Burns = 660, Strong = 5, $ = (id) => document.getElementById(id), canvas = $('view'), debug = location.hash.includes('debug');
const gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance', preserveDrawingBuffer: !!window.keepsPicture });
const vec = Vector3$.make_Single_Single_Single, v3 = (a) => vec(a[0], a[1], a[2]), arr = (v) => [v.x, v.y, v.z], add = (a, b, k = 1) => a.map((v, i) => v + b[i] * k), clamp = (v, a, b) => Math.max(a, Math.min(b, v)), mix = (a, b, t) => a + (b - a) * t, far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]), unit = (v) => v.map((x) => x / (Math.hypot(...v) || 1));
const rock = PassageRock$.make(BlackRiver$.Make()), run = RiverRun$.make(rock, BlackRiver$.Rivers), raft = RiverRaft$.make(run, BlackRiver$.Begin, 1.05), lamp = RiverLamp$.fresh(), crew = RiverCrew$.make(raft, lamp, vec(0, 0, -0.7)), mates = [crew];
const state = { yaw: 1.45, pitch: 0.02, keys: new Set(), left: false, right: false, walking: false, clock: 0, exposure: 1, touch: 0, torch: 0, frame: 16, scale: 1, bob: 0, shake: 0, seconds: 0, drops: 0, told: new Set(), lean: [0, 0, 0], roll: 0, swing: [0, 0], swung: [0, 0] };
let river, crowd, folk, heard, together, marks, deck;

function hint(name, text, long = 6) {
  if (state.told.has(name) || state.film) return;
  state.told.add(name);
  $('hint').textContent = text;
  $('hint').classList.add('on');
  clearTimeout(hint.t);
  hint.t = setTimeout(() => $('hint').classList.remove('on'), long * 1000);
}

const dayAt = (x, y) => (x < -64 ? 1 : x < 6 ? clamp(0.55 * Math.exp(-(x + 64) / 11) - 0.002, 0, 1) : 0) * (y < 1 && x < 0 ? 0.3 : 1);
const wayOf = (yaw, pitch) => [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)];
const airAt = (p) => rock.Air(p[0], p[1], p[2]), aboard = (c) => c.where === RiverWhere.Aboard, has = (c, what) => c.left === what || c.right === what;

function arm(s, shoulder, wrist, way, up, grips, mirrored, thin = 0.68) {
  const middle = add(shoulder.map((v, i) => (v + wrist[i]) / 2), [0, -0.07, 0]), cuff = add(wrist, unit(add(middle, wrist, -1)), 0.085), bent = (t) => shoulder.map((v, i) => v * (1 - t) ** 2 + 2 * middle[i] * t * (1 - t) + cuff[i] * t * t);
  s.tube([0, 0.2, 0.4, 0.6, 0.8, 0.95, 1].map(bent), [0.066, 0.063, 0.057, 0.052, 0.045, 0.042, 0.032].map((v) => v * (thin + 0.18)), [0.2, 0.17, 0.13, 0.02], 16, 0.92);
  s.tube([cuff, add(wrist, unit(add(cuff, wrist, -1)), 0.03), wrist], [0.027, 0.0245, 0.025], [0.42, 0.27, 0.18, 0.15], 14);
  return handed(s, wrist, way, up, grips, mirrored);
}

function asked() {
  const k = state.keys, a = BodyAsks$.fresh();
  a.ahead = (k.has('KeyW') || k.has('ArrowUp') ? 1 : 0) - (k.has('KeyS') || k.has('ArrowDown') ? 1 : 0) + (state.thumb?.[1] ?? 0);
  a.side = (k.has('KeyD') || k.has('ArrowRight') ? 1 : 0) - (k.has('KeyA') || k.has('ArrowLeft') ? 1 : 0) + (state.thumb?.[0] ?? 0);
  a.yaw = state.yaw;
  a.pitch = state.pitch;
  a.jump = k.has('Space');
  a.left = state.left;
  a.right = state.right;
  if (!aboard(crew) && !a.left && !a.right && a.ahead > 0 && facesHold()) a.left = true;
  return a;
}

function facesHold() {
  if (crew.body.holds) return true;
  const p = arr(crew.body.at), w = wayOf(state.yaw, 0);
  return river.said.holds.some((h) => {
    const y = clamp(p[1] + 1.2, h.from[1], h.to[1]), t = (y - h.from[1]) / (h.to[1] - h.from[1]), at = h.from.map((v, i) => v + (h.to[i] - v) * t), flat = Math.hypot(at[0] - p[0], at[2] - p[2]);
    if (p[1] > h.to[1] - 1) return flat < 1.5 && (w[0] * (at[0] - p[0]) + w[2] * (at[2] - p[2])) / flat > 0.6 && state.pitch < -0.3;
    return flat < 0.9 && w[0] * h.outward[0] + w[2] * h.outward[2] < -0.5;
  });
}

function onFoot(dt) {
  if (!lamp.lost) return;
  const at = arr(crew.body.at), near = marks.find((m) => m.mark === 'Torches' && far(m.at, at) < 1.6);
  if (near && state.torch < Burns * 0.6 && !crew.body.swims) state.torch = Burns;
  if (crew.body.under) state.torch = 0;
  if (state.torch > 0) state.torch = Math.max(0, state.torch - dt);
}

function step(dt) {
  state.clock += dt;
  if (state.walking) {
    state.seconds += dt;
    let a;
    if (state.film) {
      a = state.film.Asks(dt);
      const looks = state.nods?.(state.clock) ?? [0, 0], quick = 1 - Math.exp(-dt * 5);
      const off = ((((a.yaw + looks[0] - state.yaw + Math.PI) % (Math.PI * 2)) + Math.PI * 2) % (Math.PI * 2)) - Math.PI;
      state.yaw += off * quick;
      state.pitch += (a.pitch + looks[1] - state.pitch) * quick;
    } else a = asked();
    const was = crew.body.gone, x = crew.on.x, z = crew.on.z;
    together?.before(dt);
    crew.Step(dt, a);
    for (const m of mates) if (m !== crew && m.asks) m.Step(dt, m.asks);
    if (together?.leads ?? true) raft.Step(dt);
    else together.follows(dt);
    state.bob += aboard(crew) ? Math.hypot(crew.on.x - x, crew.on.z - z) * 4.6 : (crew.body.gone - was) * (crew.body.high < 1.1 ? 7 : 4.4);
    onFoot(dt);
    says();
  } else if (!state.pose) raft.clock += dt;
  if (raft.knocked > 0.6 && raft.knocked > (state.felt ?? 0)) state.shake = raft.knocked;
  state.felt = raft.knocked;
  state.shake *= Math.exp(-dt * 4);
  if (raft.falls > 0 && !state.fell) {
    state.fell = true;
    setTimeout(() => ($('dark').style.opacity = 1), 1100);
    setTimeout(() => ($('dark').style.opacity = 0), 3600);
  }
  floats(dt);
}

function says() {
  const here = state.place, x = raft.at.x;
  if (state.seconds > 1.5) hint('begin', 'Look at a thing and press: your hand takes it. What it holds decides what it does.', 8);
  if (state.seconds > 7 && raft.mast > 0 && !raft.mastBroken) hint('mast', 'The mast is taller than that hole. Look at it and hold with both hands.', 8);
  if (raft.pinned && crew.high < 1) hint('low', 'Press the roof with your hands.', 6);
  if (!lamp.lit && !lamp.lost && raft.whiteHere < 0.1) hint('dark', 'The ember still glows in its pot.', 7);
  if (lamp.lost && crew.where === RiverWhere.Ashore) hint('foot', 'Half a raft. From here one walks.', 7);
  if (x > 333 && !state.town) {
    state.town = true;
    hint('town', 'So somebody does live here.', 9);
  }
  if (x > 409 && !state.over) {
    state.over = true;
    $('end').classList.add('on');
  }
  return here;
}

const flecks = Array.from({ length: 170 }, (_, i) => ({ at: [1e9, 0, 0], turn: luck(i, 1) * 6, size: 0.05 + 0.17 * luck(i, 2) ** 2, salt: luck(i, 3), age: luck(i, 4) * 30, way: null }));
const sticks = Array.from({ length: 18 }, (_, i) => ({ at: [-98 + luck(i, 5) * 30, 4, -106 + luck(i, 6) * 22], turn: luck(i, 7) * 6, long: 0.25 + luck(i, 8) * 0.8, salt: i }));
const puffs = Array.from({ length: 130 }, (_, i) => ({ age: 9, life: 1, i })), drops = Array.from({ length: 190 }, (_, i) => ({ at: [1e9, 0, 0], i }));
const foamy = (x) => (x < -56 ? 1 : x > 100 && x < 172 ? 0.8 : 0.22);

function floats(dt) {
  const eye = state.eyeNow ?? [-104, 5.6, -97], y = raft.at.y;
  state.turn = ((state.turn ?? 0) + 1) % 12;
  const drift = (f, i) => {
    if (i % 12 === state.turn || !f.way) {
      const c = run.Current(f.at[0], y, f.at[2]);
      f.way = [c.x, c.y];
      f.level = run.Level(f.at[0], y, f.at[2]);
      f.white = run.White(f.at[0], y, f.at[2]);
    }
    const x = f.at[0] + (f.way?.[0] ?? 0) * dt, z = f.at[2] + (f.way?.[1] ?? 0) * dt;
    if (rock.Air(x, f.at[1], z) > 0.12) [f.at[0], f.at[2]] = [x, z];
    if (f.level > -900) f.at[1] = f.level;
    f.turn += dt * 0.12 * Math.sin(i);
  };
  flecks.forEach((f, i) => {
    f.age += dt;
    if (Math.hypot(f.at[0] - eye[0], f.at[2] - eye[2]) > 24 || f.age > 60) {
      if (i % 12 !== state.turn) return void (f.at[0] = 1e9);
      const a = luck(i + Math.floor(state.clock * 3), 11) * 6.283, r = 3 + 19 * Math.sqrt(luck(i + Math.floor(state.clock * 5), 12)), x = eye[0] + Math.cos(a) * r, z = eye[2] + Math.sin(a) * r, level = run.Level(x, y, z);
      if (level < -900 || rock.Air(x, level, z) < 0.15 || luck(i, 13) > foamy(x)) return void (f.at[0] = 1e9);
      Object.assign(f, { at: [x, level, z], level, age: 0, way: null });
    }
    drift(f, i);
  });
  sticks.forEach((s, i) => {
    drift(s, i);
    if (s.at[0] > eye[0] + 45 || s.at[0] < eye[0] - 60) s.at = eye[0] < -50 ? [-116 + luck(i, Math.floor(state.clock)) * 20, 4, -108 + luck(i, 6) * 26] : [eye[0] + 12 * (luck(i, 9) - 0.6), y, eye[2] + 4 * (luck(i, 10) - 0.5)];
  });
  const whiteAt = (x, z) => run.White(x, y, z);
  for (const p of puffs) {
    p.age += dt;
    if (p.age < p.life) {
      p.at = [p.at[0] + p.vel[0] * dt, p.at[1] + p.vel[1] * dt, p.at[2] + p.vel[2] * dt];
      p.vel[1] -= dt * p.falls;
      continue;
    }
    if (p.i % 6 !== state.turn % 6) continue;
    const l = (k) => luck(p.i + Math.floor(state.clock * 7) * 0.13, k), fall = Math.hypot(eye[0] - 163, eye[2] + 40);
    if (fall < 26 && p.i % 2) Object.assign(p, { at: [160 + 7 * l(1), eye[1] > 0 && p.i % 4 === 1 ? 2.8 + l(2) : -4.9, -43 + 5 * l(3)], vel: [(l(4) - 0.5) * 1.2, 0.6 + 1.6 * l(5), (l(6) - 0.3) * 1.4], age: 0, life: 1.5 + 2.5 * l(7), size: 0.5 + 1.4 * l(8), thick: 0.12, falls: 0.25 });
    else {
      const x = eye[0] + (l(1) - 0.5) * 12, z = eye[2] + (l(2) - 0.5) * 12, w = whiteAt(x, z);
      if (w > 0.35 && l(3) < w && airAt([x, y, z]) > 0.1) Object.assign(p, { at: [x, run.Level(x, y, z) + 0.05, z], vel: [run.Current(x, y, z).x * 0.6, 0.9 + 1.5 * l(5), run.Current(x, y, z).y * 0.6], age: 0, life: 0.5 + 0.7 * l(7), size: 0.08 + 0.2 * l(8), thick: 0.32, falls: 5 });
    }
  }
  const rain = eye[0] > 224 && eye[0] < 272 && eye[1] < 14;
  for (const d of drops) {
    if (!rain) d.at[0] = 1e9;
    else if (d.at[0] > 1e8 || d.at[1] < y || Math.hypot(d.at[0] - eye[0], d.at[2] - eye[2]) > 9.5) {
      const l = (k) => luck(d.i + Math.floor(state.clock * 11) * 0.17, k), r = 9 * Math.sqrt(l(1)), a = l(2) * 6.283;
      d.at = [eye[0] + r * Math.cos(a), y + 7 * l(3) + (d.at[0] > 1e8 ? 0 : 5), eye[2] + r * Math.sin(a)];
    } else d.at[1] -= 8.5 * dt;
  }
}

function speckled() {
  const d = river.specks.data, all = [];
  for (const f of flecks) if (f.at[0] < 1e8) all.push([f.at[0], f.at[1] + run.Wave(f.at[0], f.at[2], f.white ?? 0, state.clock) + 0.01, f.at[2], f.size, 0, f.salt, f.turn, Math.min(1, f.age * 0.7) * 0.8]);
  for (const p of puffs) if (p.age < p.life) all.push([...p.at, p.size * (0.6 + p.age / p.life), 1, 0, 0, p.thick * (1 - p.age / p.life) * Math.min(1, p.age * 8)]);
  for (const p of drops) if (p.at[0] < 1e8) all.push([...p.at, 0.1, 2, 0, 0, 0.3]);
  all.slice(0, 900).forEach((s, i) => d.set(s, i * 8));
  river.specks.count = Math.min(all.length, 900);
}

function drawnHands(c, eye, f, r, u, s, own) {
  const at = (x, y, z) => add(add(add(eye, r, x), u, y), f, z), sway = Math.sin(state.bob) * 0.012, swing = 0.5 - 0.5 * Math.cos(c.beat * Math.PI * 2), flat = unit([f[0], 0, f[2]]), level = [0, 1, 0], arms = (shoulder, wrist, way, up, grips, m, thin) => own && arm(s, shoulder, wrist, way, up, grips, m, thin ?? 0.68);
  if (has(c, RiverHeld.Pole)) {
    const works = c.does === RiverDoes.Poles || c.does === RiverDoes.Fends, tip = works || c.does === RiverDoes.Reaches ? arr(c.tip) : null, hand = tip ? at(0.24, -0.3 - 0.12 * swing, 0.42) : at(0.3 + sway, -0.42, 0.3), way = tip ? unit(add(hand, tip, -1)) : unit(add(add(flat, r, -0.16), level, 0.1)), low = tip ?? add(hand, way, -1.5), top = add(low, way, RiverCrew$.PoleLong);
    pole(s, top, low);
    const lower = add(hand, way, tip ? -0.32 : 0.35);
    arms(at(0.3, -0.6, 0), add(hand, way, 0.02), tip ? add(f, r, -0.9) : add(f, level, -0.6), way, 1, -1);
    arms(at(-0.3, -0.6, 0), lower, tip ? add(f, r, 0.9) : add(f, r, 0.8), way, 1, 1);
  } else if (has(c, RiverHeld.Paddle)) {
    const works = c.does === RiverDoes.Strokes, t = c.beat * Math.PI * 2, top = works ? at(0.1 - 0.08 * swing, -0.3 - 0.07 * swing, 0.46) : at(-0.2, -0.46, 0.36), low = works ? at(0.55, -1.3 - 0.12 * Math.sin(t) * (Math.cos(t) > 0 ? -1 : 1), 0.55 + 0.45 * Math.cos(t)) : at(0.5, -0.66, 0.8), way = unit(add(low, top, -1));
    paddle(s, top, way, r);
    arms(at(-0.3, -0.55, 0), add(top, f, -0.05), add(f, r, 0.5), u, 1, 1);
    arms(at(0.32, -0.6, 0), add(top, way, 0.62), add(f, r, -0.5), way, 1, -1);
  }
  let shown = null;
  for (const [held, m] of [[c.left, -1], [c.right, 1]]) {
    if (held === RiverHeld.Lamp) {
      shown = arr(c.LampAt());
      lantern(s, shown, lamp.lit);
      arms(at(0.32 * m, -0.62, 0), add(add(shown, level, 0.215), f, -0.1), add(f, level, -0.12), level, 1.05, -m);
    } else if (held === RiverHeld.Rope) {
      const h = at(0.24 * m, -0.34, 0.4), post = arr(raft.Out(0, 0.35, -1.78)), n = 14;
      s.tube(Array.from({ length: n + 1 }, (_, i) => h.map((v, k) => v + ((post[k] - v) * i) / n - (k === 1 ? Math.sin((i / n) * Math.PI) * 0.5 : 0))), 0.014, [0.42, 0.31, 0.17, 0.05], 6);
      for (let k = 0; k < 3; k++) s.tube(Array.from({ length: 11 }, (_, i) => add(add(add(h, r, 0.1 * Math.cos(i * 0.63) + 0.02 * k), level, -0.1 + 0.13 * Math.sin(i * 0.63)), f, 0.02 * k)), 0.013, [0.42, 0.31, 0.17, 0.05], 6);
      arms(at(0.3 * m, -0.62, 0), h, f, u, 1, -m);
    } else if (held === RiverHeld.Nothing && (c.does >= RiverDoes.PressesTheRoof && c.does <= RiverDoes.LowersTheMast)) {
      const line = c.does === RiverDoes.HoldsTheLine, mast = c.does === RiverDoes.LowersTheMast, up = c.does === RiverDoes.PressesTheRoof, on = mast ? arr(raft.Out(0.1 * m, Math.min(1.5, 1.15 + 0.12 * m) * raft.mast + 0.2, 1.4 - 0.9 * (1 - raft.mast))) : up ? [0, 1, 2].map((i) => (i === 1 ? c.hold.y - 0.03 : eye[i] + flat[i] * (0.46 + 0.1 * Math.sin(c.beat * 6.283 + m)) + r[i] * 0.21 * m)) : add(add(arr(c.hold), line ? unit([BlackRiver$.LineTo.x - BlackRiver$.LineFrom.x, 0, BlackRiver$.LineTo.z - BlackRiver$.LineFrom.z]) : r, (line ? 0.2 : 0.17) * m), f, up ? 0.12 * Math.sin(c.beat * 6.283 + m) : 0);
      const reach = add(on, up ? add([0, -0.03, 0], flat, -0.08) : add([0, 0, 0], f, -0.09));
      arms(up ? at(0.27 * m, -0.24, -0.12) : at(0.26 * m, -0.4, 0.02), reach, up ? add(add(flat, level, 0.22), r, -0.14 * m) : add(f, level, 0.2), up ? [0, -1, 0] : line ? level : u, up ? 0.16 : 0.95, up ? m : -m);
    }
  }
  if (c.does === RiverDoes.BlowsTheEmber) state.blows = c.lamp.blown;
  if (own && lamp.lost && state.torch > 0) {
    const wrist = at(0.3 + sway, -0.36, 0.5), way = unit(add(add(u, f, 0.3), r, 0.12)), foot = add(wrist, way, -0.12);
    shown = stick(s, foot, way, clamp(state.torch / Burns, 0, 1));
    arm(s, at(0.34, -0.7, 0.02), add(add(wrist, r, 0.045), f, -0.085), add(f, r, -1.2), way, 1.05, -1);
  }
  if (own && c.where === RiverWhere.Swims) for (const m of [-1, 1]) {
    const t = state.bob * 0.55 + state.clock * 2, x = 0.2 + 0.24 * Math.max(0, Math.sin(t));
    arm(s, at(0.24 * m, -0.4, -0.05), at(x * m, -0.2, 0.38 + 0.2 * Math.cos(t)), add(f, r, 0.35 * m * Math.sin(t)), u, 0.15, -m);
  }
  if (own && c.body.holds) {
    const h = c.body.holds, on = clamp((c.body.at.y + (state.pitch < -0.3 ? 1.12 : 1.78) - h.from.y) / (h.to.y - h.from.y), 0, 1), out = arr(h.outward), step_ = Math.floor(c.body.climbed / 0.45), to = [mix(h.from.x, h.to.x, on), mix(h.from.y, h.to.y, on) + (step_ % 2) * 0.08, mix(h.from.z, h.to.z, on)];
    arm(s, at(-0.34, -0.62, -0.1), add(add(to, out, 0.1), [0, -0.1, 0]), [-out[0] * 0.5, 0.85, -out[2] * 0.5], out, 0.9, 1, 0.68);
  }
  return shown;
}

function lookAt(dt) {
  if (state.pose) return { eye: state.pose.eye, yaw: state.pose.yaw, pitch: state.pose.pitch, roll: state.pose.roll ?? 0 };
  const e = arr(crew.Eye), walks = Math.sin(state.bob * 2) * 0.012;
  e[1] += walks + state.shake * 0.05 * Math.sin(state.clock * 31);
  if (aboard(crew)) state.eyeY = undefined;
  else {
    state.eyeY = state.eyeY === undefined || Math.abs(state.eyeY - e[1]) > 1.2 ? e[1] : state.eyeY + (e[1] - state.eyeY) * (1 - Math.exp(-dt * 14));
    e[1] = state.eyeY;
  }
  const turn = state.yaw - raft.yaw, sway = aboard(crew) ? -raft.lean * Math.cos(turn) * 0.7 - raft.dip * Math.sin(turn) * 0.5 + state.shake * 0.03 * Math.sin(state.clock * 27) : crew.body.turned * 0.09;
  state.roll += (sway - state.roll) * (1 - Math.exp(-dt * 8));
  const nod = aboard(crew) ? -raft.dip * Math.cos(turn) * 0.45 + raft.lean * Math.sin(turn) * 0.4 : 0;
  return { eye: e, yaw: state.yaw, pitch: state.pitch + nod, roll: state.roll };
}

const foams = (() => {
  let sum = 0;
  const from = {};
  for (const name of BlackRiver$.RightWay) {
    from[name] = sum;
    if (name === 'the bay') from[BlackRiver$.Loud] = sum + run.LongOf(run.ArmNamed(name));
    sum += run.LongOf(run.ArmNamed(name));
  }
  const out = [];
  for (const s of BlackRiver$.Signs) if (s.kind === 0) {
    const d = BlackRiver$.Dangers.find((x) => x.name === s.of), on = from[d.way];
    if (d.way === BlackRiver$.Loud) out.push([on + s.from, on, 0.9, 0], [on + 1000, on + 1000 + s.till, 1, 0]);
    else out.push([on + s.from, on + s.till, 0.95, 0]);
  }
  while (out.length < 6) out.push([0, 0, 0, 0]);
  return new Float32Array(out.slice(0, 6).flat());
})();

function friendsNow(dt, s, torches, flames) {
  const all = [];
  for (const { figure, mate } of together?.shown(dt) ?? []) {
    all.push(figure);
    if (!mate) continue;
    const eye = arr(mate.Eye), f = wayOf(mate.yaw, 0), r = [f[2], 0, -f[0]], held = drawnHands(mate, eye, f, r, [0, 1, 0], s, false);
    const reach = has(mate, RiverHeld.Pole) || has(mate, RiverHeld.Paddle) ? [add(add(eye, f, 0.35), [0, -0.25, 0]), add(add(add(eye, f, 0.3), r, 0.25), [0, -0.7, 0])] : mate.does >= RiverDoes.PressesTheRoof && mate.does <= RiverDoes.LowersTheMast ? [add(arr(mate.hold), r, -0.17), add(arr(mate.hold), r, 0.17)] : [null, held];
    figure.reaches = reach;
  }
  for (const p of state.pose?.crowd ?? []) all.push(p);
  return all;
}

function frame(dt) {
  const look = lookAt(dt), { eye } = look, way = wayOf(look.yaw, look.pitch), r = [Math.cos(look.yaw), 0, -Math.sin(look.yaw)], u = [way[1] * r[2] - way[2] * r[1], way[2] * r[0] - way[0] * r[2], way[0] * r[1] - way[1] * r[0]], up = [0, 1, 0].map((v, i) => v + r[i] * Math.tan(look.roll));
  state.eyeNow = eye;
  const flicker = 0.94 + 0.04 * Math.sin(state.clock * 9.7) * Math.sin(state.clock * 5.1) + 0.02 * Math.sin(state.clock * 23), torches = [], flames = [], s = new Shapes(), gear = new Shapes(), show = !state.pose || state.pose.hands;
  if (show) drawnHands(crew, eye, way, r, u, s, true);
  const people = friendsNow(dt, gear, torches, flames), body = bodyOf(raft);
  if (lamp.hangs) {
    const c = Math.cos(raft.yaw), s_ = Math.sin(raft.yaw), was = state.gone ?? [raft.vel.x, raft.vel.y], pull = [raft.vel.x - was[0], raft.vel.y - was[1]], t = Math.min(dt, 0.05), push = [c * pull[0] - s_ * pull[1], s_ * pull[0] + c * pull[1]];
    state.gone = [raft.vel.x, raft.vel.y];
    [raft.lean * 0.5, raft.dip * 0.5].forEach((rest, k) => {
      state.swung[k] += ((rest + (k ? 0.05 : 0.03) * Math.sin(state.clock * (k ? 0.83 : 1.07)) * (0.4 + Math.min(1, Math.hypot(...was))) - state.swing[k]) * 34 - state.swung[k] * 0.9) * t - push[k] * 0.35;
      state.swing[k] = clamp(state.swing[k] + state.swung[k] * t, -0.16, 0.16);
    });
  }
  const lit = lamp.lost ? (state.torch > 0 ? arr(vec(0, 0, 0)) : null) : lamp.lit ? arr(lamp.holder ? crew.LampAt() : lamp.hangs ? raft.Out(0.95 + state.swing[0], 0.36, 1.75 + state.swing[1]) : lamp.On(raft)) : null;
  if (lamp.lost && state.torch > 0) {
    const wrist = [0, 1, 2].map((i) => eye[i] + r[i] * 0.36 + u[i] * 0.02 + way[i] * 0.62);
    torches.push([...wrist, 3.4 * flicker]);
    flames.push({ foot: add(wrist, [0, 1, 0], -0.1), lean: [-crew.body.vel.x * 0.2, 0, -crew.body.vel.z * 0.2], strong: 3, size: 1.7 });
  } else if (lit) {
    const wind = raft.vel;
    torches.push([lit[0], lit[1] + 0.01, lit[2], Strong * flicker * mix(1, 0.2, clamp((eye[0] - 279) / 22, 0, 1))]);
    flames.push({ foot: add(lit, [0, 1, 0], -0.05), lean: [-wind.x * 0.12, 0, -wind.y * 0.12], strong: 1, size: 0.85 });
  }
  if (!raft.half) {
    const e = arr(raft.Out(-0.38, 0.3, 1.6));
    torches.push([...e, 0.09 * (1 + 0.3 * Math.sin(state.clock * 1.9)) * (crew.does === RiverDoes.BlowsTheEmber ? 4 : 1)]);
  }
  for (const m of marks) if (m.mark === 'Torches' && far(m.at, eye) < 24) {
    const p = [m.at[0] + 0.42, m.at[1] + 0.12, m.at[2] + 0.1];
    torches.push([...p, 0.14 * flicker]);
    flames.push({ foot: p, lean: [0, 0, 0], strong: 0.35, size: 0.8 });
  }
  const day = dayAt(eye[0], eye[1]), dark = !lit && day < 0.02 && eye[0] < 318, glow = clamp((eye[0] - 306) / 26, 0, 1);
  state.touch += ((dark ? 0.05 : 0) - state.touch) * (1 - Math.exp(-dt / (dark ? 5 : 0.5)));
  const close = lit ? clamp(0.5 + 0.16 * Math.min(airAt(eye), 6) + 0.1 * far(lit, eye), 0.55, 1.6) : 1, wants = day > 0.25 ? mix(4, 0.95, Math.sqrt(day)) : mix(mix(6.8, 4, clamp(day * 4, 0, 1)) * close, 7, glow);
  state.exposure = state.pose ? wants : state.exposure + (wants - state.exposure) * (1 - Math.exp(-dt / (wants > state.exposure ? 2.2 : 0.4)));
  const soot = river.said.soot.filter((p) => far(p, eye) < 16).sort((a, b) => far(a, eye) - far(b, eye)).slice(0, 10), near = [torches[0], ...torches.slice(1).sort((a, b) => far(a, eye) - far(b, eye))].filter(Boolean).slice(0, 4);
  while (near.length < 4) near.push([0, 0, 0, 0]);
  river.fill(river.held, s);
  for (const st of sticks) if (far(st.at, eye) < 40) {
    const c = Math.cos(st.turn) * st.long * 0.5, d = Math.sin(st.turn) * st.long * 0.5, q = add(st.at, [0, run.Wave(st.at[0], st.at[2], st.white ?? 0, state.clock) + 0.005, 0]);
    gear.tube([add(q, [-c, 0, -d]), add(q, [0, 0.02, 0]), add(q, [c, 0.004, d])], [0.02, 0.03, 0.013], [0.24, 0.2, 0.15, 0.4], 6);
  }
  if (eye[0] < -62) for (let i = 0; i < 6; i++) {
    const a = state.clock * (0.16 + 0.03 * luck(i, 21)) * (i % 2 ? 1 : -1) + i * 1.9, r = 13 + 9 * luck(i, 22), at = [-92 + Math.cos(a) * r, 15 + 5 * luck(i, 23) + 1.5 * Math.sin(state.clock * 0.3 + i), -96 + Math.sin(a) * r], on = i % 2 ? [-Math.sin(a), 0, Math.cos(a)] : [Math.sin(a), 0, -Math.cos(a)], side = [on[2], 0, -on[0]], flap = 0.16 + 0.2 * Math.sin(state.clock * 5 + i * 2) * Math.max(0, Math.sin(state.clock * 0.5 + i * 1.3)), white = [0.72, 0.73, 0.72, 0.02];
    gear.tube([add(at, on, -0.24), at, add(at, on, 0.2), add(at, on, 0.29)], [0.02, 0.065, 0.045, 0.012], white, 6);
    for (const k of [-1, 1]) gear.tube([at, add(add(at, side, 0.32 * k), [0, 1, 0], flap * 0.6 + 0.05), add(add(add(at, side, 0.72 * k), [0, 1, 0], flap * 0.4), on, -0.16)], [0.07, 0.055, 0.012], white, 5, 0.18);
  }
  if (raft.tied) {
    const a = arr(raft.Out(0, 0.36, -1.78)), b = arr(raft.horn), n = 12, slack = Math.max(0.03, 0.5 * (1 - far(a, b) / 5.5));
    gear.tube(Array.from({ length: n + 1 }, (_, i) => a.map((v, k) => v + ((b[k] - v) * i) / n - (k === 1 ? slack * Math.sin((i / n) * Math.PI) : 0))), 0.016, [0.42, 0.31, 0.17, 0.05], 7);
  }
  river.fill(river.gear, gear);
  const lies = raft.half ? [new Shapes(), new Shapes()] : onDeck(mates, lamp, state.swing);
  river.fill(deck.gear, lies[0]);
  river.fill(deck.lamp, lies[1]);
  const mastBody = times(body, mastAt(raft.mast)), cut = raft.half ? { cutAt: -0.3 } : {}, parts = [[deck.hull, body, cut], [deck.gear, body, { wood: 0 }], [deck.lamp, body, { wood: 0 }], ...(raft.mastBroken || raft.half ? (raft.half ? [] : [[deck.stump, body, {}]]) : [[deck.mast, mastBody, {}]])];
  speckled();
  const level = aboard(crew) || state.pose ? raft.at.y : rock.WaterAt(crew.body.at.x, crew.body.at.y + 0.2, crew.body.at.z) > -900 ? rock.WaterAt(crew.body.at.x, crew.body.at.y + 0.2, crew.body.at.z) : raft.half && eye[0] < 180 ? -5 : eye[0] > 230 ? 0.12 : null;
  const drawn = river.draw({
    eye, way, up, fov: innerHeight > innerWidth ? 80 : 68, wide: canvas.width, high: canvas.height, flames, level: state.pose?.level ?? level, held: show, raft: { parts, casts: parts.filter(([p]) => p !== deck.lamp).map(([p, b]) => [p, b]) },
    all: {
      eye, clock: state.clock, exposure: state.exposure, touch: state.touch, torches: new Float32Array(near.flat()), dayTint: [0.93, 0.97, 1], glowTint: [1, 0.62, 0.3], lit: [day, glow * 0.012, 0, 0], foams,
      shadowed: torches[0] && torches[0][3] > 0.5 && !state.plain ? 1 : 0, shadowAt: near[0].slice(0, 3), soot: new Float32Array([...soot.flatMap((p) => [...p, 1]), ...Array((10 - soot.length) * 4).fill(0)]),
    },
    crowd: people.length && crowd ? (view, seenIn) => {
      crowd.take(people, eye, view.seen, { folkNear: 60, folkMost: 10, folkWhole: 12, wholeMost: 4 });
      crowd.draw('person', { ...seenIn, seen: view.seen, eye: view.eye }, () => true, river.counted);
    } : null,
  });
  heard?.step(dt, { eye, way, crew, raft, run, room: airAt(eye), roof: crew.roof, rain: eye[0] > 222 && eye[0] < 275, lit: !!lit });
  return drawn;
}

let last = 0, shown = 0;
const fixed = !!window.keepsPicture;
function turn(now) {
  requestAnimationFrame(turn);
  if (state.stopped) return;
  const real = Math.min(0.25, (now - last) / 1000 || 0.016), dt = Math.min(0.1, real);
  last = now;
  state.frame += (real * 1000 - state.frame) * 0.05;
  if (state.walking && now - (state.sized ?? 0) > 2500 && !fixed) {
    if (state.frame > 26 && state.scale > 0.45) [state.scale, state.sized] = [state.scale * 0.8, now];
    else if (state.frame < 14 && state.scale < 1) [state.scale, state.sized] = [Math.min(1, state.scale * 1.15), now];
  }
  sized();
  step(dt);
  frame(dt);
  if (debug && now - shown > 400) {
    shown = now;
    const p = arr(crew.Feet);
    $('debug').textContent = `${state.frame.toFixed(1)} ms a frame, ${canvas.width} x ${canvas.height}\n${Math.round(river.counted.triangles / 1000)} thousand triangles, ${river.counted.draws} draws\n${p.map((v) => v.toFixed(1)).join(', ')}  ${rock.PlaceAt(p[0], p[1] + 0.8, p[2])}\n${state.seconds.toFixed(0)} s, raft ${Math.hypot(raft.vel.x, raft.vel.y).toFixed(2)} m/s`;
  }
}

function sized() {
  const k = Math.min(devicePixelRatio || 1, 1.5) * state.scale, w = Math.round(innerWidth * k), h = Math.round(innerHeight * k);
  if (canvas.width !== w || canvas.height !== h) [canvas.width, canvas.height] = [w, h];
}

function controls() {
  const locked = () => document.pointerLockElement === canvas, turns = (dx, dy, k) => {
    state.yaw += dx * k;
    state.pitch = clamp(state.pitch - dy * k, -1.45, 1.45);
  };
  addEventListener('keydown', (e) => {
    state.keys.add(e.code);
    if (state.walking && ['Space', 'ArrowUp', 'ArrowDown'].includes(e.code)) e.preventDefault();
  });
  addEventListener('keyup', (e) => state.keys.delete(e.code));
  addEventListener('blur', () => (state.keys.clear(), (state.left = state.right = false)));
  addEventListener('contextmenu', (e) => e.preventDefault());
  canvas.addEventListener('mousedown', (e) => {
    if (!state.walking) return;
    if (!locked()) try { canvas.requestPointerLock()?.catch?.(() => {}); } catch { state.plainMouse = true; }
    state[e.button === 2 ? 'right' : 'left'] = true;
  });
  addEventListener('mouseup', (e) => (state[e.button === 2 ? 'right' : 'left'] = false));
  addEventListener('mousemove', (e) => state.walking && (locked() || e.buttons) && turns(e.movementX, e.movementY, 0.0023));
  const fingers = new Map();
  canvas.addEventListener('touchstart', (e) => {
    e.preventDefault();
    for (const t of e.changedTouches) {
      const walks = t.clientX < innerWidth * 0.42, f = { x: t.clientX, y: t.clientY, x0: t.clientX, y0: t.clientY, walks };
      fingers.set(t.identifier, f);
      if (!walks) f.holds = setTimeout(() => (state.left = state.right = true), 170);
    }
  }, { passive: false });
  canvas.addEventListener('touchmove', (e) => {
    e.preventDefault();
    for (const t of e.changedTouches) {
      const f = fingers.get(t.identifier);
      if (!f) continue;
      if (f.walks) state.thumb = [clamp((t.clientX - f.x0) / 55, -1, 1), clamp((f.y0 - t.clientY) / 55, -1, 1)];
      else {
        if (!state.left && Math.hypot(t.clientX - f.x0, t.clientY - f.y0) > 14) clearTimeout(f.holds);
        turns(t.clientX - f.x, t.clientY - f.y, 0.005);
      }
      [f.x, f.y] = [t.clientX, t.clientY];
    }
  }, { passive: false });
  const up = (e) => {
    for (const t of e.changedTouches) {
      const f = fingers.get(t.identifier);
      if (f?.walks) state.thumb = null;
      else if (f) {
        clearTimeout(f.holds);
        if (!state.left && Math.hypot(f.x - f.x0, f.y - f.y0) < 10) state.right = true;
        setTimeout(() => (state.left = state.right = false), 60);
      }
      fingers.delete(t.identifier);
    }
  };
  canvas.addEventListener('touchend', up);
  canvas.addEventListener('touchcancel', up);
}

async function open() {
  const get = (name) => fetch(name).then((q) => (q.ok ? q.json() : Promise.reject(new Error(`${name} did not come: ${q.status}`)))), list = await get('sent.json'), many = (name) => Promise.all(Array.from({ length: list[name] }, (_, i) => get(`${name}-${i}.json`)));
  const [told, told_, skin, wet] = await Promise.all([get('told.json'), get('raft.json'), many('skin'), many('river')]);
  river = new River(gl, told, await unpacked(skin), await unpacked(wet), { shadowWide: matchMedia('(pointer: coarse)').matches ? 256 : 768 });
  marks = told.marks;
  const stump = new Shapes();
  stump.tube([[0, -0.1, 1.4], [0, 0.5, 1.4], [0.03, 0.72, 1.42]], [0.06, 0.055, 0.02], [0.36, 0.24, 0.12, 0.1], 8);
  deck = { hull: river.fill(river.dynamic(), facesOf(told_, 'still')), mast: river.fill(river.dynamic(), furled(told_)), stump: river.fill(river.dynamic(), stump), gear: river.dynamic(), lamp: river.dynamic() };
  const lies = [91.2, 0, -101.2], heads = 0.95, ground = (x, z) => {
    let y = 6;
    while (y > 2 && airAt([x, y, z]) > 0.02) y -= 0.03;
    return y;
  }, c = Math.cos(heads), s = Math.sin(heads), fore = ground(lies[0] + s * 1.6, lies[2] + c * 1.6), aft = ground(lies[0] - s * 0.4, lies[2] - c * 0.4), port = ground(lies[0] - c, lies[2] + s), star = ground(lies[0] + c, lies[2] - s), lean = (star - port) / 2, dip = (aft - fore) / 2;
  river.wreck(deck.hull, new Float32Array([c, lean, -s, 0, -lean * c, 1, lean * s, 0, s, -dip, c, 0, lies[0], (port + star + aft) / 3 + 0.27, lies[2], 1]));
  controls();
  requestAnimationFrame(turn);
  $('go').disabled = false;
  $('go').textContent = 'Cast off';
  $('go').focus();
  $('go').onclick = () => {
    $('first').classList.add('gone');
    state.walking = true;
    try { canvas.requestPointerLock()?.catch?.(() => {}); } catch { state.plainMouse = true; }
    try { heard ??= new Heard(new AudioContext()); } catch { heard = null; }
  };
  window.black.ready = true;
  window.black.awaits = !!list.town;
  if (list.town) import('./town.js').then(async ({ Town }) => {
    river.towns = new Town(river, await get('town.json'), await unpacked(await many('town')));
    window.black.town = true;
  }).catch((e) => (window.black.trouble = String(e.stack ?? e)));
  folk = await Folk.opened(await many('people'));
  crowd = new Crowd(gl, folk, { person: linked(gl, program(gl, person(theirs.person.vert))) });
  together = new Aboard({ crew, raft, lamp, mates, folk, state, RiverCrew$, BodyAsks$, vec, arr, bounds: [[-150, -20, -150], [440, 60, 180]], changed: (n) => ($('friends').textContent = n ? `${n === 1 ? 'one friend is' : `${n} friends are`} aboard` : '') });
  await together.start();
  window.black.people = true;
}

window.black = { state, crew, raft, lamp, rock, run, mates, step, frame, sized, arr, v3, Figure, Friend, get river() { return river; }, get together() { return together; }, get folk() { return folk; }, pilot: (through, c = crew) => RiverPilot$.make(c, through), walker: () => PassageWalker$.make(rock, crew.body), BlackRiver$, Burns };
if (!gl) $('go').textContent = 'This browser cannot draw it';
else open().catch((e) => {
  window.black.trouble = String(e.stack ?? e);
  $('go').textContent = 'It did not come. Load the page again';
});
