// The diving bell's page: begins a round, hands the keys, the mouse or two thumbs to the body, steps, draws and sounds it. The one place that touches the page.
import { Drawn } from './draw.js';
import { Together } from './friends.js';
import { Game, Hold, Is, Place } from './game.js';
import { BellSea$ } from './rules.js';
import { Scene } from './scene.js';
import { Sound } from './sound.js';

const $ = (id) => document.getElementById(id), canvas = $('see'), touch = matchMedia('(pointer: coarse)').matches, down = new Set();
let drawn, scene, sound, game, friends, room, last = 0, over = 0, said = [], roll = 0;

const Keys = { KeyW: [0, 1], ArrowUp: [0, 1], KeyS: [0, -1], ArrowDown: [0, -1], KeyA: [-1, 0], ArrowLeft: [-1, 0], KeyD: [1, 0], ArrowRight: [1, 0] };

function pressed() {
  let x = 0, y = 0;
  for (const k of down) if (Keys[k]) [x, y] = [x + Keys[k][0], y + Keys[k][1]];
  game.keys = { x: Math.max(-1, Math.min(1, x)), y: Math.max(-1, Math.min(1, y)), up: down.has('Space') };
}

addEventListener('keydown', (e) => {
  if (!game || e.repeat) return;
  down.add(e.code);
  if (e.code === 'KeyQ') game.press(0);
  if (e.code === 'KeyE') game.press(1);
  if (Keys[e.code] || e.code === 'Space') e.preventDefault();
  pressed();
});
addEventListener('keyup', (e) => {
  if (!game) return;
  down.delete(e.code);
  if (e.code === 'KeyQ') game.let(0);
  if (e.code === 'KeyE') game.let(1);
  pressed();
});
addEventListener('blur', () => {
  down.clear();
  if (game) (pressed(), game.let(0), game.let(1));
});
canvas.addEventListener('contextmenu', (e) => e.preventDefault());
canvas.addEventListener('mousedown', (e) => {
  if (!game || touch) return;
  if (document.pointerLockElement !== canvas) return void canvas.requestPointerLock?.()?.catch?.(() => {});
  game.press(e.button === 2 ? 1 : 0);
});
addEventListener('mouseup', (e) => game && !touch && game.let(e.button === 2 ? 1 : 0));
addEventListener('mousemove', (e) => game && document.pointerLockElement === canvas && game.looks(e.movementX * 0.0023, e.movementY * 0.0023));

const thumbs = new Map();
canvas.addEventListener('pointerdown', (e) => {
  if (!game || e.pointerType === 'mouse') return;
  thumbs.set(e.pointerId, { left: e.clientX < innerWidth * 0.45, x: e.clientX, y: e.clientY, lx: e.clientX, ly: e.clientY });
});
addEventListener('pointermove', (e) => {
  const t = thumbs.get(e.pointerId);
  if (!t || !game) return;
  if (t.left) {
    const c = (v) => (Math.abs(v) < 0.18 ? 0 : Math.max(-1, Math.min(1, v)));
    game.keys = { x: c((e.clientX - t.x) / 48), y: c((t.y - e.clientY) / 48), up: false };
  } else game.looks((e.clientX - t.lx) * 0.006, (e.clientY - t.ly) * 0.006);
  Object.assign(t, { lx: e.clientX, ly: e.clientY });
});
for (const k of ['pointerup', 'pointercancel']) addEventListener(k, (e) => {
  if (thumbs.get(e.pointerId)?.left && game) game.keys = { x: 0, y: 0, up: false };
  thumbs.delete(e.pointerId);
});
['left', 'right'].forEach((id, k) => {
  $(id).addEventListener('pointerdown', (e) => (e.preventDefault(), $(id).setPointerCapture(e.pointerId), game?.press(k)));
  for (const up of ['pointerup', 'pointercancel']) $(id).addEventListener(up, () => game?.let(k));
});

const Lines = { above: [[1.5, 'One pull is stop, two is down. Three is up, four is air.'], [8, 'Something shines on the first ledge, down on the wall. I stop when you say.']], below: [[1.5, 'One pull is stop, two is down. Three is up, four is air.'], [8, 'The brake lets her down. Walk a bar and she comes up, and I walk with you.']] };

function begins(mode) {
  sound ??= new Sound();
  sound.a.resume();
  const id = mode === 'friends' && room ? Math.floor(Math.random() * 40) + 1 : 1;
  game = new Game({ id, mode });
  friends = mode === 'friends' && room ? new Together(room, game) : null;
  said = mode === 'below' ? Lines.above : mode === 'above' ? Lines.below : [];
  over = 0;
  scene.bubbles = [];
  $('begin').classList.add('off');
  $('end').classList.add('off');
  document.body.classList.toggle('touch', touch);
  if (!touch) canvas.requestPointerLock?.()?.catch?.(() => {});
  window.bell = { game, scene, drawn, frame, friends };
}
for (const b of document.querySelectorAll('[data-mode]')) b.addEventListener('click', () => begins(b.dataset.mode));
$('again').addEventListener('click', () => ($('end').classList.add('off'), $('begin').classList.remove('off'), (game = null)));

function warned() {
  const worn = game.r.rope.Worn, hand = scene.at92h ?? scene.at90h;
  if (worn > 0.45 && !game.warned) game.warned = game.r.now;
  if (!game.warned || game.r.now > game.warned + 9 || !hand || game.r.rope.parted || game.place !== Place.Deck) return null;
  return [hand, 'The rope is wearing through, up at the yard. Heave her a yard, so it lies on a sound place.'];
}

const Finds = ['A copper kettle, and not a dent in it.', 'A chest, and still locked. Somebody meant to come back for that.', 'That bird sat on a ship\'s bow. So where is the ship?'];
function praised() {
  const k = game.r.things.findIndex((t, i) => t.state === Is.OnDeck && !(game.praised ??= new Map()).has(i)), hand = scene.at92h ?? scene.at90h;
  if (k >= 0 && !(game.r.now < game.saying)) (game.praised.set(k, game.r.now), (game.saying = game.r.now + 6), (game.says = k));
  return hand && game.r.now < game.saying && game.place === Place.Deck ? [hand, Finds[game.says]] : null;
}

function seen(at) {
  if (game.place === Place.Bell) return true;
  const d = at.map((v, k) => v - game.eye[k]), w = game.way;
  return (d[0] * w[0] + d[1] * w[1] + d[2] * w[2]) / Math.hypot(...d) > 0.7;
}

const Again = 18;
function waits() {
  if (game.mode !== 'below' || game.place !== Place.Bell || game.r.rope.paid > 0.3) return (game.waited = game.r.now, false);
  return game.r.now > Lines.above[1][0] + 7.5 && (game.r.now - Math.max(game.waited ?? 0, 1.5)) % Again < 7.5;
}

function words() {
  const warns = warned() ?? praised() ?? (waits() && scene.at90h ? [scene.at90h, Lines.above[0][1]] : null), at = warns ? warns[0] : game.mode === 'above' && game.r.now > 7.9 ? scene.at92h : game.mode === 'above' ? [...game.bellAt.map((v, k) => v + [0, 1.6, 0][k])] : scene.at90h, line = warns ? [0, warns[1]] : said.find(([t], k) => game.r.now > t && game.r.now < (Math.min(said[k + 1]?.[0] ?? 99, t + 7.5))), el = $('says');
  const show = line && at && game.place !== Place.Water && (warns || game.r.now < 22 && seen(at));
  el.classList.toggle('off', !show);
  if (!show) return;
  const m = drawn.seen, w = m[3] * at[0] + m[7] * at[1] + m[11] * at[2] + m[15], x = (m[0] * at[0] + m[4] * at[1] + m[8] * at[2] + m[12]) / w, y = (m[1] * at[0] + m[5] * at[1] + m[9] * at[2] + m[13]) / w, on = w > 0;
  el.textContent = line[1];
  el.style.left = `${on ? Math.max(16, Math.min(84, 50 + x * 50)) : 50}%`;
  el.style.top = `${on ? Math.max(15, Math.min(80, 50 - y * 50 - 4)) : 12}%`;
}

function ends(dt) {
  const r = game.r, up = r.things.filter((t) => t.state === Is.OnDeck).length;
  if (!r.ended) return;
  over += dt;
  if (over < 6 || !$('end').classList.contains('off')) return;
  $('told').textContent = r.rope.parted ? 'The rope has parted. She lies on the sand now, lamp and all.' : up === 3 ? 'Everything is up. Somebody down there is still walking about with a lamp.' : 'She is up.';
  $('end').classList.remove('off');
  document.exitPointerLock?.();
}

function frame(dt, draw = true) {
  const g = game, r = g.r;
  g.step(dt);
  friends?.step(dt);
  if (!draw) return;
  const eye = g.eye, at = scene.lay(g, dt), body = g.man.body, inside = g.place === Place.Bell, wide = 0.8 - 0.158 * r.air.WaterUp(r.rim) - 0.055, shake = Math.max(body.Hurts, 0) * 0.012 + (Math.abs(r.sinking) > 0.9 && inside ? 0.006 : 0), n = r.now;
  roll = g.place === Place.Deck ? 0 : 0.02 * Math.sin(n * 0.7) + (inside ? r.tip * 0.5 : 0);
  const way = g.way.map((v, k) => v + Math.sin(n * 31 + k * 9) * shake);
  if (g.wakes > 0) roll += g.wakes * 0.5;
  drawn.frame({
    eye, way, fov: innerWidth < innerHeight ? 84 : inside ? 80 : 68, roll,
    light: { now: n, swell: BellSea$.Swell(n), told: BellSea$.Told(n), lift: BellSea$.Lift(n), lampA: at.lamp.at, colA: at.lamp.col, lampB: at.far, colB: [0.4, 1, 0.8], bellIn: 0 },
    pool: r.rim > 0.1 ? { mid: [g.bellAt[0], -r.Inside, g.bellAt[2]], wide, sealed: inside && r.rim > 5 } : null,
    bubbles: scene.dots(eye, n),
    hole: [g.bellAt[0], g.bellAt[2], r.rim > -0.5 && r.rim < 2.4 ? 0.74 : 0],
  });
  words();
  document.body.classList.toggle('glass', g.has(Hold.Glass));
  const out = g.place === Place.Water ? Math.max(0, 1 - body.breath / 0.45) : 0, faint = Math.max(out, 1 - body.waking, g.wakes, inside ? Math.max(0, r.air.Foul - 0.35) * 0.9 : 0);
  $('dark').style.opacity = Math.min(1, faint).toFixed(3);
  $('dark').style.setProperty('--in', `${Math.round(70 - 66 * Math.min(1, faint))}%`);
  const t = g.target(), can = t && t.hold;
  $('aim').className = can ? 'can' : '';
  ends(dt);
}

function loop(now) {
  requestAnimationFrame(loop);
  const dt = Math.min(0.05, (now - last) / 1000);
  last = now;
  if (!game) return;
  if (!window.held) {
    frame(dt);
    sound?.step(game, dt);
  }
}

try {
  drawn = new Drawn(canvas);
  scene = new Scene(drawn);
  window.claude?.use?.('room').then(async (rooms) => {
    if (!rooms) return;
    room = await rooms.join('the-diving-bell');
    $('friends').classList.remove('off');
  }).catch(() => {});
  requestAnimationFrame(loop);
} catch (e) {
  $('trouble').textContent = 'This page needs WebGL 2, and this browser has none to give.';
  console.error(e);
}
void Hold;
