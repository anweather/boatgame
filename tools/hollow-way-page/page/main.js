// The way in to the city in the cave, to go through with a torch: the body and the rock are the game's own rules (rules.js), this file is the eyes, the hands, the torches and the friends beside one.
import { BodyAsks$, HollowWayIn$, PassageBody$, PassageRock$, PassageWalker$, Vector3$ } from './rules.js';
import { Cave, unpacked } from './cave.js';
import { Shapes, pebble, torch as oldStick } from './tubes.js';
import { Limbs } from './limbs.js';
import { Heard } from './heard.js';
import { Falling, runsDown } from './falling.js';
import { Crab } from './crab.js';
import { Edge, Sees, Town } from './town.js';
import { person } from './looks.js';
import * as theirs from './walk/shaders.js';
import { linked, program } from './walk/gl.js';
import { Crowd, Figure, Folk } from './walk/people.js';
import { Friend, Together, believed } from './walk/friends.js';

const Burns = 660, Strong = 5.6, Last = 70, Start = [3.5, 1.4, 0.2, 1.45, 0.02], Arm = 1.9;
const $ = (id) => document.getElementById(id), canvas = $('view'), debug = location.hash.includes('debug');
const gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance', preserveDrawingBuffer: !!window.keepsPicture });
const vec = Vector3$.make_Single_Single_Single, rock = PassageRock$.make(HollowWayIn$.Make()), body = PassageBody$.make(rock, vec(Start[0], Start[1], Start[2]));
const state = { yaw: Start[3], pitch: Start[4], keys: new Set(), left: false, right: false, pressed: { left: false, right: false }, walking: false, auto: true, torch: 0, lean: [0, 0, 0], clock: 0, exposure: 1.4, touch: 0, carries: false, stones: [], held: null, seconds: 0, frame: 16, scale: 1, bob: 0, tilt: 0, slide: [0, 0], shaft: 0.9, washed: 0, trails: 0, yawWas: Start[3], link: null, stick: null };
const v3 = (a) => vec(a[0], a[1], a[2]), arr = (v) => [v.x, v.y, v.z], add = (a, b, k = 1) => a.map((v, i) => v + b[i] * k), clamp = (v, a, b) => Math.max(a, Math.min(b, v)), mix = (a, b, t) => a + (b - a) * t, far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]);
const arm = (s, shoulder, wrist, way, up, grips, mirrored) => cave.limbs?.arm(shoulder, wrist, way, up, grips, mirrored), stick = (s, foot, way, left) => cave.limbs.torch(foot, way, left);
let cave, crowd, folk, heard, together, marks, town;
const falling = new Falling(), crab = new Crab();

function hint(text, long = 6) {
  $('hint').textContent = text;
  $('hint').classList.add('on');
  clearTimeout(hint.t);
  hint.t = setTimeout(() => $('hint').classList.remove('on'), long * 1000);
}

const dayAt = ([x, y]) => (x < 30 ? clamp(1.12 - x / 24, 0.02, 1) : x < 72 ? 0.16 * clamp((70 - x) / 14, 0, 1) * (x < 40 ? 0.4 : 1) : 0) * (y < 0 ? Math.exp(y * 0.2) : 1);
const glowAt = ([x]) => clamp((x - 296) / 14, 0, 1);
const wayOf = (yaw, pitch) => [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)];
const airAt = (p) => rock.Air(p[0], p[1], p[2]);

function asked() {
  const k = state.keys, a = BodyAsks$.fresh();
  a.ahead = (k.has('KeyW') || k.has('ArrowUp') ? 1 : 0) - (k.has('KeyS') || k.has('ArrowDown') ? 1 : 0) + (state.thumb?.[1] ?? 0);
  a.side = (k.has('KeyD') || k.has('ArrowRight') ? 1 : 0) - (k.has('KeyA') || k.has('ArrowLeft') ? 1 : 0) + (state.thumb?.[0] ?? 0);
  a.yaw = state.yaw;
  a.pitch = state.pitch;
  a.jump = k.has('Space') || !!state.leaps;
  a.left = state.left && !state.carries;
  a.right = state.right;
  if (state.auto && !a.jump && !state.carries && (body.holds || facesHold(a))) a.left = a.right = true;
  return a;
}

function facesHold(a) {
  if (a.ahead <= 0) return false;
  const p = arr(body.at), w = wayOf(state.yaw, 0);
  return cave.said.holds.some((h) => {
    const y = clamp(p[1] + 1.2, h.from[1], h.to[1]), t = (y - h.from[1]) / (h.to[1] - h.from[1]), at = h.from.map((v, i) => v + (h.to[i] - v) * t), flat = Math.hypot(at[0] - p[0], at[2] - p[2]);
    if (p[1] > h.to[1] - 1) return flat < 1.5 && (w[0] * (at[0] - p[0]) + w[2] * (at[2] - p[2])) / flat > 0.6 && state.pitch < -0.3;
    return flat < 0.9 && w[0] * h.outward[0] + w[2] * h.outward[2] < -0.5;
  });
}

function clearOf(p, least) {
  for (let turn = 0; turn < 3; turn++) {
    const air = airAt(p);
    if (air >= least) break;
    p = add(p, arr(rock.Out(p[0], p[1], p[2], 0.05)), least - air);
  }
  return p;
}

function reachedBy(eye, way) {
  for (let on = 0.3; on < Arm; on += 0.05) {
    const p = add(eye, way, on);
    if (airAt(p) < 0.03) {
      const n = rock.Out(p[0], p[1], p[2], 0.05);
      return n.y > 0.45 ? p : null;
    }
  }
  return null;
}

function hands(eye, way) {
  const at = arr(body.at), near = marks.filter((m) => m.mark === 'Torches' && far(m.at, at) < 1.8)[0];
  if (near && state.torch < Burns * 0.6 && !body.swims && (state.pressed.right || (state.auto && far(near.at, at) < 1.4))) {
    state.torch = Burns;
    state.seconds = 0;
  } else if (near && state.torch < Burns * 0.6 && !state.told) {
    state.told = true;
    hint('Torches, and an ember in a pot. Your right hand takes one.');
  }
  if (state.pressed.left && !body.holds && !state.link) {
    if (state.carries) {
      let on = reachedBy(eye, way) ?? [at[0] + way[0] * 0.5, at[1], at[2] + way[2] * 0.5];
      const below = state.stones.filter((s) => Math.hypot(s[0] - on[0], s[2] - on[2]) < 0.2).sort((a, b) => b[1] - a[1])[0];
      if (below) on = [below[0], below[1] + 0.075, below[2]];
      state.stones.push(on.map((v) => Math.round(v * 100) / 100));
      state.stones = state.stones.slice(-24);
      state.carries = false;
    } else {
      const to = reachedBy(eye, way), lies = to && state.stones.findLastIndex((s) => far(s, to) < 0.3);
      if (lies >= 0 && to) {
        state.stones.splice(lies, 1);
        state.carries = true;
      } else if (marks.some((m) => m.mark === 'LooseStones' && far(m.at, at) < 1.9)) {
        state.carries = true;
        if (!state.toldStone) hint('A stone in the hand. Lay it where you want to know the place again.');
        state.toldStone = true;
      }
    }
  }
  state.pressed.left = state.pressed.right = false;
}

function friendHeld(a) {
  state.link = null;
  if (!a.left || body.holds || !together) return;
  const at = arr(body.at);
  let least = 1.7, best = null;
  for (const f of together.friends.values()) if (f.at && far(f.at, at) < least) [least, best] = [far(f.at, at), f];
  if (!best) return;
  state.link = best;
  a.left = false;
  if (least < 0.95) return;
  const pull = Math.min(1, (least - 0.95) * 2.5), dx = (best.at[0] - at[0]) / least, dz = (best.at[2] - at[2]) / least, s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  a.ahead = clamp(a.ahead + (dx * s + dz * c) * pull, -1, 1);
  a.side = clamp(a.side + (dx * c - dz * s) * pull, -1, 1);
}

function drawnHands(eye, f, r, u, dt) {
  cave.limbs.list = [];
  const s = new Shapes(), at = (x, y, z) => add(add(add(eye, r, x), u, y), f, z), sway = Math.sin(state.bob) * 0.03 + state.trails * 0.35 + Math.sin(state.clock * 0.9) * 0.006, low = clamp((1.25 - body.high) / 0.6, 0, 1);
  let foot = null, tip = null;
  if (state.torch > 0 && body.holds) {
    foot = at(-0.21, -0.135 + Math.sin(state.clock * 1.9) * 0.004, 0.21);
    tip = stick(s, foot, [0, 1, 2].map((i) => r[i] * 0.985 + u[i] * 0.05 + f[i] * 0.02), clamp(state.torch / Burns, 0, 1));
  } else if (state.torch > 0) {
    let wrist = at(0.3 + sway, -0.36 + Math.abs(sway) * 0.7 + low * 0.1, 0.5 + low * 0.05);
    let way = [0, 1, 2].map((i) => u[i] * (0.95 - low * 0.55) + f[i] * (0.24 + low * 0.7) + r[i] * 0.12);
    way = way.map((v) => v / Math.hypot(...way));
    foot = add(wrist, way, -0.12);
    foot = add(foot, u, Math.cos(state.bob * 2) * 0.014);
    const wants = [0, 0.25, 0.5, 0.8, 1.2].find((k) => airAt(add(foot, [0, 1, 2].map((i) => way[i] * (1 - k * 0.6) + f[i] * k * 0.6 - u[i] * k * 0.12), 0.62)) > 0.07) ?? 1.2;
    state.tilt += (wants - state.tilt) * (1 - Math.exp(-dt * 5));
    way = [0, 1, 2].map((i) => way[i] * (1 - state.tilt * 0.6) + f[i] * state.tilt * 0.6 - u[i] * state.tilt * 0.12);
    const places = [[0, 0], [-0.1, 0], [-0.2, 0], [-0.05, -0.15], [-0.15, -0.2], [-0.25, -0.2], [-0.1, -0.34], [-0.25, -0.34]].map(([x, z]) => [x, z, airAt(add(add(add(foot, way, 0.6), r, x), f, z))]), best = places.find((p) => p[2] > 0.2) ?? places.sort((a, b) => b[2] - a[2])[0];
    state.slide = state.slide.map((v, i) => v + (best[i] - v) * (1 - Math.exp(-dt * 5)));
    way = way.map((v, i) => v + r[i] * state.slide[0] * 1.5);
    foot = add(foot, f, state.slide[1]);
    wrist = add(wrist, f, state.slide[1]);
    way = way.map((v) => v / Math.hypot(...way));
    tip = stick(s, foot, way, clamp(state.torch / Burns, 0, 1));
    const wayHand = [0, 1, 2].map((i) => f[i] * 0.62 - r[i] * 0.78 + u[i] * 0.1);
    arm(s, at(0.34, -0.7, 0.02), add(add(wrist, r, 0.045), f, -0.085), wayHand, way, 1.05, -1);
  }
  if (body.holds) {
    climbs(s, eye, at, r);
  } else if (state.link?.hands) {
    const to = state.link.hands ?? state.link.at;
    arm(s, at(-0.3, -0.55, 0), add(eye, add(to, eye, -1), 0.62), add(to, eye, -1), u, 0.8, 1);
  } else if (state.carries) {
    const wrist = at(-0.24 - sway, -0.27, 0.36);
    arm(s, at(-0.34, -0.6, 0), wrist, add(f, r, 0.35), u, 0.55, 1);
    pebble(s, at(-0.2, -0.245, 0.45), 3, 0.8);
  } else if (body.turned > 0.25 || low > 0.4) {
    let hit = null;
    for (let on = 0.12; on < 0.62 && !hit; on += 0.04) {
      const p = at(low > 0.4 ? -0.2 : -on, low > 0.4 ? -on : -0.2 + Math.sin(state.bob * 0.5) * 0.03, 0.42 + Math.sin(state.bob * 0.5) * 0.08);
      if (airAt(p) < 0.04) hit = p;
    }
    if (hit) {
      const n = arr(rock.Out(hit[0], hit[1], hit[2], 0.05));
      arm(s, at(-0.25, -0.42, -0.02), add(add(hit, n, 0.04), u, -0.1), add(f, u, 1.7), add([0, 1, 2].map((i) => n[i] * 0.55), f, -0.8), 0.12, 1);
    }
  }
  if (body.swims && !state.torch) for (const m of [-1, 1]) {
    const t = state.bob * 0.55, x = 0.2 + 0.24 * Math.max(0, Math.sin(t));
    arm(s, at(0.24 * m, -0.4, -0.05), at(x * m, -0.2, 0.38 + 0.2 * Math.cos(t)), add(f, r, 0.35 * m * Math.sin(t)), u, 0.15, -m);
  }
  cave.fill(cave.held, s);
  return tip;
}

function climbs(s, eye, at, r) {
  const h = body.holds, out = arr(h.outward), down = state.pitch < -0.3, reach = body.climbed / 0.36, moves = Math.floor(reach) % 2, share = reach % 1, base = body.at.y + (down ? 0.9 : 1.86);
  state.grips ??= [null, null];
  for (const k of [0, 1]) {
    const m = k ? 1 : -1, high = base + 0.36 * (k === moves ? share : 1 - share) * (down ? -1 : 1), t = clamp((high - h.from.y) / (h.to.y - h.from.y), 0, 1.05), on = [mix(h.from.x, h.to.x, t), high, mix(h.from.z, h.to.z, t)];
    const near = h.rope ? [] : cave.said.rungs.filter(([p, way], i) => i % 2 === k && Math.hypot(p[0] - on[0], p[2] - on[2]) < 0.8 && Math.abs(p[1] - high) < 0.45).sort((a, b) => Math.abs(a[0][1] - high) - Math.abs(b[0][1] - high)), to = near[0]?.[0] ?? add(add(on, out, h.rope ? 0 : 0.1), r, h.rope ? 0.01 * m : 0.17 * m), was = state.grips[k];
    const now = !was || far(was, to) > 0.9 ? to : add(was, add(to, was, -1), 0.3);
    state.grips[k] = now;
    const lifts = k === moves ? Math.sin(share * Math.PI) * 0.05 : 0, wrist = add(add(now, out, 0.07 + lifts), [0, -0.1, 0]);
    arm(s, at(0.32 * m, down ? 0.02 : -0.6, down ? -0.3 : -0.12), wrist, [-out[0] * 0.5, 0.85, -out[2] * 0.5], out, 0.95 - lifts * 6, -m, 0.68);
  }
}

function friendsNow(dt, flames, torches) {
  const s = new Shapes(), list = together ? together.step(dt) : [];
  for (const [i, p] of state.stones.entries()) pebble(s, p, i, 1);
  falling.lies(s);
  runsDown(s, body.at, state.clock);
  if (body.at.x < 45) crab.walks(s, cave.said.line, arr(body.at), dt);
  const all = [];
  for (const f of list) {
    const said = f.said ?? {}, fig = f.figure, sy = Math.sin(fig.yaw), cy = Math.cos(fig.yaw), at = f.at;
    for (const p of said.laid ?? []) pebble(s, p, Math.round(p[0] * 10), 1);
    const low = clamp((1.35 - (said.tall ?? 1.72)) / 0.8, 0, 1), up = said.doing === 'swim' ? 0.15 : 1.42 - low * 0.8, hand = [at[0] + sy * (0.4 + low * 0.3) + cy * 0.26, at[1] + up, at[2] + cy * (0.4 + low * 0.3) - sy * 0.26];
    f.hands = [at[0] + sy * 0.3 - cy * 0.3, at[1] + 0.95, at[2] + cy * 0.3 + sy * 0.3];
    fig.prone = low > 0.45 && said.doing === 'swim' && at[1] > 0.5;
    fig.lay = laidLow;
    fig.reaches = [null, said.torch > 0 && !fig.prone ? hand : null];
    all.push(fig);
    if (!(said.torch > 0)) continue;
    const tip = oldStick(s, add(hand, [0, -0.06, 0]), [sy * 0.2, 1, cy * 0.2], 0.8), strong = Strong * (0.9 + 0.1 * Math.sin(state.clock * 11 + f.who * 3));
    torches.push([...tip, strong]);
    flames.push({ foot: tip, strong, lean: leanAt(tip) });
  }
  cave.fill(cave.loose, s);
  return all;
}

function laidLow(into, row) {
  Figure.prototype.lay.call(this, into, row);
  if (!this.prone) return this;
  const c = Math.cos(1.42), s = Math.sin(1.42), side = [Math.cos(this.yaw), 0, -Math.sin(this.yaw)], hips = [this.at[0], this.at[1] + 0.95, this.at[2]], to = [this.at[0], this.at[1] + 0.4, this.at[2]];
  const m = [0, 1, 2].map((i) => [0, 1, 2].map((j) => (i === j ? c : 0) + (1 - c) * side[i] * side[j] + s * [[0, -side[2], side[1]], [side[2], 0, -side[0]], [-side[1], side[0], 0]][i][j]));
  for (let b = 0, o = row; b < this.folk.bones; b++, o += 12) {
    const was = into.slice(o, o + 12);
    for (let i = 0; i < 3; i++) for (let k = 0; k < 4; k++) into[o + i * 4 + k] = [0, 1, 2].reduce((sum, j) => sum + m[i][j] * (was[j * 4 + k] - (k === 3 ? hips[j] : 0)), k === 3 ? to[i] : 0);
  }
  return this;
}

function leanAt(p) {
  const d = rock.Draught(p[0], p[1] - 0.4, p[2]), g = 0.8 + 0.2 * Math.sin(state.clock * 1.3) * Math.sin(state.clock * 0.47);
  return [d.x, d.y * 0.25, d.z].map((v) => clamp(v * 0.85, -1.15, 1.15) * g);
}

const lit0At = (torches) => torches[0].slice(0, 3);

function lit0(torches, eye) {
  const [x, y, z, strong] = torches[0], water = strong > 0.5 ? rock.WaterAt(x, y - 0.5, z) : -999, deep = water > -900 ? water : strong > 0.5 ? rock.WaterAt(eye[0], eye[1] - 1, eye[2]) : -999;
  return deep > -900 && y > deep ? [x, 2 * deep - y, z, strong] : [0, 0, 0, 0];
}

function lookAt(dt) {
  if (state.pose) return { eye: state.pose.eye, yaw: state.pose.yaw, pitch: state.pose.pitch, roll: 0 };
  const at = arr(body.at), walks = body.grounded ? Math.sin(state.bob * 2) * 0.014 : 0, eye = [at[0], body.Eye + walks, at[2]];
  state.eyeY = state.eyeY === undefined || Math.abs(state.eyeY - eye[1]) > 1.2 ? eye[1] : state.eyeY + (eye[1] - state.eyeY) * (1 - Math.exp(-dt * 14));
  eye[1] = state.eyeY;
  const clear = clearOf(eye, 0.15);
  return { eye: clear, yaw: state.yaw, pitch: state.pitch, roll: body.turned * 0.09 + (body.grounded ? Math.sin(state.bob) * 0.004 : 0) };
}

function step(dt) {
  state.clock += dt;
  const was = body.gone, turned = ((state.yaw - state.yawWas + Math.PI * 3) % (Math.PI * 2)) - Math.PI;
  state.trails += (clamp(dt > 0 ? turned / dt : 0, -2.5, 2.5) * -0.09 - state.trails) * (1 - Math.exp(-dt * 6));
  state.yawWas = state.yaw;
  body.torch = state.torch > 0;
  if (state.walking) {
    let a;
    if (state.film) {
      a = state.film.Asks(dt);
      state.yaw = a.yaw;
      state.pitch += (a.pitch + (state.nod?.(state.clock) ?? 0) - state.pitch) * (1 - Math.exp(-dt * 6));
    } else a = asked();
    friendHeld(a);
    const sank = body.sinks;
    body.Step(dt, a);
    if (body.sinks && !sank) heard?.draws();
    if (body.holds && !body.holds.rope) falling.loosens(body);
    if (!body.holds) state.grips = null;
    falling.step(dt, airAt, (p) => arr(rock.Out(p[0], p[1], p[2], 0.06)), (p, loud, dull) => heard?.knock(p, loud, dull));
    if (body.washed !== state.washed) {
      state.washed = body.washed;
      $('dark').style.opacity = 1;
      setTimeout(() => ($('dark').style.opacity = 0), 1500);
    }
  }
  state.bob += (body.gone - was) * (body.high < 1.1 ? 7 : 4.4);
}

function frame(dt) {
  if (town?.inside) return inTown(dt);
  const look = lookAt(dt), { eye } = look, way = wayOf(look.yaw, look.pitch), r = [Math.cos(look.yaw), 0, -Math.sin(look.yaw)], u = [way[1] * r[2] - way[2] * r[1], way[2] * r[0] - way[0] * r[2], way[0] * r[1] - way[1] * r[0]], up = [0, 1, 0].map((v, i) => v + r[i] * Math.tan(look.roll));
  if (state.walking && !state.film) hands(eye, way);
  const water = rock.WaterAt(eye[0], eye[1], eye[2]), under = water > -900 && eye[1] < water;
  if (body.under) state.torch = 0;
  if (state.torch > 0 && state.walking && !state.film) {
    state.torch = Math.max(0, state.torch - dt);
    if (state.torch < 60 && state.torch + dt >= 60) hint('The torch is burning down.');
  }
  const flicker = 0.93 + 0.05 * Math.sin(state.clock * 9.7) * Math.sin(state.clock * 5.1) + 0.03 * Math.sin(state.clock * 23.0), strong = state.torch > 0 ? Strong * flicker * clamp(0.25 + state.torch / Last, 0, 1) : 0;
  const torches = [], flames = [], tip = drawnHands(eye, way, r, u, dt);
  if (tip) {
    const goal = leanAt(eye), wind = state.pose ? [0, 0, 0] : [-body.vel.x * 0.1, 0, -body.vel.z * 0.1];
    state.lean = state.lean.map((v, i) => v + (clamp(goal[i] + wind[i], -1.2, 1.2) - v) * (1 - Math.exp(-dt * 4)));
    const flame = clearOf([tip[0] + state.lean[0] * 0.08 + Math.sin(state.clock * 13) * 0.012, tip[1] + 0.1 + Math.sin(state.clock * 8.3) * 0.008, tip[2] + state.lean[2] * 0.08 + Math.sin(state.clock * 17) * 0.012], 0.27);
    torches.push([...flame, strong]);
    flames.push({ foot: tip, lean: state.lean, strong });
  } else torches.push([0, 0, 0, 0]);
  const people = friendsNow(dt, flames, torches);
  for (const m of marks) if (m.mark === 'Torches' && far(m.at, eye) < 20 && m.at[0] < 60) {
    const p = [m.at[0] + 0.42, m.at[1] + 0.08, m.at[2] + 0.1];
    torches.push([p[0], p[1] + 0.1, p[2], 1.1 * flicker]);
    flames.push({ foot: p, lean: [0, 0, 0], strong: 0.9 });
  }
  const day = dayAt(eye), glow = glowAt(eye), dark = strong <= 0 && torches.every((t) => t[3] < 1 || far(t, eye) > 7) && day < 0.02;
  if (dark && state.walking && !state.pose && !state.torch && !state.toldDark && eye[0] > 56 && eye[0] < 110) {
    state.toldDark = true;
    hint('Dark from here on. Torches lay by an ember, back where it was light.', 9);
  }
  state.touch += ((dark ? 0.16 : 0) - state.touch) * (1 - Math.exp(-dt / (dark ? 6 : 0.6)));
  const wants = day > 0.02 ? mix(3.4, 1.05, Math.min(1, Math.sqrt(day))) : mix(1.4, 3.4, glow) * (strong > 0 ? clamp(0.3 + airAt(eye) * 0.5, 0.42, 1) * clamp(0.45 + airAt(lit0At(torches)) * 1.1, 0.6, 1) : 1.8);
  state.exposure = state.pose ? wants : state.exposure + (wants - state.exposure) * (1 - Math.exp(-dt / (wants > state.exposure ? 2.6 : 0.5)));
  const wetFloor = lit0(torches, eye);
  const soot = cave.said.soot.filter((p) => far(p, eye) < 16).sort((a, b) => far(a, eye) - far(b, eye)).slice(0, 10), lit = torches.sort((a, b) => far(a, eye) - far(b, eye)).slice(0, 4);
  while (lit.length < 4) lit.push([0, 0, 0, 0]);
  const ownHands = marks.find((m) => m.mark === 'Hands');
  const all = {
    eye, clock: state.clock, exposure: state.exposure, touch: state.touch, torches: new Float32Array(lit.flat()), dayTint: [0.72, 0.9, 1], glowTint: eye[0] < 60 ? [0.36, 1.7, 1.2] : [1, 0.62, 0.3], lit: [day * 0.8, glow * 0.12, 0, 0],
    fog: [under ? 0.24 : 0.006, 0, 0, 0], fogTint: under ? [0.05, 0.24, 0.28].map((v) => v * (day + 0.01)) : [0, 0, 0], shadowed: lit[0][3] > 0.05 && !state.plain ? 1 : 0, shadowAt: lit[0].slice(0, 3),
    below: wetFloor,
    soot: new Float32Array([...soot.flat(), ...Array((10 - soot.length) * 4).fill(-99)]), handsAt: ownHands ? [...ownHands.at.slice(0, 1), ownHands.at[1] + 1.5, ownHands.at[2], 1] : [0, 0, 0, 0],
  };
  const fov = innerHeight > innerWidth ? 78 : 66, behind = !!town && eye[0] > Sees;
  if (behind) town.behind(dt, { eye, yaw: look.yaw, pitch: look.pitch, fov, scale: canvas.width / innerWidth });
  all.ends = town ? Edge : 999;
  const drawn = cave.draw({
    eye, way, up, fov, behind, wide: canvas.width, high: canvas.height, all, flames, shaft: state.shaft, held: !state.pose || state.pose.torch,
    crowd: people.length && crowd ? {
      take: (view) => crowd.take(people, eye, view.seen, { folkNear: 40, folkMost: 10, folkWhole: 9, wholeMost: 3 }),
      shade: (seen) => crowd.draw('shade', { seen }, () => true, cave.counted, 1),
      draw: (view, seenIn) => crowd.draw('person', { ...seenIn, seen: view.seen, eye }, () => true, cave.counted),
    } : null,
  });
  heard?.step(dt, { eye, way, body, room: airAt(eye), water: rock.WaterAt(eye[0], body.at.y + 0.05, eye[2]) - body.at.y, torch: strong, air: Math.hypot(...leanAt(eye)), doing: doing() });
  return drawn;
}

function inTown(dt) {
  const back = town.goesOn(dt, canvas.width / innerWidth);
  if (!back) return null;
  Object.assign(body, { at: v3(back.at), vel: v3([0, 0, 0]), high: 1.72 });
  Object.assign(state, { yaw: back.yaw, yawWas: back.yaw, pitch: back.pitch, eyeY: undefined });
  if (state.torch <= 0) state.torch = Burns / 2;
  heard?.quiet(false);
  return null;
}

function goesOut() {
  if (!town || town.inside || !state.walking || body.at.x < Edge || state.film && !state.filmsTown) return;
  town.enter({ at: arr(body.at), yaw: state.yaw, pitch: state.pitch });
  heard?.quiet(true);
}

const doing = () => (body.holds ? 'climb' : body.swims ? 'swim' : body.grounded ? 'walk' : 'air');

function said() {
  return { at: arr(body.at).map((v) => Math.round(v * 1000) / 1000), yaw: state.yaw, pitch: state.pitch, s: performance.now() / 1000, doing: body.high < 1 && !body.holds ? 'swim' : doing(), who: state.who, waves: 0, torch: state.torch > 0 ? 1 : 0, tall: Math.round(body.high * 100) / 100, laid: state.stones.slice(-12) };
}

function heardFrom(p, within) {
  const s = believed(p, within);
  if (!s) return null;
  const ok = (v) => typeof v === 'number' && Number.isFinite(v) && Math.abs(v) < 1000;
  s.torch = p.torch === 1 ? 1 : 0;
  s.tall = ok(p.tall) ? clamp(p.tall, 0.4, 1.8) : 1.72;
  s.laid = Array.isArray(p.laid) ? p.laid.filter((q) => Array.isArray(q) && q.length === 3 && q.every(ok)).slice(0, 12) : [];
  return s;
}

let last = 0, told = 0, shown = 0;
function turn(now) {
  requestAnimationFrame(turn);
  if (state.stopped) return;
  const real = Math.min(0.25, (now - last) / 1000 || 0.016), dt = Math.min(0.1, real);
  last = now;
  state.frame += (real * 1000 - state.frame) * 0.05;
  if (state.walking && now - (state.sized ?? 0) > 2500 && !debugFixed) {
    if (state.frame > 26 && state.scale > 0.45) [state.scale, state.sized] = [state.scale * 0.8, now];
    else if (state.frame < 14 && state.scale < 1) [state.scale, state.sized] = [Math.min(1, state.scale * 1.15), now];
  }
  sized();
  if (!town?.inside) step(dt);
  goesOut();
  frame(dt);
  if (now - told > 90 && together?.here) {
    told = now;
    together.tell(said());
  }
  if (debug && now - shown > 400) {
    shown = now;
    const p = arr(body.at);
    $('debug').textContent = `${state.frame.toFixed(1)} ms a frame, ${(1000 / state.frame).toFixed(0)} a second, ${canvas.width} x ${canvas.height}\n${Math.round(cave.counted.triangles / 1000)} thousand triangles, ${cave.counted.draws} draws\n${p.map((v) => v.toFixed(1)).join(', ')}  ${rock.PlaceAt(p[0], p[1] + 0.8, p[2])}\n${body.high.toFixed(2)} high, breath ${body.breath.toFixed(0)}, torch ${Math.round(state.torch)} s`;
  }
}
const debugFixed = !!window.keepsPicture;

function sized() {
  const k = Math.min(devicePixelRatio || 1, 1.5) * state.scale, w = Math.round(innerWidth * k), h = Math.round(innerHeight * k);
  if (canvas.width !== w || canvas.height !== h) [canvas.width, canvas.height] = [w, h];
}

function controls() {
  const locked = () => document.pointerLockElement === canvas;
  addEventListener('keydown', (e) => {
    state.keys.add(e.code);
    if (state.walking && ['Space', 'ArrowUp', 'ArrowDown'].includes(e.code)) e.preventDefault();
  });
  addEventListener('keyup', (e) => state.keys.delete(e.code));
  addEventListener('blur', () => (state.keys.clear(), (state.left = state.right = false)));
  addEventListener('contextmenu', (e) => e.preventDefault());
  document.addEventListener('pointerlockchange', () => (state.auto = !locked()));
  const turns = (dx, dy, k) => {
    state.yaw += dx * k;
    state.pitch = clamp(state.pitch - dy * k, -1.45, 1.45);
  };
  canvas.addEventListener('mousedown', (e) => {
    if (!state.walking) return;
    if (!locked()) try { canvas.requestPointerLock()?.catch?.(() => {}); } catch { state.auto = true; }
    const hand = e.button === 2 ? 'right' : 'left';
    state[hand] = state.pressed[hand] = true;
  });
  addEventListener('mouseup', (e) => (state[e.button === 2 ? 'right' : 'left'] = false));
  addEventListener('mousemove', (e) => state.walking && (locked() || e.buttons) && turns(e.movementX, e.movementY, 0.0023));
  const fingers = new Map();
  canvas.addEventListener('touchstart', (e) => {
    e.preventDefault();
    for (const t of e.changedTouches) fingers.set(t.identifier, { x: t.clientX, y: t.clientY, x0: t.clientX, y0: t.clientY, walks: t.clientX < innerWidth * 0.45, at: performance.now() });
  }, { passive: false });
  canvas.addEventListener('touchmove', (e) => {
    e.preventDefault();
    for (const t of e.changedTouches) {
      const f = fingers.get(t.identifier);
      if (!f) continue;
      if (f.walks) state.thumb = [clamp((t.clientX - f.x0) / 55, -1, 1), clamp((f.y0 - t.clientY) / 55, -1, 1)];
      else turns(t.clientX - f.x, t.clientY - f.y, 0.005);
      [f.x, f.y] = [t.clientX, t.clientY];
    }
  }, { passive: false });
  const up = (e) => {
    for (const t of e.changedTouches) {
      const f = fingers.get(t.identifier);
      if (f?.walks) state.thumb = null;
      else if (f && performance.now() - f.at < 250 && Math.hypot(f.x - f.x0, f.y - f.y0) < 10) state.pressed.left = state.pressed.right = true;
      fingers.delete(t.identifier);
    }
  };
  canvas.addEventListener('touchend', up);
  canvas.addEventListener('touchcancel', up);
}

async function open() {
  const get = (name) => fetch(name).then((r) => (r.ok ? r.json() : Promise.reject(new Error(`${name} did not come: ${r.status}`))));
  const list = await get('sent.json'), shared = list.town ? 'town/people/' : 'people-', [toldOf, ...parts] = await Promise.all([get('told.json'), ...Array.from({ length: list.skin }, (_, i) => get(`skin-${i}.json`))]);
  cave = new Cave(gl, toldOf, await unpacked(parts), { shadowWide: matchMedia('(pointer: coarse)').matches ? 256 : 512 });
  cave.limbs = new Limbs(gl, JSON.parse(new TextDecoder().decode(await unpacked([await get('limbs.json')]))));
  marks = toldOf.marks;
  controls();
  requestAnimationFrame(turn);
  $('go').disabled = false;
  $('go').textContent = 'Go in';
  $('go').focus();
  $('go').onclick = () => {
    $('first').classList.add('gone');
    state.walking = true;
    canvas.focus();
    try { canvas.requestPointerLock()?.catch?.(() => {}); } catch { state.auto = true; }
    try { heard ??= new Heard(new AudioContext(), toldOf.rooms ?? []); } catch { heard = null; }
  };
  window.hollow.ready = true;
  if (list.town && !window.alone) Town.opened().then((t) => (town = t)).catch((e) => console.warn(e.message));
  folk = await Folk.opened(await Promise.all(Array.from({ length: list.people }, (_, i) => get(`${shared}${i}.json`))));
  crowd = new Crowd(gl, folk, { person: linked(gl, program(gl, person(theirs.person.vert))), shade: linked(gl, program(gl, theirs.personShade)) });
  state.who = Math.floor(Math.random() * 8);
  together = new Together({ onChange: () => ($('friends').textContent = together.friends.size ? `${together.friends.size === 1 ? 'one friend is' : `${together.friends.size} friends are`} in here` : '') });
  together.makes = (all, who) => new Friend(all, who);
  together.reads = (p) => heardFrom(p, together.within);
  await together.start();
  await together.enter('hollow-way-in', { grids: [{ x: 0, z: -20, wide: 330, deep: 200, step: 1 }], facts: { water: 0 } }, folk);
  window.hollow.people = true;
}

window.hollow = { state, body, rock, hands: () => { const l = lookAt(0); hands(l.eye, wayOf(l.yaw, l.pitch)); }, step, frame, sized, arr, v3, goesOut, get town() { return town; }, falling, get cave() { return cave; }, get together() { return together; }, get folk() { return folk; }, walker: () => PassageWalker$.make(rock, body), Burns };
if (!gl) $('go').textContent = 'This browser cannot draw it';
else open().catch((e) => {
  window.hollow.trouble = String(e.stack ?? e);
  $('go').textContent = 'It did not come. Load the page again';
});
