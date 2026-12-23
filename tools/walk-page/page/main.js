// The page itself: the list of places to choose from, the wait while one comes, and the walk: keys and mouse, or two thumbs, moved through the body (body.js) and drawn (draw.js); one small button for the hour, the way back to where one began, and the places.
import { fetched } from './town.js';
import { Drawn } from './draw.js';
import { Body, Eye, Run, Solid, Walk } from './body.js';
import './sound.js';

const $ = (id) => document.getElementById(id), touch = matchMedia('(pointer: coarse)').matches;
const small = touch || Math.min(screen.width, screen.height) < 600, debug = location.hash.endsWith('debug');
const state = { t: 0.5, want: 0.5, yaw: 0, pitch: 0, keys: new Set(), stick: null, look: null, high: 0, walking: false };
const canvas = $('view');
let drawn = null, body = null, solid = null, list = [], began = 0, frames = [];

const shown = (id, on) => $(id).classList.toggle('on', on);
const wait = () => new Promise((r) => setTimeout(r, 0));

function kept(name, value) {
  try {
    if (value === undefined) return localStorage.getItem(name);
    localStorage.setItem(name, value);
  } catch {
    return null;
  }
}

async function choose() {
  state.walking = false;
  if (document.pointerLockElement) document.exitPointerLock();
  shown('bar', false);
  shown('panel', false);
  shown('wait', false);
  shown('places', true);
}

async function enter(place) {
  shown('places', false);
  shown('trouble', false);
  shown('wait', true);
  $('wait-name').textContent = place.name;
  $('wait-line').textContent = place.line;
  began = performance.now();
  const told = (share) => ($('wait-share').style.width = `${Math.round(share * 100)}%`);
  told(0.02);
  try {
    await wait();
    drawn ??= new Drawn(canvas, small);
    const town = await fetched(place.key, place.parts, (s) => told(s * 0.6));
    told(0.7);
    await wait();
    sized();
    drawn.take(town);
    solid = new Solid(town);
    body = new Body(solid, town.facts.water);
    const [x, up, z] = town.facts.eye, [lx, , lz] = town.facts.look;
    for (const c of solid.near(x, z, 3)) drawn.near(c, solid);
    told(0.85);
    await wait();
    for (let left = 1; left && performance.now() - began < 20000; ) {
      left = drawn.fill([x, (up ?? town.heightAt(x, z)) + 1.6, z], 60, solid);
      told(0.98 - Math.min(0.13, left / 3000));
      await wait();
    }
    body.set(x, up, z);
    state.high = body.at[1];
    state.yaw = Math.atan2(lx - x, lz - z);
    state.pitch = 0.05;
    state.t = state.want = Number(kept('hour') ?? 0.5);
    $('hour').value = state.t;
    state.walking = true;
    state.ready = performance.now() - began;
    state.bytes = place.bytes;
    shown('wait', false);
    shown('bar', true);
    $('hint').textContent = touch ? 'Left thumb walks, right thumb looks' : 'W A S D to walk, drag or click to look, Shift to run, Space to jump';
    shown('hint', true);
    setTimeout(() => shown('hint', false), 6000);
  } catch (e) {
    shown('wait', false);
    $('trouble-said').textContent = e.message;
    shown('trouble', true);
    console.error(e);
  }
}

function sized() {
  const most = small ? 1.5 : 2, k = Math.min(devicePixelRatio || 1, most) * (state.share ?? 1), w = Math.round(innerWidth * k), h = Math.round(innerHeight * k);
  if (canvas.width !== w || canvas.height !== h) Object.assign(canvas, { width: w, height: h });
}

function wish() {
  let x = 0, z = 0, runs = state.keys.has('ShiftLeft') || state.keys.has('ShiftRight');
  if (state.keys.has('KeyW') || state.keys.has('ArrowUp')) z++;
  if (state.keys.has('KeyS') || state.keys.has('ArrowDown')) z--;
  if (state.keys.has('KeyD')) x++;
  if (state.keys.has('KeyA')) x--;
  if (state.keys.has('ArrowLeft')) state.yaw -= 0.03;
  if (state.keys.has('ArrowRight')) state.yaw += 0.03;
  let much = x || z ? 1 : 0;
  if (state.stick) {
    const dx = state.stick.x - state.stick.x0, dy = state.stick.y - state.stick.y0, far = Math.hypot(dx, dy);
    if (far > 8) {
      x = dx / far;
      z = -dy / far;
      much = Math.min(1, far / 45);
      runs = far > 80;
    }
  }
  const m = Math.hypot(x, z) || 1, pace = much * (runs ? Run : Walk), s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  return [((x * c + z * s) / m) * pace, ((z * c - x * s) / m) * pace];
}

let last = 0, jumped = false;
function frame(now) {
  requestAnimationFrame(frame);
  if (!state.walking) return void (last = now);
  const dt = Math.min(0.05, (now - last) / 1000 || 0.016);
  last = now;
  sized();
  const at = body.at;
  for (const c of solid.near(at[0], at[2], 2.5)) if (!c.solid) drawn.near(c, solid);
  if (!state.held) {
    const [vx, vz] = wish();
    body.step(dt, vx * dt, vz * dt, jumped);
  }
  jumped = false;
  state.high += (body.at[1] - state.high) * (Math.abs(body.at[1] - state.high) > 3 ? 1 : 1 - Math.exp(-dt * 13));
  state.t += Math.max(-dt * 0.6, Math.min(dt * 0.6, state.want - state.t));
  const eye = state.held?.eye ?? [body.at[0], state.high + Eye, body.at[2]], way = state.held?.way ?? [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)];
  state.left = drawn.fill(eye, state.held ? 40 : 5, solid);
  const tall = innerHeight > innerWidth;
  drawn.frame({ eye, way, fov: state.held?.fov ?? (tall ? 76 : 64), t: state.t, clock: now / 1000, still: Math.abs(state.want - state.t) < 1e-3 });
  frames.push(now);
  if (frames.length > 90) frames.shift();
  const rate = frames.length > 2 ? ((frames.length - 1) * 1000) / (now - frames[0]) : 0;
  if (frames.length > 80 && !state.held) {
    if (rate < 38 && (state.share ?? 1) > 0.55) {
      state.share = (state.share ?? 1) * 0.88;
      frames = [];
    } else if (rate > 57 && (state.share ?? 1) < 1) {
      state.share = Math.min(1, (state.share ?? 1) * 1.05);
      frames = [];
    }
  }
  if (debug && Math.floor(now / 250) !== Math.floor((now - dt * 1000) / 250)) $('debug').textContent = `${rate.toFixed(0)} a second, ${canvas.width} x ${canvas.height}\n${Math.round(drawn.counted.triangles).toLocaleString('en')} triangles, ${drawn.counted.draws} draws (shadows ${Math.round(drawn.shadowed.triangles).toLocaleString('en')})\n${(state.bytes / 1e6).toFixed(2)} MB, ${(state.ready / 1000).toFixed(1)} s to walk, ${state.left} to lay\nat ${eye.map((v) => v.toFixed(1)).join(' ')}`;
}

function turnBy(dx, dy, k) {
  state.yaw += dx * k;
  state.pitch = Math.max(-1.45, Math.min(1.45, state.pitch - dy * k));
}

addEventListener('keydown', (e) => {
  if (!state.walking) return;
  if (e.code === 'Space' && !e.repeat) jumped = true;
  if (e.code === 'Space' || e.code.startsWith('Arrow')) e.preventDefault();
  state.keys.add(e.code);
});
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => state.keys.clear());

canvas.addEventListener('pointerdown', (e) => {
  shown('panel', false);
  if (e.pointerType === 'mouse') {
    state.look = { id: e.pointerId, x: e.clientX, y: e.clientY };
    if (!document.pointerLockElement)
      try {
        canvas.requestPointerLock?.()?.catch?.(() => {});
      } catch {}
  } else if (e.clientX < innerWidth / 2 && !state.stick) state.stick = { id: e.pointerId, x0: e.clientX, y0: e.clientY, x: e.clientX, y: e.clientY };
  else if (!state.look) state.look = { id: e.pointerId, x: e.clientX, y: e.clientY, from: performance.now(), far: 0 };
  try {
    canvas.setPointerCapture(e.pointerId);
  } catch {}
  e.preventDefault();
});
addEventListener('pointermove', (e) => {
  if (document.pointerLockElement) return turnBy(e.movementX, e.movementY, 0.0022);
  if (state.stick?.id === e.pointerId) Object.assign(state.stick, { x: e.clientX, y: e.clientY });
  if (state.look?.id !== e.pointerId) return;
  turnBy(e.clientX - state.look.x, e.clientY - state.look.y, e.pointerType === 'mouse' ? 0.004 : 0.0062);
  state.look.far += Math.abs(e.clientX - state.look.x) + Math.abs(e.clientY - state.look.y);
  Object.assign(state.look, { x: e.clientX, y: e.clientY });
});
const lifted = (e) => {
  if (state.stick?.id === e.pointerId) state.stick = null;
  if (state.look?.id === e.pointerId) {
    if (e.type === 'pointerup' && e.pointerType !== 'mouse' && state.look.far < 8 && performance.now() - state.look.from < 250) jumped = true;
    state.look = null;
  }
};
addEventListener('pointerup', lifted);
addEventListener('pointercancel', lifted);
canvas.addEventListener('contextmenu', (e) => e.preventDefault());
canvas.addEventListener('webglcontextlost', () => location.reload());

$('button').addEventListener('click', () => {
  if (document.pointerLockElement) document.exitPointerLock();
  shown('panel', !$('panel').classList.contains('on'));
});
$('hour').addEventListener('input', (e) => {
  state.want = Number(e.target.value);
  kept('hour', e.target.value);
});
$('back').addEventListener('click', () => {
  body.back();
  shown('panel', false);
});
$('others').addEventListener('click', choose);
$('again').addEventListener('click', choose);

async function start() {
  const r = await fetch('places.json'), said = await r.json();
  list = said.places;
  $('title').textContent = said.title;
  $('said').textContent = said.said;
  for (const p of list) {
    const b = document.createElement('button');
    if (p.picture) {
      const i = document.createElement('img');
      i.src = p.picture;
      i.alt = '';
      b.append(i);
    }
    const name = document.createElement('strong'), line = document.createElement('span');
    name.textContent = p.name;
    line.textContent = p.line;
    b.append(name, line);
    b.addEventListener('click', () => enter(p));
    $('list').append(b);
  }
  if (debug) shown('debug', true);
  const asked = list.find((p) => location.hash.startsWith(`#${p.key}`));
  if (asked) enter(asked);
  else shown('places', true);
  requestAnimationFrame(frame);
}

window.walk = { state, get body() { return body; }, get drawn() { return drawn; }, get solid() { return solid; } };
start().catch((e) => {
  $('trouble-said').textContent = e.message;
  shown('trouble', true);
});
