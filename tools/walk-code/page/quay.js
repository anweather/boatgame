// The quay of the town in the caps, its people and one walker, moved by the game's own C#: every step is bent round the people by SolidFolk, taken over the ground by TownStride, and what is said is laid out in the air by WordsLaid, all three turned from the very files Unity compiles (game.js, made by Turner). The page only draws, asks the drawn shapes what a body meets, and hands the numbers over. ?by=net runs SolidFolk by .NET's own runtime instead, ?by=hand the walking page's own JavaScript.
import { fetched } from './town.js';
import { Drawn } from './draw.js';
import { Body, Eye, Solid, Tall, Walk, Run } from './body.js';
import { Folk } from './people.js';
import { Life } from './life.js';

const $ = (id) => document.getElementById(id), asks = new URLSearchParams(location.search), by = asks.get('by') ?? 'turned', small = matchMedia('(pointer: coarse)').matches || Math.min(screen.width, screen.height) < 600;
const state = { yaw: 0, pitch: 0.03, keys: new Set(), look: null, stick: null, itself: asks.has('walks'), rise: 0, air: false, way: [], leg: 0, turned: 0, first: 0 };
const Lines = ['Take two. One is an insult.', 'Mind the third step! It is older than the boat.', 'Have you eaten? You look like somebody who has not eaten.', 'Up the stair, over the two bridges, and then ask again.'];
const quay_ = {};
let game = null, net = null, stride = null, town, drawn, solid, body, folk, life, said = null, at = [0, 0, 0], last = 0;

const vec = (x, y, z) => game.Vector3$.make_Single_Single_Single(Math.fround(x), Math.fround(y), Math.fround(z));

function met(from, by_, stepUp, below, above) {
  const { x, y, z } = from, roof = solid.under(x, z, y + 1, y + Tall + stepUp + Math.max(0, by_.y)), up = Math.max(0, Math.min(stepUp, roof - y - Tall)), far = Math.hypot(by_.x, by_.z), parts = Math.ceil(far / 0.05);
  let px = x, pz = z;
  for (let i = 0; i < parts; i++) {
    const to = body.held(px + by_.x / parts, y + up, pz + by_.z / parts);
    if (to.deep > 0.02 || Math.hypot(to.x - px, to.z - pz) > 0.12 || body.floor(to.x, to.z, y + up + 0.46) > y + up + 0.02) break;
    px = to.x;
    pz = to.z;
  }
  const floor = body.floor(px, pz, y + up + 0.02), wants = y + Math.min(0, by_.y);
  below.v = by_.y < 0 && floor >= wants;
  above.v = by_.y > 0 && roof < y + Tall + by_.y;
  return vec(px, Math.max(floor, by_.y > 0 && !above.v ? y + by_.y : wants), pz);
}

function near() {
  const out = [];
  for (const v of life?.all ?? []) if (v.last && v.kind !== 'swim' && Math.hypot(v.last[0] - at[0], v.last[2] - at[2]) < 5) out.push(v);
  return out;
}

function goes(dx, dz, dt, leaps) {
  const people = near();
  if (by === 'hand') {
    body.step(dt, dx, dz, leaps);
    const apart = life?.keepsOff(body.at);
    if (apart) body.move(apart[0] * Math.min(1, dt * 22), apart[1] * Math.min(1, dt * 22));
    at = [...body.at];
    return 0;
  }
  let step = null;
  if (by === 'net') {
    net.door.Stand(people.flatMap((v) => v.last));
    const [x, y, z] = net.door.Step(...at, dx, 0, dz);
    step = [x, y, z];
  }
  game.SolidFolk$.Stand(quay_, people.map((v) => vec(...v.last)));
  const from = vec(...at), bent = step ? vec(...step) : game.SolidFolk$.Step(from, vec(dx, 0, dz));
  stride.Steps(from, bent, state.rise, state.air, leaps, Math.fround(4.4), Math.fround(dt));
  at = [stride.At.x, stride.At.y, stride.At.z];
  state.rise = stride.Rise;
  state.air = stride.InAir;
  if (at[1] < town.facts.water - 1) back();
  return stride.Lift;
}

function back() {
  body.set(...body.home);
  at = [...body.home];
  state.rise = 0;
  state.air = false;
}

function amid() {
  state.among = true;
  const all = life.all.filter((v) => !v.way && v.kind === 'stand').sort((a, b) => Math.hypot(a.at(1)[0] - at[0], a.at(1)[2] - at[2]) - Math.hypot(b.at(1)[0] - at[0], b.at(1)[2] - at[2]));
  for (const v of all)
    for (let turn = 0; turn < 8; turn++) {
      const [x, y, z] = v.at(1), px = x + Math.sin(turn * 0.785) * 2.2, pz = z + Math.cos(turn * 0.785) * 2.2, floor = body.floor(px, pz, y + 0.4), h = body.held(px, floor, pz);
      if (Math.abs(floor - y) > 0.3 || h.deep > 0.001 || Math.hypot(h.x - px, h.z - pz) > 0.001 || solid.between([px, floor + 1, pz], [x, y + 1, z])) continue;
      at = [px, floor, pz];
      state.yaw = Math.atan2(x - px, z - pz);
      return;
    }
}

function through() {
  if (state.to) return state.to;
  const all = life.all.filter((v) => v.last && !v.way && Math.abs(v.last[1] - at[1]) < 0.5).sort((a, b) => Math.hypot(a.last[0] - at[0], a.last[2] - at[2]) - Math.hypot(b.last[0] - at[0], b.last[2] - at[2])).slice(0, 5), v = all[state.leg++ % Math.max(1, all.length)]?.last ?? at, x = v[0] - at[0], z = v[2] - at[2], far = Math.hypot(x, z) || 1;
  return (state.to = [v[0] + (x / far) * 1.4, v[2] + (z / far) * 1.4, performance.now() + 9000]);
}

function wish() {
  if (state.itself && life?.all.some((v) => v.last)) {
    const to = through(), x = to[0] - at[0], z = to[1] - at[2], far = Math.hypot(x, z);
    if (far < 0.3 || performance.now() > to[2]) state.to = null;
    state.yaw = Math.atan2(x, z);
    return [(x / (far || 1)) * Walk, (z / (far || 1)) * Walk];
  }
  let x = 0, z = 0;
  const has = (...all) => all.some((k) => state.keys.has(k));
  if (has('KeyW', 'ArrowUp')) z++;
  if (has('KeyS', 'ArrowDown')) z--;
  if (has('KeyD')) x++;
  if (has('KeyA')) x--;
  if (has('ArrowLeft')) state.yaw -= 0.03;
  if (has('ArrowRight')) state.yaw += 0.03;
  if (state.stick) [x, z] = [(state.stick.x - state.stick.x0) / 45, (state.stick.y0 - state.stick.y) / 45];
  const m = Math.max(1, Math.hypot(x, z)), pace = has('ShiftLeft') ? Run : Walk, s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  return [((x * c + z * s) / m) * pace, ((z * c - x * s) / m) * pace];
}

const pen = $('over').getContext('2d'), wide = new Map();
function advance(c) {
  if (!wide.has(c)) {
    pen.font = '100px Georgia, serif';
    wide.set(c, Math.fround(pen.measureText(String.fromCharCode(c)).width / 100));
  }
  return wide.get(c);
}

function lettered(eye, now) {
  const w = innerWidth, h = innerHeight;
  if (pen.canvas.width !== w || pen.canvas.height !== h) Object.assign(pen.canvas, { width: w, height: h });
  pen.clearRect(0, 0, w, h);
  if (by === 'hand' || !life) return;
  const who = near().filter((v) => v.figure.head).sort((a, b) => Math.hypot(a.last[0] - at[0], a.last[2] - at[2]) - Math.hypot(b.last[0] - at[0], b.last[2] - at[2]))[0];
  if (!said || now - said.from > 6 || !said.who.figure.head) said = who ? { who, from: now, words: Lines[who.n % Lines.length] } : null;
  if (!said) return;
  const { WordsLaid$: W } = game, head = vec(...said.who.figure.head), own = vec(...eye), way = [Math.sin(state.yaw), 0, Math.cos(state.yaw)], metres = Math.hypot(head.x - own.x, head.z - own.z), left = (said.left ??= W.LeftOf(head, own, vec(...way)));
  said.block ??= W.Of(said.words, W.WideAt(Math.fround(metres)), advance, left);
  const since = Math.fround(now - said.from), [spot] = W.Stand(head, own, left, since), m = drawn.seen, flat = [own.x - head.x, own.z - head.z].map((v) => v / (metres || 1)), right = [-flat[1], flat[0]];
  said.beats ??= said.words.split(' ').map((_, k) => ({ at: Math.fround(0.1 + k * 0.28), word: k }));
  pen.lineJoin = 'round';
  for (const l of said.block.letters) {
    const seen = W.Come(said.beats, l.word, since), x = spot.x + right[0] * l.x, y = spot.y + l.y - (1 - seen) * W.ComesFrom, z = spot.z + right[1] * l.x;
    const cx = m[0] * x + m[4] * y + m[8] * z + m[12], cy = m[1] * x + m[5] * y + m[9] * z + m[13], cw = m[3] * x + m[7] * y + m[11] * z + m[15];
    if (cw < 0.2 || seen <= 0) continue;
    const size = (W.Em * h) / (2 * Math.tan((state.fov * Math.PI) / 360) * cw), c = String.fromCharCode(l.c);
    pen.font = `${size}px Georgia, serif`;
    pen.globalAlpha = seen;
    pen.lineWidth = size * W.Rim * 2.6;
    pen.strokeStyle = colour(W.Dark);
    pen.fillStyle = colour(W.Pale);
    pen.strokeText(c, (cx / cw + 1) * w * 0.5, (1 - cy / cw) * h * 0.5);
    pen.fillText(c, (cx / cw + 1) * w * 0.5, (1 - cy / cw) * h * 0.5);
  }
  pen.globalAlpha = 1;
}

const colour = (c) => `rgb(${[c.r, c.g, c.b].map((v) => Math.round(v * 255)).join(' ')})`;

const plan = $('above').getContext('2d');
function fromAbove() {
  const k = 40, x = (v) => 200 - (v - at[0]) * k, y = (v) => 200 - (v - at[2]) * k, round = by === 'net' ? net.door.Round() : by === 'hand' ? 0.42 : game.SolidFolk$.Round;
  plan.clearRect(0, 0, 400, 400);
  for (const v of near()) {
    plan.beginPath();
    plan.arc(x(v.last[0]), y(v.last[2]), round * k, 0, 7);
    plan.fillStyle = 'rgba(240, 180, 90, 0.35)';
    plan.fill();
    plan.beginPath();
    plan.arc(x(v.last[0]), y(v.last[2]), 5, 0, 7);
    plan.fillStyle = '#f0b45a';
    plan.fill();
  }
  plan.beginPath();
  for (const p of state.way) plan.lineTo(x(p[0]), y(p[1]));
  plan.strokeStyle = '#f4ecd8';
  plan.lineWidth = 3;
  plan.stroke();
  plan.beginPath();
  plan.arc(200, 200, 6, 0, 7);
  plan.fillStyle = '#ffffff';
  plan.fill();
}

function told() {
  const round = by === 'net' ? net.door.Round() : by === 'hand' ? 0.42 : game.SolidFolk$.Round;
  $('said').textContent = `Nobody is walked through: ${round.toFixed(2)} m is kept, ${{ turned: 'by the game’s own C# as JavaScript', net: 'by the game’s own C# in .NET', hand: 'by this page’s own JavaScript' }[by]}. W A S D walks, a drag looks.`;
}

function frame(now) {
  requestAnimationFrame(frame);
  const dt = Math.min(0.05, (now - last) / 1000 || 0.016), [vx, vz] = wish();
  last = now;
  const w = Math.round(innerWidth * (state.share ?? 1)), h = Math.round(innerHeight * (state.share ?? 1));
  if ($('view').width !== w || $('view').height !== h) Object.assign($('view'), { width: w, height: h });
  for (const c of solid.near(at[0], at[2], 2.5)) if (!c.solid) drawn.near(c, solid);
  const t0 = performance.now(), lift = goes(vx * dt, vz * dt, dt, state.jumps && !state.air);
  state.cost = performance.now() - t0;
  state.jumps = false;
  if (vx || vz) {
    state.first ||= performance.now();
    state.way.push([at[0], at[2]]);
    if (state.way.length > 500) state.way.shift();
  }
  const eye = [at[0], at[1] + lift + Eye, at[2]], way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)], clock = (Date.now() / 1000) % 86400;
  state.fov = innerHeight > innerWidth ? 76 : 64;
  drawn.fill(eye, 5, solid);
  let figures = [];
  if (life) {
    life.sees = () => true;
    life.hour('noon', eye, clock, 0.5);
    if (asks.has('among') && !state.among) amid();
    figures = life.step(dt, clock, eye, [], drawn.can.folkTo);
  }
  drawn.frame({ eye, way, fov: state.fov, t: 0.5, clock: now / 1000, shared: clock, still: true, figures });
  lettered(eye, now / 1000);
  fromAbove();
  if (state.turned) {
    fetch(`seen?${state.turned}`, { method: 'POST' });
    state.turned = 0;
  }
}

function takes(module) {
  game = module;
  const was = stride;
  stride = game.TownStride$.make(met);
  if (was) stride.Lift = was.Lift;
  if (said) said.block = null;
  told();
}

async function start() {
  const coming = by === 'hand' ? import('./game.js') : by === 'net' ? Promise.all([import('./net.js').then((m) => m.begun()), import('./game.js')]).then(([n, g]) => ((net = n), g)) : import('./game.js');
  const place = (await (await fetch('places.json')).json()).places.find((p) => p.key === 'cap-landing');
  drawn = new Drawn($('view'), small);
  town = await fetched(place.key, place.parts, () => {}, small ? 36 : 0, place.later);
  drawn.take(town, place.key);
  solid = new Solid(town);
  body = new Body(solid, town.facts.water);
  const [x, , z] = town.facts.eye, [lx, , lz] = town.facts.look;
  for (const c of solid.near(x, z, 3)) drawn.near(c, solid);
  for (let left = 1, from = performance.now(); left && performance.now() - from < 20000; await new Promise((r) => setTimeout(r, 0))) left = drawn.fill([x, town.heightAt(x, z) + 1.6, z], 60, solid);
  state.ready = performance.now();
  takes(await coming);
  state.waited = performance.now() - state.ready;
  body.set(x, undefined, z);
  at = [...body.at];
  state.yaw = Math.atan2(lx - x, lz - z);
  requestAnimationFrame(frame);
  Folk.fetched(2).then((all) => all.joined(place.folk, place.folks).catch(() => all)).then((all) => {
    folk = all;
    drawn.peopled(folk);
    life = new Life(folk, town, new Body(solid, town.facts.water));
  });
  if (document.querySelector('meta[name=turns]')) new EventSource('turns').onmessage = async (e) => {
    takes(await import(`./game.js?${e.data}`));
    state.turned = Number(e.data);
  };
}

addEventListener('keydown', (e) => {
  state.keys.add(e.code);
  if (e.code === 'Space') state.jumps = true;
  if (e.code === 'Space' || e.code.startsWith('Arrow')) e.preventDefault();
});
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => state.keys.clear());
$('walks').addEventListener('click', () => {
  state.itself = !state.itself;
  $('walks').textContent = state.itself ? 'Walk myself' : 'Walk by itself';
  $('walks').blur();
});
$('view').addEventListener('pointerdown', (e) => {
  if (e.pointerType !== 'mouse' && e.clientX < innerWidth / 2) state.stick = { id: e.pointerId, x0: e.clientX, y0: e.clientY, x: e.clientX, y: e.clientY };
  else state.look = { id: e.pointerId, x: e.clientX, y: e.clientY };
});
addEventListener('pointermove', (e) => {
  if (state.stick?.id === e.pointerId) Object.assign(state.stick, { x: e.clientX, y: e.clientY });
  if (state.look?.id !== e.pointerId) return;
  state.yaw += (e.clientX - state.look.x) * 0.005;
  state.pitch = Math.max(-1.4, Math.min(1.4, state.pitch - (e.clientY - state.look.y) * 0.005));
  Object.assign(state.look, { x: e.clientX, y: e.clientY });
});
const lifted = (e) => {
  if (state.stick?.id === e.pointerId) state.stick = null;
  if (state.look?.id === e.pointerId) state.look = null;
};
addEventListener('pointerup', lifted);
addEventListener('pointercancel', lifted);

window.quay = { state, get at() { return at; }, set at(v) { at = v; }, get life() { return life; }, get game() { return game; }, get net() { return net; }, get drawn() { return drawn; }, get said() { return said; } };
start().catch((e) => {
  $('said').textContent = e.message;
  console.error(e);
});
