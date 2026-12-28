// A wooden platform with a rail over the clouds: looking round it is all there is to do, with the hour in one's hand and the weather in three words. #debug says its own milliseconds, reads and step; #hour=,weather=,moon=,yaw=,pitch=,eye=,fov=,clock=,step=,bare,settle= hold a moment for a picture.
import { Clouds, Ladder } from './clouds.js';
import { Platform, Wide, Deep } from './platform.js';

const $ = (id) => document.getElementById(id), Eyes = 1.62, High = 2250, Pace = 1.3, Off = 0.42;
const asked = Object.fromEntries(location.hash.slice(1).split(',').filter(Boolean).map((x) => x.split('=')).map(([k, v]) => [k, v ?? true])), number = (k, other) => (k in asked ? Number(asked[k]) : other);
const canvas = $('view'), gl = canvas.getContext('webgl2', { antialias: true, alpha: false, powerPreference: 'high-performance', preserveDrawingBuffer: 'bare' in asked });
const state = { yaw: (number('yaw', 262) * Math.PI) / 180, pitch: (number('pitch', -7) * Math.PI) / 180, at: [-1.9, 0.5], hour: number('hour', 17.35), weather: asked.weather ?? 'broken', moon: asked.moon ?? 'full', keys: new Set(), eye: number('eye', High), fov: number('fov', 0) };
let clouds, platform, last = 0, began = performance.now(), busy = false, worst = [];

const clock = (h) => `${String(Math.floor(h)).padStart(2, '0')}:${String(Math.floor((h % 1) * 60)).padStart(2, '0')}`;

function shown() {
  $('told').textContent = clock(state.hour);
  $('hour').value = state.hour;
  document.querySelectorAll('[data-weather]').forEach((b) => b.setAttribute('aria-pressed', b.dataset.weather === state.weather));
  $('moon').setAttribute('aria-pressed', state.moon === 'full');
}

async function changes(what) {
  if (busy) return;
  busy = true;
  Object.assign(state, what);
  shown();
  canvas.style.opacity = 0.25;
  await clouds.weather(state.weather, state.moon);
  canvas.style.opacity = 1;
  busy = false;
}

function walks(dt) {
  const k = state.keys, x = (k.has('KeyD') || k.has('ArrowRight')) - (k.has('KeyA') || k.has('ArrowLeft')), z = (k.has('KeyW') || k.has('ArrowUp')) - (k.has('KeyS') || k.has('ArrowDown'));
  if (!x && !z) return;
  const far = (Pace * dt) / Math.hypot(x, z), s = Math.sin(state.yaw), c = Math.cos(state.yaw), hold = (v, most) => Math.max(-most, Math.min(most, v));
  state.at = [hold(state.at[0] + (x * c + z * s) * far, Wide - Off), hold(state.at[1] + (z * c - x * s) * far, Deep - Off)];
}

function frame(now) {
  requestAnimationFrame(frame);
  const ms = last ? now - last : 0;
  last = now;
  walks(Math.min(ms, 60) / 1000);
  drawn(ms, 'clock' in asked ? Number(asked.clock) : (now - began) / 1000);
  worst.push(ms);
  if (worst.length > 60) told();
}

function drawn(ms, time, quiet = false) {
  const ratio = 'bare' in asked ? 1 : Math.min(devicePixelRatio || 1, 2), wide = Math.round(innerWidth * ratio), deep = Math.round(innerHeight * ratio);
  if (canvas.width !== wide || canvas.height !== deep) Object.assign(canvas, { width: wide, height: deep });
  const cy = Math.cos(state.pitch), way = [Math.sin(state.yaw) * cy, Math.sin(state.pitch), Math.cos(state.yaw) * cy], fov = state.fov || (innerHeight > innerWidth ? 74 : 62), eye = [state.at[0], state.eye + Eyes, state.at[1]];
  clouds.mountain = { at: [0, 0], top: state.eye - 0.6, slope: 1.15 };
  clouds.draw({ eye, way, fov, hour: state.hour, clock: time, wide: canvas.width, deep: canvas.height, ms, quiet });
  if (quiet) return;
  const { told: t, tans, right, over, forward } = clouds.before, up = t._SunDirection[1];
  if ('nowood' in asked) return;
  platform.draw({ eye: [state.at[0], Eyes, state.at[1]], right, over, forward, tans }, { sun: t._SunDirection, sunColour: t._SunColor.map((v, i) => v * Math.exp(-[0.05, 0.12, 0.26][i] / (Math.max(up, 0) + 0.06)) * Math.min(1, Math.max(0, up * 20 + 0.6))), top: t._AmbientTop, bottom: t._AmbientBottom.map((v, i) => v * 0.6 + t._SunColor[i] * Math.max(up, 0) * 0.28), flash: clouds.flashed(time).flash.map((v) => v * 0.02) }, clouds.seen);
}

function told() {
  const sorted = worst.sort((a, b) => a - b), middle = sorted[30], r = clouds.reads;
  worst = [];
  if (!('debug' in asked)) return;
  const card = gl.getExtension('WEBGL_debug_renderer_info');
  $('debug').textContent = [`${middle.toFixed(1)} ms a frame, the slowest of 60: ${sorted[59].toFixed(1)}`, `the card's own time: ${clouds.gpu ? `${clouds.gpu.toFixed(2)} ms` : 'not told by this browser'}`, `step: ${Ladder[clouds.step].name} (${clouds.step + 1} of ${Ladder.length})`, `rays a frame ${r.traced}, kept ${r.kept.join(' x ')}, shown ${r.shown.join(' x ')}`, `the sky stood in ${(clouds.took / 1000).toFixed(1)} s; shaders over half a second: ${Object.entries(clouds.spent).filter(([, t]) => t > 500).map(([n, t]) => `${n} ${(t / 1000).toFixed(1)} s`).join(', ') || 'none'}${clouds.come ? '' : '; the clouds are on their way'}`, card ? gl.getParameter(card.UNMASKED_RENDERER_WEBGL) : ''].join('\n');
}

let held = null;
canvas.addEventListener('pointerdown', (e) => {
  held = [e.clientX, e.clientY];
  canvas.setPointerCapture(e.pointerId);
});
canvas.addEventListener('pointermove', (e) => {
  if (!held) return;
  const turn = (state.fov || 62) / innerHeight * (Math.PI / 180);
  state.yaw -= (e.clientX - held[0]) * turn;
  state.pitch = Math.max(-1.45, Math.min(1.45, state.pitch + (e.clientY - held[1]) * turn));
  held = [e.clientX, e.clientY];
});
for (const n of ['pointerup', 'pointercancel']) canvas.addEventListener(n, () => (held = null));
addEventListener('keydown', (e) => {
  if (e.target !== $('hour')) state.keys.add(e.code);
});
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => state.keys.clear());
$('hour').addEventListener('input', (e) => {
  state.hour = Number(e.target.value);
  shown();
});
$('weather').addEventListener('click', (e) => e.target.dataset.weather && changes({ weather: e.target.dataset.weather }));
$('moon').addEventListener('click', () => changes({ moon: state.moon === 'full' ? 'none' : 'full' }));

async function starts() {
  if (!gl) throw new Error('This browser cannot draw it (it has no WebGL2).');
  for (const n of ['debug', 'bare']) document.body.classList.toggle(n, n in asked);
  shown();
  clouds = window.clouds = new Clouds(gl, 'clouds/');
  platform = new Platform(gl);
  await clouds.begins(state.weather, state.moon);
  clouds.took = performance.now() - began;
  if (asked.settle) await clouds.marching(state.eye + Eyes);
  if ('step' in asked) clouds.forced = Number(asked.step);
  window.held = state;
  if (asked.settle) {
    for (let k = 1; k <= Number(asked.settle); k++) {
      drawn(0, number('clock', 0), k < Number(asked.settle));
      if (k % 8 === 0) gl.readPixels(0, 0, 1, 1, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array(4));
    }
    gl.readPixels(0, 0, 1, 1, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array(4));
    document.title = 'settled';
    $('said').hidden = true;
  } else requestAnimationFrame(frame);
  document.body.classList.add('on');
  canvas.focus({ preventScroll: true });
}
starts().catch((e) => {
  $('said').textContent = e.message;
  document.title = `failed: ${e.message}`;
});
