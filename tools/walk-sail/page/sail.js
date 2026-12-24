// The page one sails on: from the cay to home on the game's own sea, by the game's own sums (worker.js), in the walk's own drawing of the two places. One walks to the raft and on to her, takes hold of the oar and the sheet, and steps off at the dock. Nothing of the sea or the raft is worked out here; this only asks, draws and listens.
import { fetched } from './town.js';
import { Drawn } from './draw.js';
import { Body, Run, Solid, Walk } from './body.js';
import { Folk } from './people.js';
import { Life } from './life.js';
import { Frame, Pose } from './frames.js';
import { FarIsle, isleOf } from './farisle.js';
import { Water } from './water.js';
import { Raft } from './raft.js';
import { Heard } from './heard.js';
import { boards, near, Seat, SeatHigh, StandHigh, stepped, Thumbs } from './hands.js';

import { eyeMatrix } from './gl.js';
import { dawns, dayOf, Morning } from './morning.js';

const $ = (id) => document.getElementById(id), touch = matchMedia('(pointer: coarse)').matches, small = touch || Math.min(screen.width, screen.height) < 600, debug = location.hash.includes('debug');
const canvas = $('view'), keys = new Set(), thumbs = new Thumbs(), heard = new Heard(), Told = 32, Beach = [161.2, 183.4], Between = 330, Deck = 0.02, Leans = 0.38;
const me = { on: 'cay', local: [0, 0, 0], yaw: 0, pitch: 0, high: 0, low: StandHigh, holds: false, sits: 0, climb: null, stick: null, look: null, jumped: false };
const state = { begun: false, share: 1, rate: 0, ms: 0, frames: [], said: null, pose: null, spare: null, waits: true, arrived: false, held: null, gone: 0, clock: 0, taught: new Set() };
let morning = null, cay, home, raft, water, worker, crossing, waves, last = 0;

const shown = (id, on) => $(id).classList.toggle('on', on), wait = () => new Promise((r) => setTimeout(r, 0));

function says(html, seconds = 6, once = null) {
  if (dawns) return;
  if (once && state.taught.has(once)) return;
  if (once) state.taught.add(once);
  $('hint').innerHTML = html;
  shown('hint', true);
  clearTimeout(state.hinting);
  if (seconds) state.hinting = setTimeout(() => shown('hint', false), seconds * 1000);
}

function sized() {
  const k = Math.min(devicePixelRatio || 1, small ? 1.5 : 2) * state.share, w = Math.round(innerWidth * k), h = Math.round(innerHeight * k);
  if (canvas.width !== w || canvas.height !== h) Object.assign(canvas, { width: w, height: h });
}

async function placed(key, frame, beside, told) {
  const said = (await (await fetch('places.json')).json()).places.find((p) => p.key === key), town = await fetched(key, said.parts, told, small ? 36 : 0, said.later), drawn = new Drawn(canvas, small, beside), solid = new Solid(town);
  return { key, said, town, drawn, solid, frame, body: new Body(solid, town.facts.water), open: () => drawn.take(town, key) };
}

function sameLight(from, to) {
  const turn = ((to.frame.turn - from.frame.turn) * 180) / Math.PI;
  const turned = (h) => ({ ...h, sunFrom: h.sunFrom - turn, clouds: [0.4, 0.5, 2, 1] });
  to.town.facts.hours = Object.fromEntries(Object.entries(from.town.facts.hours).map(([k, h]) => [k, Array.isArray(h) ? h.map(turned) : turned(h)]));
  for (const h of Object.values(from.town.facts.hours).flat()) h.clouds = [0.4, 0.5, 2, 1];
  return [Math.cos((turn * Math.PI) / 180) - 1, Math.sin((turn * Math.PI) / 180)];
}

function posts({ dockHead, dockFrom, seaWay }) {
  const all = [], [ax, az] = seaWay, side = [az, -ax], long = Math.hypot(dockHead[0] - dockFrom[0], dockHead[1] - dockFrom[1]), put = (along, across) => all.push([dockFrom[0] + ax * along + side[0] * across, dockFrom[1] + az * along + side[1] * across, 0.16]);
  for (let a = 0; a < long - 1.3; a += 1) for (const s of [-1.1, 1.1]) put(a, s);
  for (const a of [long - 1.2, long, long + 1.2]) for (const s of [-3.4, -2.3, 2.3, 3.4]) put(a, s);
  for (let s = -3.4; s <= 3.41; s += 0.85) put(long + 1.25, s);
  return all;
}

function standing({ town, solid, drawn, frame }, dock) {
  const all = posts(dock), [mx, mz] = frame.here(...dock.dockHead);
  for (const c of solid.near(mx, mz, 26)) drawn.near(c, solid);
  for (let x = mx - 26; x <= mx + 26; x += 0.6)
    for (let z = mz - 26; z <= mz + 26; z += 0.6) {
      if (town.heightAt(x, z) > 0.15 || solid.over(x, z, -0.25, 0.75) === -Infinity) continue;
      all.push([...frame.world(x, z), 0.3]);
    }
  return all;
}

async function begins() {
  const share = (v) => ($('share').style.width = `${Math.round(v * 100)}%`);
  share(0.03);
  crossing = await (await fetch('crossing.json')).json();
  const raftTold = await (await fetch('raft.json')).json(), cayFrame = Frame.ofCay(crossing.cay), homeFrame = Frame.ofHome();
  share(0.12);
  worker = new Worker('worker.js', { type: 'module' });
  worker.onerror = (e) => trouble(e.message || 'The raft could not be made.');
  worker.onmessage = answered;
  worker.postMessage({ begin: { told: crossing.told, posts: [] } });
  cay = await placed('the-cay', cayFrame, null, (s) => share(0.12 + s * 0.2));
  sized();
  cay.town.facts.vista = null;
  if (dawns) dayOf(cay.town.facts);
  cay.skyTurn = [0, 0];
  cay.open();
  grounded(cay);
  await wait();
  home = await placed('home-village', homeFrame, cay.drawn, (s) => share(0.35 + s * 0.35));
  home.skyTurn = sameLight(cay, home);
  const [sx, , sz] = cay.town.facts.column, smoke = homeFrame.here(...cayFrame.world(sx, sz));
  home.town.facts.smokes.push([smoke[0], 4.6, smoke[1], ...cay.town.facts.smokes.at(-1).slice(3)]);
  home.town.facts.flocks ??= [];
  share(0.75);
  await wait();
  home.open();
  grounded(home);
  worker.postMessage({ posts: (state.posts = standing(home, crossing.home)) });
  share(0.85);
  await wait();
  const gl = cay.drawn.gl;
  cay.other = new FarIsle(gl, isleOf(home.town, homeFrame, cayFrame, small ? 8 : 5));
  home.other = new FarIsle(gl, isleOf(cay.town, cayFrame, homeFrame, 2));
  raft = new Raft(gl, raftTold);
  water = new Water(gl, small);
  share(0.92);
  const [x, z] = Beach;
  for (const c of cay.solid.near(x, z, 6)) cay.drawn.near(c, cay.solid);
  onTheBeach();
  for (let left = 1, from = performance.now(); left && performance.now() - from < 15000; await wait()) left = cay.drawn.fill([x, 3, z], 60, cay.solid);
  while (!waves) await new Promise((r) => setTimeout(r, 30));
  water.bank(waves);
  water.fold = state.fold;
  tiedToTheBeach();
  if (dawns) morning = await Morning.begun({ state, me, thumbs, heard, touch, crossing, cay, home, raft, water, worker, here, turnBy, fov });
  share(1);
  Object.assign($('go'), { disabled: false, textContent: dawns ? 'Open your eyes' : 'Wade out to her' });
  requestAnimationFrame(frame);
  folk().catch((e) => console.error(e));
}

function onTheBeach() {
  const [x, z] = Beach;
  cay.body.set(x, undefined, z);
  Object.assign(me, { on: 'cay', holds: false, sheeted: false, sits: 0, climb: null, stick: null, look: null, high: cay.body.at[1], yaw: Math.atan2(160.4 - x, 194 - z), pitch: -0.04, raftYaw: null });
}

function tiedToTheBeach() {
  const [x, z] = cay.frame.world(160, 191.2);
  worker.postMessage({ ties: [x, z, 1.6, true] });
}

function backs() {
  if (document.pointerLockElement) document.exitPointerLock();
  worker.postMessage({ puts: crossing.told.slice(10, 13) });
  tiedToTheBeach();
  thumbs.oar = thumbs.sheet = null;
  state.place = cay;
  cay.drawn.sunWas = cay.drawn.nearWas = null;
  water.crossed();
  onTheBeach();
  Object.assign(state, { arrived: false, sailed: false, taught: new Set() });
  says('The beach again. She is tied where she was.', 5);
}

async function folk() {
  const said = await (await fetch('places.json')).json(), all = await Folk.fetched(said.people ?? 0), own = home.said.folk ? await all.joined(home.said.folk, home.said.folks).catch(() => all) : all;
  home.drawn.peopled(own);
  home.life = home.town.facts.life ? new Life(own, home.town, new Body(home.solid, home.town.facts.water)) : null;
  for (const p of [cay, home]) p.town.follows?.().then((bytes) => bytes && p.drawn.comes(bytes));
}

function grounded({ town, frame: f }) {
  worker.postMessage({ ground: { frame: { at: f.at, side: f.side, ahead: f.ahead, middle: f.middle }, grids: town.grids.map((g) => ({ x: g.x, z: g.z, step: g.step, wide: g.wide, deep: g.deep, heights: g.heights })) } });
}

function answered({ data }) {
  if (data.ready) {
    state.fold = data.fold;
    return void (waves = data.waves);
  }
  state.spare = state.said;
  Object.assign(state, { said: data.said, spent: data.spent, tied: data.tied, waits: false, late: data.late, time: data.time, trip: data.trip });
}

const here = () => (state.place ??= cay);

function chosen() {
  const { said } = state, [x, z] = [said[0], said[2]], far = Math.hypot(x - crossing.home.dockHead[0], z - crossing.home.dockHead[1]), to = me.on === 'cay' ? cay : me.on === 'home' ? home : far < Between - (here() === home ? 0 : 15) ? home : cay;
  if (to === here()) return;
  const was = here().frame, [a, b] = to.frame.way(...was.wayOut(Math.sin(me.yaw), Math.cos(me.yaw)));
  me.yaw = Math.atan2(a, b);
  me.raftYaw = null;
  state.place = to;
  to.drawn.sunWas = to.drawn.nearWas = to.drawn.ringWas = null;
  water.crossed();
}

const fov = () => (innerHeight > innerWidth ? 78 + 12 * me.sits : 66);

function walks() {
  let x = 0, z = 0, much = 0, runs = keys.has('ShiftLeft') || keys.has('ShiftRight');
  if (keys.has('KeyW') || keys.has('ArrowUp')) z++;
  if (keys.has('KeyS') || keys.has('ArrowDown')) z--;
  if (keys.has('KeyD')) x++;
  if (keys.has('KeyA')) x--;
  much = x || z ? 1 : 0;
  if (me.stick) {
    const dx = me.stick.x - me.stick.x0, dy = me.stick.y - me.stick.y0, far = Math.hypot(dx, dy);
    if (far > 8) [x, z, much, runs] = [dx / far, -dy / far, Math.min(1, far / 45), far > 80];
  }
  const m = Math.hypot(x, z) || 1, pace = much * (runs && !morning?.carries ? Run : Walk), s = Math.sin(me.yaw), c = Math.cos(me.yaw);
  return [((x * c + z * s) / m) * pace, ((z * c - x * s) / m) * pace];
}

function takes() {
  if (me.on !== 'raft') return;
  if (me.holds) return letsGo();
  if (morning?.takes()) return;
  if (!near(me.local)) return void says('The oar and the rope are at her stern, away from the mast', 5);
  Object.assign(me, { holds: true, stick: null, from: [...me.local], sits: 0 });
  worker.postMessage({ castOff: true });
  me.sheeted = state.sailed = true;
  state.coached = state.clock + 14;
  Object.assign(me, { yaw: state.pose.yaw + 0.3, pitch: 0.02 });
  says(touch ? '<b>Left thumb</b> pushes the oar, side to side.<br><b>Right thumb</b> has the rope: up lets the sail out, down hauls it in.<br>Two quick taps let go.' : '<b>A</b> and <b>D</b> push the oar. <b>W</b> lets the sail out, <b>S</b> hauls it in.', 11, 'hands');
}

function letsGo() {
  Object.assign(me, { holds: false, rows: false, from: null });
  thumbs.oar = thumbs.sheet = null;
}

function ashore(dt, vx, vz) {
  const { body, solid, drawn, town } = here(), at = body.at;
  for (const c of solid.near(at[0], at[2], 2.5)) if (!c.solid) drawn.near(c, solid);
  const local = state.pose.in(at), way = state.pose.in([at[0] + vx, at[1], at[2] + vz]), on = me.climb || (morning && !morning.whole) ? null : boards(local, [way[0] - local[0], way[2] - local[2]], Deck - local[1]);
  if (on) {
    Object.assign(me, { climb: { from: [at[0], me.high + me.low, at[2]], u: 0 }, on: 'raft', local: [on[0], Deck, on[1]], raftYaw: null });
    says(touch ? 'Walk back past the seat and <b>touch the oar</b> to take hold' : 'Walk back past the seat and <b>click the oar</b> to take hold', 9, 'aboard');
    return;
  }
  body.step(dt, vx * dt, vz * dt, me.jumped);
  me.high += (body.at[1] - me.high) * (Math.abs(body.at[1] - me.high) > 3 ? 1 : 1 - Math.exp(-dt * 13));
  if (morning && body.swims) me.high = Math.max(me.high, water.height(at[0], at[2], Math.max(0.15, Math.min(1, (-town.heightAt(at[0], at[2]) - 0.2) / 3))) - 1.2);
}

function aboard(dt, vx, vz) {
  const { pose } = state, x = pose.axes[0], z = pose.axes[2], move = me.holds || me.climb ? [0, 0] : [(vx * x[0] + vz * x[2]) * dt, (vx * z[0] + vz * z[2]) * dt], to = stepped([me.local[0], me.local[2]], move);
  me.sits += ((me.holds ? 1 : 0) - me.sits) * (1 - Math.exp(-dt * 6));
  const seat = morning?.seat ?? Seat;
  if (me.holds) me.local = [me.local[0] + (seat[0] - me.local[0]) * (1 - Math.exp(-dt * 7)), Deck, me.local[2] + (seat[1] - me.local[2]) * (1 - Math.exp(-dt * 7))];
  else me.local = [to.at[0], Deck, to.at[1]];
  if (!me.holds && !state.sailed && near(me.local) && !me.climb) says(touch ? 'The oar is here. <b>Touch it</b> to take hold.' : 'The oar is here. <b>Click</b> to take hold.', 8, 'near');
  if (to.leaves && !me.climb) stepsOff(vx, vz);
}

function stepsOff(vx, vz) {
  const place = here(), l = Math.hypot(vx, vz) || 1, at = state.pose.out(me.local), { body, solid, drawn, town } = place;
  for (const c of solid.near(at[0], at[2], 4)) if (!c.solid) drawn.near(c, solid);
  for (const far of [0.45, 0.7, 0.95, 1.2]) {
    const x = at[0] + (vx / l) * far, z = at[2] + (vz / l) * far, floor = body.floor(x, z, at[1] + 1.7);
    if (floor < at[1] - 1.3 || floor < town.facts.water - 1.1 || body.held(x, floor, z).deep > 0.03) continue;
    body.set(x, floor + 0.05, z);
    Object.assign(me, { climb: { from: [at[0], at[1] + StandHigh, at[2]], u: 0 }, on: place === home ? 'home' : 'cay', high: body.at[1], raftYaw: null });
    ties(place);
    if (place === home && !state.arrived) {
      state.arrived = true;
      says('You are at the smoke.', 9);
    }
    return;
  }
}

function ties({ frame }) {
  const bow = state.pose.out([0, 0, 1.68]), [x, z] = frame.world(bow[0], bow[2]);
  if (me.on === 'home') {
    const post = [...state.posts].sort((a, b) => Math.hypot(a[0] - x, a[1] - z) - Math.hypot(b[0] - x, b[1] - z))[0];
    return worker.postMessage({ ties: [post[0], post[1], Math.max(1.4, Math.min(3, Math.hypot(post[0] - x, post[1] - z))), false] });
  }
  worker.postMessage({ ties: [x, z, 1.5, false] });
}

function eyeOf(dt) {
  const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), { pose } = state;
  let eye, roll = [0, 1, 0];
  if (me.on === 'raft') {
    const aside = Math.atan2(Math.sin(me.yaw - pose.yaw), Math.cos(me.yaw - pose.yaw)), lean = soft(me.sits) * 0.5 * Math.sign(aside) * soft((Math.abs(aside) - 0.06) / 0.4) * (Math.abs(aside) < 1.6 ? 1 : 0.4);
    me.lean = (me.lean ?? 0) + (lean - (me.lean ?? 0)) * (1 - Math.exp(-dt * 5));
    eye = pose.out([me.local[0] + me.lean, Deck + StandHigh + (SeatHigh - StandHigh) * soft(me.sits), me.local[2]]);
    const up = pose.axes[1].map((v, k) => v * Leans + (k === 1 ? 1 - Leans : 0)), l = Math.hypot(...up);
    roll = up.map((v) => v / l);
  } else eye = [here().body.at[0], me.high + StandHigh, here().body.at[2]];
  if (me.climb) {
    me.climb.u += dt / 0.75;
    const u = soft(me.climb.u), h = 0.18 * Math.sin(Math.PI * u);
    eye = eye.map((v, k) => me.climb.from[k] + (v - me.climb.from[k]) * u + (k === 1 ? h : 0));
    if (me.climb.u >= 1) me.climb = null;
  }
  return { eye, roll };
}

function coaches(speed) {
  const { said } = state, wait_ = (state.coached ?? 0) > state.clock;
  if (me.on !== 'raft' || !me.holds || (wait_ && !(aground() && !state.beached))) return;
  state.beached = aground();
  const off = said[17] - said[29], dock = Math.hypot(said[0] - crossing.home.dockHead[0], said[2] - crossing.home.dockHead[1]);
  if (aground()) says(touch ? 'She is ashore. <b>One tap</b> lets go; then walk off.' : 'She is ashore. <b>Click</b> to let go; then walk off.', 10);
  else if (dock < 60) says(touch ? 'Come alongside the dock, or run her up the beach beside it. Hauling the sail in slows her. <b>Two quick taps</b> let go.' : 'Come alongside the dock, or run her up the beach beside it. Hauling the sail in slows her. <b>Click</b> to let go.', 10, 'dock');
  else if (said[21] > 0.55) says(touch ? 'The sail shakes: haul it in, <b>right thumb down</b>, or turn away from the wind' : 'The sail shakes: haul it in, <b>S</b>, or turn away from the wind', 5);
  else if (off < -14 && speed < 2.2) says(touch ? 'It is hauled in hard for this wind: let it out, <b>right thumb up</b>' : 'It is hauled in hard for this wind: let it out, <b>W</b>', 5, 'out');
  else return;
  state.coached = state.clock + 14;
}

function frame(now) {
  requestAnimationFrame(frame);
  const dt = Math.min(0.1, (now - last) / 1000 || 0.016), began = performance.now();
  last = now;
  if (!state.said) return void (state.waits && !state.asked && ask(0.0125, 0, 0));
  if (state.paused) return;
  state.clock += dt;
  sized();
  chosen();
  const { said } = state, place = here(), pose = (state.pose = new Pose(said.subarray(0, 3), said.subarray(3, 7), place.frame)), speed = Math.hypot(said[7], said[9]);
  if (me.on === 'raft' && !state.held) {
    if (me.raftYaw != null) me.yaw += Math.atan2(Math.sin(pose.yaw - me.raftYaw), Math.cos(pose.yaw - me.raftYaw));
    me.raftYaw = pose.yaw;
  }
  const { steer, haul } = me.holds && !me.rows ? thumbs.pushed(keys) : { steer: 0, haul: 0 }, [vx, vz] = state.begun ? walks() : [0, 0];
  morning?.step(dt, [vx, vz]);
  if (state.begun && !state.held) (me.on === 'raft' ? aboard : ashore)(Math.min(dt, 0.05), vx, vz);
  me.jumped = false;
  ask(dt, steer, haul, morning?.oars(keys));
  const seen = eyeOf(dt), eye = state.held?.eye ?? seen.eye, way = state.held?.way ?? [Math.sin(me.yaw) * Math.cos(me.pitch), Math.sin(me.pitch), Math.cos(me.yaw) * Math.cos(me.pitch)], at = Told + 475 * 3;
  if (!state.begun) state.gone += dt;
  const other = place === cay ? home : cay, [ox, oz] = other.frame.here(...place.frame.world(eye[0], eye[2]));
  state.left = place.drawn.fill(eye, state.held ? 40 : 4, place.solid);
  if (!state.left && (state.turnabout = !state.turnabout)) other.drawn.fill(other === home ? [Math.max(1345, ox), 2.6, oz] : [ox, eye[1], oz], 2, other.solid);
  const wind = [...place.frame.way(said[10], said[12])];
  raft.shaped({ pose, points: said.subarray(Told, at), turn: said[18], ahead: said[19], helm: said[16], blows: [said[13], 0, said[15]], now: state.clock, hand: me.holds && !me.rows && me.sits > 0.6 ? [0.62, 0.42, -1.05] : null });
  water.told({ phases: said.subarray(at, at + 64), gusts: said.subarray(at + 64, at + 84), wind: [said[10], 0, said[12]], frame: place.frame, pose, speed, now: state.clock });
  const t = state.hour ?? morning?.light ?? 0.16;
  const figures = lives(dt, eye, place), wide = state.held?.fov ?? fov(), roll = state.held ? null : seen.roll;
  if (state.blind) {
    const cam = eyeMatrix(eye, way, wide, canvas.width / canvas.height, 0.07, 1600, roll ?? [0, 1, 0]);
    Object.assign(place.drawn, { seen: cam.seen, basis: { eye, f: cam.f, r: cam.r, u: cam.u } });
  } else place.drawn.frame({ eye, way, roll, fov: wide, t, clock: state.clock, shared: (Date.now() / 1000) % 86400, still: true, figures, deep: water, also: [morning?.draws ?? raft, place.other], skyTurn: place.skyTurn });
  place.drawn.terns?.step([eye], dt);
  heard.step({ felt: Math.hypot(said[13], said[15]) || Math.hypot(...wind), speed, shakes: me.sheeted ? said[21] : 0.5, slam: said[27], aboard: me.on === 'raft', now: state.clock });
  if (state.begun) coaches(speed);
  marked(steer, haul);
  paced(now, performance.now() - began);
}

function lives(dt, eye, place) {
  if (!place.life) return [];
  place.life.sees = () => true;
  place.life.hour('noon', eye, (Date.now() / 1000) % 86400, 0.4);
  return place.life.step(dt, (Date.now() / 1000) % 86400, eye, [{ at: me.on === 'raft' ? eye : place.body.at, low: StandHigh, vel: [0, 0, 0] }], place.drawn.can.folkTo);
}

function ask(dt, steer, haul, oars) {
  state.owes = Math.min(0.3, (state.owes ?? 0) + dt);
  if (state.asked && state.waits) return;
  Object.assign(state, { asked: true, waits: true });
  const on = me.on === 'raft', spare = state.spare;
  state.spare = null;
  worker.postMessage({ seconds: state.owes, steer, haul, oars, sheet: !!me.sheeted, said: spare, sailors: [{ on, x: me.local[0], z: me.local[2], oar: me.holds && !me.rows }] }, spare ? [spare.buffer] : []);
  state.owes = 0;
}

function paced(now, ms) {
  state.ms = state.ms * 0.95 + ms * 0.05;
  state.frames.push(now);
  if (state.frames.length > 90) state.frames.shift();
  state.rate = state.frames.length > 2 ? ((state.frames.length - 1) * 1000) / (now - state.frames[0]) : 0;
  if (state.frames.length > 80 && !state.held && !state.fixed) {
    if (state.rate < 38 && state.share > 0.55) Object.assign(state, { share: state.share * 0.88, frames: [] });
    else if (state.rate > 57 && state.share < 1) Object.assign(state, { share: Math.min(1, state.share * 1.05), frames: [] });
  }
  if (debug && Math.floor(now / 250) !== Math.floor((now - 16) / 250)) $('debug').textContent = `${state.rate.toFixed(0)} a second, ${canvas.width} x ${canvas.height}, the page ${state.ms.toFixed(1)} ms, the raft ${(state.spent ?? 0).toFixed(1)} ms beside it\n${Math.round(here().drawn.counted.triangles).toLocaleString('en')} triangles, ${here().drawn.counted.draws} draws\n${here().key} ${me.on}, ${Math.hypot(state.said[7], state.said[9]).toFixed(1)} m/s, sheet ${state.said[17].toFixed(0)} (best ${state.said[29].toFixed(0)}), oar ${state.said[16].toFixed(0)}, late ${state.late}`;
}

function marked(steer, haul) {
  for (const [id, t, x, y] of [['left', thumbs.oar, steer * 26, 0], ['right', thumbs.sheet, 0, -haul * 26]]) {
    const e = $(id);
    e.classList.toggle('on', !!t && me.holds);
    if (!t) continue;
    Object.assign(e.style, { left: `${t.x0}px`, top: `${t.y0}px` });
    e.style.setProperty('--x', `${x}px`);
    e.style.setProperty('--y', `${y}px`);
  }
}

function turnBy(dx, dy, k) {
  me.yaw += dx * k;
  me.pitch = Math.max(-1.45, Math.min(1.45, me.pitch - dy * k));
}

function onScreen(p) {
  const seen = here().drawn.seen, [a, b, c] = state.pose.out(p), w = seen[3] * a + seen[7] * b + seen[11] * c + seen[15];
  return w < 0.05 ? [1e9, 1e9] : [((seen[0] * a + seen[4] * b + seen[8] * c + seen[12]) / w * 0.5 + 0.5) * innerWidth, (0.5 - ((seen[1] * a + seen[5] * b + seen[9] * c + seen[13]) / w) * 0.5) * innerHeight];
}

function pointed(x, y) {
  if (me.on !== 'raft' || !state.pose) return false;
  const grips = [...[-2.5, -2, -1.75, -1.5, -1.3].map((z) => [0, 0.12, z]), [0.6, 0.05, -1]];
  return Math.min(...grips.map((p) => Math.hypot(...onScreen(p).map((v, k) => v - [x, y][k])))) < (touch ? 74 : 60);
}

addEventListener('keydown', (e) => {
  if (!state.begun) return;
  if (e.code === 'Space' && !e.repeat) me.jumped = true;
  if (e.code === 'KeyE' && !e.repeat) takes();
  if (e.code === 'Space' || e.code.startsWith('Arrow')) e.preventDefault();
  keys.add(e.code);
});
addEventListener('keyup', (e) => keys.delete(e.code));
addEventListener('blur', () => keys.clear());

canvas.addEventListener('pointerdown', (e) => {
  if (!state.begun) return;
  heard.begins();
  if (morning?.pressed(e)) return void e.preventDefault();
  const t = { id: e.pointerId, x0: e.clientX, y0: e.clientY, x: e.clientX, y: e.clientY, from: e.timeStamp, far: 0 };
  if (e.pointerType === 'mouse') {
    if (document.pointerLockElement ? pointed(innerWidth / 2, innerHeight / 2) || me.holds || (me.on === 'raft' && near(me.local)) : pointed(e.clientX, e.clientY)) takes();
    me.look = t;
    try {
      if (!document.pointerLockElement) canvas.requestPointerLock?.()?.catch?.(() => {});
    } catch {}
  } else if (me.holds && e.clientX < innerWidth / 2 && !thumbs.oar) thumbs.oar = t;
  else if (me.holds && e.clientX >= innerWidth / 2 && !thumbs.sheet) thumbs.sheet = t;
  else if (!me.holds && e.clientX < innerWidth / 2 && !me.stick) me.stick = t;
  else if (!me.look) me.look = t;
  try {
    canvas.setPointerCapture(e.pointerId);
  } catch {}
  e.preventDefault();
});
addEventListener('pointermove', (e) => {
  if (morning?.moved(e)) return;
  if (document.pointerLockElement) return turnBy(e.movementX, e.movementY, 0.0022);
  for (const t of [thumbs.oar, thumbs.sheet, me.stick, me.look]) {
    if (t?.id !== e.pointerId) continue;
    t.far += Math.abs(e.clientX - t.x) + Math.abs(e.clientY - t.y);
    if (t === me.look) turnBy(e.clientX - t.x, e.clientY - t.y, e.pointerType === 'mouse' ? 0.004 : 0.0062);
    if (t === thumbs.sheet) turnBy(e.clientX - t.x, 0, 0.0052);
    Object.assign(t, { x: e.clientX, y: e.clientY });
  }
});
const aground = () => state.said[24] > 0.5 && Math.hypot(state.said[0] - crossing.home.dockHead[0], state.said[2] - crossing.home.dockHead[1]) < 80 && Math.hypot(state.said[7], state.said[9]) < 0.6;

function twice(at) {
  const was = state.tapped ?? -1e9;
  state.tapped = at;
  return me.holds && (at - was < 700 || aground());
}

const lifted = (e) => {
  morning?.lifted(e);
  for (const [of, name] of [[thumbs, 'oar'], [thumbs, 'sheet'], [me, 'stick'], [me, 'look']]) {
    const t = of[name];
    if (t?.id !== e.pointerId) continue;
    of[name] = null;
    if (e.type === 'pointerup' && e.pointerType !== 'mouse' && t.far < 12 && e.timeStamp - t.from < 350 && (me.on === 'raft' && !me.holds && near(me.local) || pointed(e.clientX, e.clientY) || twice(e.timeStamp))) takes();
  }
};
addEventListener('pointerup', lifted);
addEventListener('pointercancel', lifted);
canvas.addEventListener('contextmenu', (e) => e.preventDefault());
canvas.addEventListener('webglcontextlost', () => location.reload());

$('go').addEventListener('click', () => {
  state.begun = true;
  $('begin').classList.add('gone');
  shown('back', !morning);
  if (morning && !touch) canvas.requestPointerLock?.()?.catch?.(() => {});
  heard.begins();
  says(touch ? '<b>Left thumb</b> walks, <b>right thumb</b> looks. Walk to the raft and on to her.' : '<b>W A S D</b> walks, the mouse looks. Walk to the raft and on to her.', 9);
});

$('back').addEventListener('click', (e) => {
  e.target.blur();
  backs();
});

function trouble(what) {
  $('trouble-said').textContent = what;
  shown('trouble', true);
}

if (debug) shown('debug', true);
window.sailing = { get morning() { return morning; }, state, me, onScreen, thumbs, keys, takes, get cay() { return cay; }, get home() { return home; }, get worker() { return worker; }, get crossing() { return crossing; }, get water() { return water; }, get raft() { return raft; }, get here() { return here(); } };
begins().catch((e) => {
  console.error(e);
  trouble(e.message);
});
