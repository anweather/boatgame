// The lamp's page: begins a night, hands the keys, the mouse or two thumbs to the body, steps, draws and sounds it. The one place that touches the page.
import { Drawn, carried, inHand, lidOn, standing } from './draw.js';
import { Together } from './friends.js';
import { Game } from './game.js';
import { LampSeen$, LidLampShape$ } from './rules.js';
import { Sound } from './sound.js';
import { Hut, Places, swell } from './world.js';

const $ = (id) => document.getElementById(id), canvas = $('see'), touch = matchMedia('(pointer: coarse)').matches, down = new Set();
let drawn, sound, game, friends, room, last = 0, slow = 0, frames = 0;
const Keys = { KeyW: [0, 1], ArrowUp: [0, 1], KeyS: [0, -1], ArrowDown: [0, -1], KeyA: [-1, 0], ArrowLeft: [-1, 0], KeyD: [1, 0], ArrowRight: [1, 0] };

function pressed() {
  let x = 0, y = 0;
  for (const k of down) if (Keys[k]) [x, y] = [x + Keys[k][0], y + Keys[k][1]];
  game.keys = { x: Math.max(-1, Math.min(1, x)), y: Math.max(-1, Math.min(1, y)) };
}

addEventListener('keydown', (e) => {
  if (!game || e.repeat) return;
  down.add(e.code);
  if (e.code === 'Space' || e.code === 'KeyE') game.hand = true;
  if (Keys[e.code] || e.code === 'Space') e.preventDefault();
  pressed();
});
addEventListener('keyup', (e) => {
  if (!game) return;
  down.delete(e.code);
  if (e.code === 'Space' || e.code === 'KeyE') game.hand = false;
  pressed();
});
addEventListener('blur', () => {
  down.clear();
  if (game) (pressed(), (game.hand = false));
});
canvas.addEventListener('contextmenu', (e) => e.preventDefault());
canvas.addEventListener('mousedown', () => {
  if (!game || touch) return;
  if (document.pointerLockElement !== canvas) canvas.requestPointerLock?.()?.catch?.(() => {});
  else game.hand = true;
});
addEventListener('mouseup', () => game && !touch && (game.hand = false));
addEventListener('mousemove', (e) => game && document.pointerLockElement === canvas && game.looks(e.movementX * 0.0022, e.movementY * 0.0022));

const thumbs = new Map();
canvas.addEventListener('pointerdown', (e) => game && e.pointerType !== 'mouse' && thumbs.set(e.pointerId, { left: e.clientX < innerWidth * 0.42, x: e.clientX, y: e.clientY, lx: e.clientX, ly: e.clientY }));
addEventListener('pointermove', (e) => {
  const t = thumbs.get(e.pointerId);
  if (!t || !game) return;
  if (t.left) {
    const c = (v) => (Math.abs(v) < 0.22 ? 0 : Math.max(-1, Math.min(1, v)));
    game.keys = { x: c((e.clientX - t.x) / 52), y: c((t.y - e.clientY) / 52) };
  } else game.looks((e.clientX - t.lx) * 0.005, (e.clientY - t.ly) * 0.005);
  Object.assign(t, { lx: e.clientX, ly: e.clientY });
});
for (const k of ['pointerup', 'pointercancel']) addEventListener(k, (e) => {
  if (thumbs.get(e.pointerId)?.left && game) game.keys = { x: 0, y: 0 };
  thumbs.delete(e.pointerId);
});
$('lid').addEventListener('pointerdown', (e) => (e.preventDefault(), $('lid').setPointerCapture(e.pointerId), game && (game.hand = true)));
for (const k of ['pointerup', 'pointercancel']) $('lid').addEventListener(k, () => game && (game.hand = false));

function begins(mode) {
  if (!sound && window.AudioContext) sound = new Sound();
  sound?.a.resume();
  friends?.stop?.();
  game = new Game({ alone: mode !== 'friends', answers: !location.hash.includes('quiet') });
  friends = mode === 'friends' && room ? new Together(room, game) : null;
  $('begin').classList.add('off');
  $('end').classList.add('off');
  $('waits').classList.toggle('off', mode !== 'friends');
  document.body.classList.toggle('touch', touch);
  if (!touch) canvas.requestPointerLock?.()?.catch?.(() => {});
  window.places = Places;
  window.lamp = { game, drawn, frame, friends };
}
for (const b of document.querySelectorAll('[data-mode]')) b.addEventListener('click', () => begins(b.dataset.mode));
$('again').addEventListener('click', () => ($('end').classList.add('off'), $('begin').classList.remove('off'), (game = null)));

function shown() {
  game.aside = innerWidth < innerHeight ? 0.13 : 0.3;
  const g = game, o = g.other, mine = g.lampAt, e = g.eye, y = g.bob, yaw = g.look, open = g.lid.open, k = g.rowing;
  const things = [{ of: 'places', place: standing([0, 0], 0, 0), cut: 0 }, { of: 'raft', place: standing(g.at, y - 0.12, g.yaw, 0.012 * Math.sin(g.now * 0.8)), cut: y - 0.1, fill: 0 }];
  const flick = 0.93 + 0.05 * Math.sin(g.now * 11) + 0.03 * Math.sin(g.now * 23.7), lamps = [{ at: [mine[0], mine[1] - 0.015, mine[2]], on: open * flick }], points = [];
  things.push({ of: 'lamp', place: inHand(mine, yaw), burns: open * flick, own: 1, fill: 0.02 }, { of: 'lid', place: lidOn(mine, yaw, open), own: 1, fill: 0.02 });
  if (k < 0.5) {
    const reach = g.lid.held ? 1 : 0;
    g.reach = (g.reach ?? 0) + (reach - (g.reach ?? 0)) * 0.45;
    things.push({ of: 'left', place: carried(mine, yaw, [0.005, 0.185, -0.035], 0.5), fill: 0.012 });
    const lid = LidLampShape$.LidHeld, r = g.reach, up = open, a = [0.03, lid.y + 0.012 + up * 0.13, lid.z + 0.005 - up * 0.13], rest = [0.3, -0.2, 0.0];
    things.push({ of: 'right', place: carried(mine, yaw, a.map((v, i) => rest[i] + (v - rest[i]) * r), 0.25 - 0.5 * up * r), fill: 0.012 });
  }
  if (open > 0.05) points.push({ at: lamps[0].at, wide: 0.62, bright: 0.2 * open * flick });
  if (o.here) {
    const l = g.lampOf(o), near = Math.hypot(l[0] - e[0], l[2] - e[2]), h = swell(o.at[0], o.at[1], g.now), up = o.line.Open ? 1 : 0;
    if (near < 700) things.push({ of: 'raft', place: standing(o.at, h - 0.12, o.yaw, 0.012 * Math.sin(g.now * 0.8 + 2)), cut: h - 0.1 }, { of: 'body', place: standing(o.at, h, o.yaw), cut: h });
    if (near < 200) things.push({ of: 'lamp', place: inHand(l, o.yaw), burns: up }, { of: 'lid', place: lidOn(l, o.yaw, up) });
    lamps.push({ at: l, on: o.seen ? 1 : 0 });
    if (o.seen) {
      points.push({ at: l, pixels: LampSeen$.Pixels(o.reaches, o.needs), bright: LampSeen$.Bright(o.reaches, o.needs) });
      if (near < 200) points.push({ at: l, wide: 0.8, bright: 0.3 });
    }
  }
  if (g.hut.seen) {
    const at = [Hut.at[0], Hut.high, Hut.at[1]];
    points.push({ at, pixels: LampSeen$.Pixels(g.hut.reaches, g.hut.needs), bright: LampSeen$.Bright(g.hut.reaches, g.hut.needs) });
    lamps.push({ at, on: 1 });
  }
  drawn.frame({ eye: e, way: g.way, fov: innerWidth < innerHeight ? 82 : 66, now: g.now, dark: g.dark, dawn: g.dawn, lamps, things, points });
}

function frame(dt, draw = true) {
  game.step(dt);
  friends?.step(dt);
  if (!draw) return;
  shown();
  if (friends && game.other.here) $('waits').classList.add('off');
  if (game.met && game.now - game.met.at > 9 && $('end').classList.contains('off') && !game.told) {
    game.told = true;
    const s = Math.round(game.met.at);
    $('told').textContent = `You found each other ${game.met.place.said}, in ${Math.floor(s / 60)} min ${s % 60} s.`;
    $('end').classList.remove('off');
    document.exitPointerLock?.();
  }
}

function loop(now) {
  requestAnimationFrame(loop);
  const real = (now - last) / 1000;
  last = now;
  if (!game || window.held) return;
  frame(Math.min(real, 0.1));
  sound?.step(game, Math.min(real, 0.1));
  slow = slow * 0.95 + real * 0.05;
  if (++frames % 60 === 0 && slow > 0.03 && (drawn.less ?? 1) > 0.5) drawn.less = (drawn.less ?? 1) * 0.8;
}

if (touch) $('how').textContent = 'Your left thumb rows, your right thumb looks. Hold the round button to put your hand on the lid.';
try {
  drawn = new Drawn(canvas);
  window.claude?.use?.('room').then(async (rooms) => {
    if (!rooms) return;
    room = await rooms.join('a-lamp-with-a-lid');
    $('friends').classList.remove('off');
  }).catch(() => {});
  requestAnimationFrame(loop);
} catch (e) {
  $('trouble').textContent = 'This page needs WebGL 2, and this browser has none to give.';
  console.error(e);
}
