// The page: one stands on the ledge in the dark, the lamps come slowly, and then one goes down and everywhere; the walk by keys and mouse or by two thumbs, ladders, a seat in one of the boats that are rowed over the lake (swim to it, or from the list; a jump leaves it), the day of ten minutes in which the Light has the middle three, and a small list of places to stand at once.
import { Body, Eye, Ladder, Run, Solid, Walk } from './body.js';
import { Ears } from './ears.js';
import { Hall, sent, solidOf } from './hall.js';
import { Life } from './life.js';
import { Crowd, Folk } from './people.js';

const $ = (id) => document.getElementById(id), touch = matchMedia('(pointer: coarse)').matches;
const Day = 600, Bright = 190, LightFrom = 12 - 21 / 60, LightTo = 12 + 21 / 60;
export const state = { yaw: 0, pitch: 0, keys: new Set(), stick: null, look: null, at: 0, walking: false, held: null, share: 0.02, opens: 0, ladder: null, boat: null, clock: 0, shift: 0 };
let hall, body, solid, life, crowd, was = 0, fresh = true, step = 0;

export function hourOf(seconds) {
  const s = ((seconds % Day) + Day) % Day, rest = Day - Bright, before = rest * (LightFrom / (24 - LightTo + LightFrom));
  if (s < before) return (s / before) * LightFrom;
  if (s < before + Bright) return LightFrom + ((s - before) / Bright) * (LightTo - LightFrom);
  return LightTo + ((s - before - Bright) / (rest - before)) * (24 - LightTo);
}

export function secondsOf(hour) {
  const rest = Day - Bright, before = rest * (LightFrom / (24 - LightTo + LightFrom));
  if (hour < LightFrom) return (hour / LightFrom) * before;
  if (hour < LightTo) return before + ((hour - LightFrom) / (LightTo - LightFrom)) * Bright;
  return before + Bright + ((hour - LightTo) / (24 - LightTo)) * (rest - before);
}

async function begin() {
  const canvas = $('view'), gl = canvas.getContext('webgl2', { antialias: false, alpha: false, powerPreference: 'high-performance' });
  if (!gl) return void ($('says').textContent = 'This needs WebGL 2, and this browser has none.');
  const [town, folk] = await Promise.all([sent((n) => ($('bar').style.width = `${n * 100}%`)), fetch('folk.json').then((r) => r.json()).then(async (many) => {
    const all = await Folk.fetched(many.all), looks = all.looks, own = await all.joined('hollow', many.hollow);
    own.looks = [...looks, ...own.looks];
    return own;
  })]);
  $('bar').style.width = '80%';
  hall = new Hall(gl, town, { phone: touch && Math.min(innerWidth, innerHeight) < 600 });
  town.facts.cell = 24;
  const cells = town.cells.filter((c) => c.layer < 3);
  solid = new Solid({ facts: town.facts, cells, heightAt: () => -Infinity });
  solid.fills = (x, z) => solid.near(x, z, 9).forEach((c) => c.solid || solid.binned(c, solidOf(c, town.facts.looks)));
  body = new Body(solid, 0);
  const P = hall.programs;
  crowd = new Crowd(gl, folk, { person: P.person, shade: P.personCast, foot: P.footprint });
  life = new Life(folk, town.facts, (x, z, most) => {
    if (!solid.ready(x, z)) solid.fills(x, z);
    const y = solid.over(x, z, most - 3, most);
    return y > -99 ? y : null;
  });
  const [x, y, z] = town.facts.ledge;
  goes([x - 2.6, y, z - 3.4], [town.facts.looks_from_ledge[0], -0.12, town.facts.looks_from_ledge[2]]);
  state.at = secondsOf(6.6);
  listed();
  Object.assign(window, { hollow: { state, hall, body, solid, life, crowd, hourOf, secondsOf, goes } });
  $('bar').style.width = '100%';
  document.body.classList.add('ready');
  $('go').onclick = () => {
    state.walking = true;
    state.began = performance.now();
    document.body.classList.add('walking');
    Ears.opened(town.facts).then((e) => (state.ears = e)).catch((e) => console.warn(e.message));
    if (!touch) canvas.requestPointerLock?.()?.catch?.(() => {});
  };
  if (location.hash === '#still') document.body.classList.add('walking', 'still');
  hands(canvas);
  requestAnimationFrame(turn);
}

export function goes(at, way) {
  solid.fills(at[0], at[2]);
  body.home = null;
  body.set(at[0], at[1] + 0.4, at[2]);
  state.ladder = null;
  state.boat = undefined;
  state.yaw = Math.atan2(way[0], way[2]);
  state.pitch = Math.asin(way[1] / Math.hypot(...way));
}

const Spots = [
  ['The ledge', [-110.6, 30, -61.4], [0.86, -0.12, 0.5]], ['The first street', [-88, 1.6, 42.2], [0.97, -0.02, -0.22]], ['The market', [-3, 3, 27.4], [0.95, 0.02, -0.3]], ['White lane', [-27, 7, 64], [-0.95, 0, 0.27]], ['The top of the year stair', [8, 18, 98.6], [0, -0.3, -1]],
  ['The ladder to the hung houses', [71.4, 18, 65.6], [-0.3, 0.45, 0.8]], ['The smithy', [27.4, 9, -40.6], [0.25, -0.05, -1]], ['The jetty', [-66.6, 1.72, 8], [0.3, 0.02, 1]], ['The water gate', [103, 1.4, -77.4], [0.75, 0, -0.6]], ['The green day', [135, 0.9, -119], [0.35, 0.05, -1]],
];

function listed() {
  for (const [name, at, way] of Spots) {
    const b = document.createElement('button');
    b.textContent = name;
    b.onclick = () => {
      goes(at, way);
      state.share = 1;
      $('more').open = false;
    };
    $('places').append(b);
  }
  const b = document.createElement('button');
  b.textContent = 'In a boat on the lake';
  b.onclick = () => {
    state.boat = life.boats[0];
    state.turned = undefined;
    state.yaw = state.boat.own.yaw;
    state.pitch = 0;
    $('more').open = false;
  };
  $('places').append(b);
  $('hour').oninput = (e) => (state.at = Number(e.target.value));
  $('sound').onclick = (e) => {
    const c = state.ears?.context;
    if (!c) return;
    const quiet = c.state === 'running';
    if (quiet) c.suspend();
    else c.resume();
    e.target.textContent = quiet ? 'Sound: off' : 'Sound: on';
  };
  $('light').onclick = () => {
    state.at = secondsOf(12 - 24 / 60);
    $('more').open = false;
  };
}

function hands(canvas) {
  const names = { KeyW: 'w', ArrowUp: 'w', KeyS: 's', ArrowDown: 's', KeyA: 'a', ArrowLeft: 'a', KeyD: 'd', ArrowRight: 'd', ShiftLeft: 'run', ShiftRight: 'run', Space: 'leap' };
  addEventListener('keydown', (e) => {
    if (names[e.code]) {
      state.keys.add(names[e.code]);
      e.preventDefault();
    }
  });
  addEventListener('keyup', (e) => state.keys.delete(names[e.code]));
  addEventListener('blur', () => state.keys.clear());
  addEventListener('mousemove', (e) => {
    if (document.pointerLockElement === canvas || e.buttons & 1) looks(e.movementX, e.movementY, 0.0022);
  });
  canvas.addEventListener('click', () => state.walking && !touch && canvas.requestPointerLock?.()?.catch?.(() => {}));
  const thumbs = new Map();
  canvas.addEventListener('touchstart', (e) => {
    for (const t of e.changedTouches) {
      const left = t.clientX < innerWidth * 0.45 && ![...thumbs.values()].some((h) => h.left);
      thumbs.set(t.identifier, { left, x: t.clientX, y: t.clientY, fx: t.clientX, fy: t.clientY, when: performance.now(), far: 0 });
    }
    e.preventDefault();
  }, { passive: false });
  canvas.addEventListener('touchmove', (e) => {
    for (const t of e.changedTouches) {
      const h = thumbs.get(t.identifier);
      if (!h) continue;
      h.far += Math.hypot(t.clientX - h.x, t.clientY - h.y);
      if (h.left) state.stick = [(t.clientX - h.fx) / 55, (t.clientY - h.fy) / 55].map((v) => Math.max(-1.6, Math.min(1.6, v)));
      else looks(t.clientX - h.x, t.clientY - h.y, 0.0052);
      Object.assign(h, { x: t.clientX, y: t.clientY });
    }
    e.preventDefault();
  }, { passive: false });
  const ends = (e) => {
    for (const t of e.changedTouches) {
      const h = thumbs.get(t.identifier);
      if (h?.left) state.stick = null;
      else if (h && h.far < 8 && performance.now() - h.when < 250) state.keys.add('leap'), setTimeout(() => state.keys.delete('leap'), 120);
      thumbs.delete(t.identifier);
    }
  };
  canvas.addEventListener('touchend', ends);
  canvas.addEventListener('touchcancel', ends);
}

function looks(dx, dy, by) {
  state.yaw += dx * by;
  state.pitch = Math.max(-1.45, Math.min(1.45, state.pitch - dy * by));
}

function walks(dt) {
  const k = state.keys, on = state.stick ? -state.stick[1] : (k.has('w') ? 1 : 0) - (k.has('s') ? 1 : 0), side = state.stick ? state.stick[0] : (k.has('d') ? 1 : 0) - (k.has('a') ? 1 : 0), much = Math.min(1, Math.hypot(on, side)), run = k.has('run') || (state.stick && Math.hypot(...state.stick) > 1.35);
  const s = Math.sin(state.yaw), c = Math.cos(state.yaw), pace = (run ? Run : Walk * 1.25) * dt, n = Math.hypot(on, side) || 1, dx = ((s * on + c * side) / n) * much * pace, dz = ((c * on - s * side) / n) * much * pace, leaps = k.has('leap');
  solid.fills(body.at[0], body.at[2]);
  if (state.boat) {
    k.delete('leap');
    return rides(leaps);
  }
  if (much > 0) state.ladder ??= Ladder.met(hall.town.facts.ladders, body, dx, dz);
  if (state.ladder) {
    const l = state.ladder.ladder, up = [l.head[0] - l.foot[0], l.head[2] - l.foot[2]], faces = Math.sign(s * up[0] + c * up[1]) || 1;
    if (state.ladder.step(dt, state.ladder.way * (on * (faces > 0 ? 1 : -1)), body)) state.ladder = null;
    return;
  }
  body.step(dt, dx, dz, leaps);
  k.delete('leap');
  const b = life.boats.find((o) => Math.hypot(o.own.at[0] - body.at[0], o.own.at[2] - body.at[2]) < 1.7);
  if (b && body.swims && state.clock - (state.left ?? -9) > 3) state.boat = b;
  if (much > 0) step += Math.hypot(dx, dz);
}

function rides(leaps) {
  const { at, yaw } = state.boat.own, s = Math.sin(yaw), c = Math.cos(yaw);
  body.at = [at[0] - s * 1.25, at[1] - 0.42, at[2] - c * 1.25];
  Object.assign(body, { up: 0, stands: true, swims: false });
  if (state.turned !== undefined) state.yaw += ((yaw - state.turned + Math.PI * 3) % (Math.PI * 2)) - Math.PI;
  state.turned = yaw;
  if (!leaps) return;
  state.boat = state.turned = undefined;
  state.left = state.clock;
  body.at = [at[0] + c * 1.6, -1, at[2] - s * 1.6];
}

function turn(now) {
  requestAnimationFrame(turn);
  const dt = Math.min(0.05, (now - was) / 1000 || 0);
  was = now;
  if (document.hidden || (document.body.classList.contains('still') && !state.draw)) return;
  frame(dt);
  if (state.draw) state.draw--;
}

export function frame(dt, exact) {
  const scale = state.scale ?? (hall.phone ? Math.min(devicePixelRatio, 1.6) : Math.min(devicePixelRatio, 1.5)) * (state.eases ?? 1), canvas = hall.gl.canvas, wide = Math.max(8, Math.round(innerWidth * scale)), high = Math.max(8, Math.round(innerHeight * scale));
  if (canvas.width !== wide || canvas.height !== high) Object.assign(canvas, { width: wide, height: high });
  hall.sized(wide, high);
  if (state.walking) {
    state.at = (state.at + dt) % Day;
    walks(dt);
  }
  state.clock += dt;
  const hour = state.hour ?? hourOf(state.at), minutes = (hour - 12) * 60;
  if (document.activeElement !== $('hour')) $('hour').value = state.at;
  hall.clock = state.clock;
  hall.light(minutes, hour);
  const bob = state.walking && !state.held ? Math.sin(step * 4.4) * 0.022 : 0, eye = state.held?.eye ?? [body.at[0], body.at[1] + Eye + bob, body.at[2]], cp = Math.cos(state.pitch), way = state.held?.way ?? [Math.sin(state.yaw) * cp, Math.sin(state.pitch), Math.cos(state.yaw) * cp];
  const alive = life.step(dt, { clock: state.clock, minutes, hour, spot: hall.at, eye, jump: exact || fresh });
  fresh = false;
  const share = Math.max(0, Math.min(1, (20.5 - Math.abs(minutes)) / 3));
  const asleep = Math.max(0, Math.min(1, hour > 12 ? (hour - 21.4) / 1.2 : (5.9 - hour) / 1.2));
  hall.dims = (1 - 0.42 * share) * (1 - 0.45 * asleep);
  const list = alive.hands.map((h) => [Math.hypot(h[0] - eye[0], h[1] - eye[1], h[2] - eye[2]), h]).sort((a, b) => a[0] - b[0]).slice(0, 3).map((x) => x[1]);
  if (state.held ? state.held.lamp : state.walking) list.unshift([eye[0] + Math.cos(state.yaw) * 0.3 + Math.sin(state.yaw) * 0.25, eye[1] - 0.55, eye[2] - Math.sin(state.yaw) * 0.3 + Math.cos(state.yaw) * 0.25, (state.held ? 1.1 : 0.42) * (1 - 0.8 * share)]);
  hall.hands.fill(0);
  list.slice(0, 4).forEach((h, i) => {
    hall.hands.set(h, i * 4);
    hall.tints.set([1, 0.6, 0.3, 0], i * 4);
  });
  hall.wakes.fill(0);
  life.wakes.forEach((w, i) => hall.wakes.set(w, i * 4));
  hall.halosNow(life.winks(state.clock, minutes), alive.carried);
  const long = state.began ? (performance.now() - state.began) / 1000 : 0;
  state.ears?.hears(dt, { eye, way, steps: step, minutes, night: hour < 5.6 || hour > 22.2 });
  hall.opens = state.held ? 1 : Math.min(1, 0.02 + (long / 26) ** 1.7);
  hall.draw(eye, way, state.held?.fov ?? (innerHeight > innerWidth ? 78 : 66), { ...alive, crowd }, state.held ? state.share : 1 - Math.exp(-dt * 0.7));
  paced(dt);
  return hall.counted;
}

let slow = 0;
function paced(dt) {
  if (!state.walking || state.held) return;
  slow = slow * 0.97 + (dt > 0.03 ? 0.03 : 0);
  if (slow > 0.75 && (state.eases ?? 1) > 0.5) {
    state.eases = (state.eases ?? 1) * 0.84;
    slow = 0;
  }
}

begin().catch((e) => {
  $('says').textContent = `It would not open: ${e.message}`;
  document.body.classList.add('failed');
  throw e;
});
