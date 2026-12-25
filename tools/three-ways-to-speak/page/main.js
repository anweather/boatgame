// The page: a piece of the home village at evening (the walk page's own town, ground, people and drawing), one's own body in it, the same talk going on whatever way it is shown, and the switch between the four ways.
import { fetched } from './walk/town.js';
import { Drawn } from './walk/draw.js';
import { Body, Run, Solid, Walk } from './walk/body.js';
import { Folk } from './walk/people.js';
import { Firm, Slides } from './walk/manners.js';
import { Lettering } from './walk/letters.js';
import { beatsOf } from './walk/talk.js';
import { lastsFor } from './walk/words.js';
import { Cast, Own } from './cast.js';
import { Answers, Circles, Fire, People } from './lines.js';
import { Round, aimOf, luck, turnTo } from './round.js';
import { Listens, heardWord, shown } from './ways.js';
import { Sheet } from './drawn.js';
import { Voices } from './voices.js';

const $ = (id) => document.getElementById(id), Fov = 62, Eye = 1.6, Begins = { at: [1290.6, 871.6], look: [1287.4, 865.6] }, Steady = 1 / 20, NeverLevel = 0.002;
const state = { way: 0, yaw: 0, pitch: -0.08, keys: new Set(), held: null, hand: false, night: 0, wantNight: 0, share: 1, high: 0, t: 1, words: { size: 0, glow: 0, under: 0 }, frames: [] };
const made = { walk: null };

const turn = () => new Promise((r) => setTimeout(r, 0)), told = (share) => ($('share').style.width = `${Math.round(share * 100)}%`);

function toWay(way) {
  state.way = way;
  document.querySelectorAll('#ways [data-way]').forEach((b) => {
    b.setAttribute('aria-checked', String(Number(b.dataset.way) === way));
    b.tabIndex = Number(b.dataset.way) === way ? 0 : -1;
  });
}

function toNight(on) {
  state.wantNight = on ? 1 : 0;
  $('night').setAttribute('aria-pressed', String(!!on));
}

const nightOf = (dusk) => ({ ...dusk, at: 2, sunLight: [0, 0, 0], mean: [0.021, 0.027, 0.052], rise: [0.012, 0.018, 0.04], bend: [0, 0.001, 0.006], high: [0.002, 0.005, 0.02], low: [0.014, 0.022, 0.052], glow: [0.002, 0.003, 0.008], lit: 1.9, indoors: [2.4, 3.6, 0, 0.3], stars: [1, 1] });

async function begins() {
  toWay(0);
  const drawn = new Drawn($('picture'), false), town = await fetched('home-village', 2, (s) => told(s * 0.5), 0, 1), facts = await fetch('talk.json').then((r) => r.json()), letters = await fetch('letters-home.json').then((r) => r.json());
  document.fonts.add(await new FontFace(letters.name, Uint8Array.from(atob(letters.font), (c) => c.charCodeAt(0)).buffer).load());
  town.facts.birds = [];
  town.facts.hours.after = [nightOf(town.facts.hours.dusk)];
  drawn.take(town, 'home-village');
  drawn.paintedFrom('home-village').catch((e) => console.error(e));
  const solid = new Solid(town), body = new Body(solid, town.facts.water), [x, z] = Begins.at;
  for (const c of solid.near(x, z, 14)) drawn.near(c, solid);
  told(0.6);
  await turn();
  for (let left = 1; left; ) {
    left = drawn.fill([x, 5.2, z], 60, solid);
    told(0.9 - Math.min(0.25, left / 900));
    await turn();
  }
  const plain = await Folk.fetched(2), folk = await plain.joined('home', 1);
  drawn.peopled(folk);
  body.set(x, null, z);
  const floorAt = (px, pz) => body.floor(px, pz, town.heightAt(px, pz) + 0.6), cast = new Cast(folk, People.map((p) => ({ ...p })), town.facts.who, floorAt), voice = facts.murmur;
  const lasts = (text, who) => beatsOf(text, voice, luck(who.n, 9) * 3 - 1.5 + (who.old ? -2 : 0), who.n);
  Object.assign(made, { drawn, town, solid, body, folk, cast, own: new Own(folk, town.facts.who[2]), voices: new Voices(Fire), sheet: new Sheet($('sheet'), letters.high), slides: new Slides(), firm: new Firm() });
  window.walk = { life: { all: cast.people }, together: { friends: new Map() }, solid, state, drawn };
  const today = (made.today = new Lettering(drawn, 'home')), writing = [];
  made.anew = () => {
    today.clear();
    writing.length = 0;
    made.listens = new Listens();
    made.round = new Round({ people: cast.people, circles: Circles, answers: Answers, lasts });
    made.round.hears = (line) => {
      made.voices.says(line, made.round.now);
      writing.push({ line, pen: today.written(line.words) });
    };
  };
  await today.face.comes;
  made.anew();
  made.writes = () => {
    const w = writing[0], out = w?.pen.next();
    if (!out?.done) return;
    writing.shift();
    today.says(w.line.who, out.value, lastsFor(w.line.text, w.line.seconds));
    Object.assign(today.all.at(-1), { line_: w.line, t: made.round.now - w.line.from, lastSaid: w.line.beats.at(-1)?.at });
  };
  state.high = body.at[1];
  state.yaw = Math.atan2(Begins.look[0] - x, Begins.look[1] - z);
  $('wait').hidden = true;
  state.ready = true;
  requestAnimationFrame(frame);
  town.follows?.().then((bytes) => {
    drawn.comes(bytes);
    solid.gathers();
  }).catch((e) => console.error(e));
}

function sized() {
  const k = Math.min(devicePixelRatio || 1, 2), w = Math.round(innerWidth * k), h = Math.round(innerHeight * k), p = $('picture'), W = Math.round(w * state.share), H = Math.round(h * state.share);
  if (p.width !== W || p.height !== H) Object.assign(p, { width: W, height: H });
  made.sheet.sized(w, h);
}

function wish() {
  const on = (...codes) => codes.some((c) => state.keys.has(c)), z = (on('KeyW', 'ArrowUp') ? 1 : 0) - (on('KeyS', 'ArrowDown') ? 1 : 0), x = (on('KeyD') ? 1 : 0) - (on('KeyA') ? 1 : 0), runs = on('ShiftLeft', 'ShiftRight'), l = Math.hypot(x, z) || 1, pace = (runs ? Run : Walk) / l, s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  return [(x * c + z * s) * pace, (z * c - x * s) * pace, runs];
}

function walks(dt) {
  const { body, slides, firm, cast } = made, turns = (state.keys.has('ArrowRight') ? 1 : 0) - (state.keys.has('ArrowLeft') ? 1 : 0), was = [...body.at];
  state.yaw += turns * dt * 1.7;
  const [vx, vz, runs] = wish(), [gx, gz] = body.stands ? slides.bent(body, Eye, [vx, vz], dt, cast.people.map((p) => Object.assign(p, { kind: p.kindNow }))) : [vx, vz];
  body.step(dt, gx * dt, gz * dt, false);
  if (body.stands) firm.holds(body, was, cast.people, [vx, vz], dt);
  state.high += (body.at[1] - state.high) * (Math.abs(body.at[1] - state.high) > 3 ? 1 : 1 - Math.exp(-dt * 13));
  return { moved: Math.hypot(body.at[0] - was[0], body.at[2] - was[2]), runs };
}

const mouthOf = (p) => {
  const f = p.figure, a = f.yaw + f.headYaw;
  return f.head ? [f.head[0] + Math.sin(a) * 0.1, f.head[1] - 0.1, f.head[2] + Math.cos(a) * 0.1] : p.head;
};

function walled(p, now) {
  if (!(now - p.askedAt < 200)) Object.assign(p, { askedAt: now, walled: !!made.solid.between(state.me.eye, [p.hang[0], p.hang[1] + 0.05, p.hang[2]]) });
  return p.walled;
}

let last = 0;
function frame(now) {
  requestAnimationFrame(frame);
  if (state.stops) return;
  const dt = Math.min(Steady, Math.max(0, (now - last) / 1000));
  last = now;
  ticks(dt, now);
}

function ticks(dt, now) {
  const { drawn, body, cast, round, own, listens, sheet, solid, voices } = made;
  sized();
  for (const c of solid.near(body.at[0], body.at[2], 2.5)) if (!c.solid) drawn.near(c, solid);
  const went = state.held ? { moved: 0, runs: false } : walks(dt), stood = [body.at[0], state.high, body.at[2]], eye = state.held?.eye ?? [stood[0], stood[1] + Eye, stood[2]], [yaw, looks] = state.held ? [state.held.yaw, state.held.pitch] : [state.yaw, state.pitch], pitch = Math.abs(looks) < NeverLevel ? NeverLevel : looks, hand = state.hand || state.keys.has('KeyF');
  const me = (state.me = { eye, yaw, pitch, hand });
  round.step(dt, me);
  listens.step(dt, round, me);
  const speaks = state.way === 2 ? round.lines.find((l) => !round.over(l) && shown(2, l, { round, me, listens }).words) : null, figures = cast.step(dt, round, me, speaks?.who ?? null), feet = state.held ? [eye[0], eye[1] - Eye, eye[2]] : stood;
  own.step(dt, { at: feet, eye, yaw, pitch, moved: went.moved, runs: went.runs, hand });
  state.night += Math.max(-dt * 1.2, Math.min(dt * 1.2, state.wantNight - state.night));
  state.left = drawn.fill(eye, state.held ? 40 : 4, solid);
  const way = [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)], clock = now / 1000;
  drawn.frame({ eye, way, fov: Fov, t: 1 + state.night, clock, shared: (Date.now() / 1000) % 86400, still: true, figures: state.held?.bare ? figures : [...figures, own.figure] });
  made.writes();
  const view = { basis: drawn.basis, tall: Math.tan((Fov * Math.PI) / 360), dt, round, me, listens, mouth: mouthOf, walled: (p) => walled(p, now), hears: heardWord, sideOf: (p) => {
    const aside = turnTo(yaw, Math.atan2(p.head[0] - eye[0], p.head[2] - eye[2]));
    return { aside, out: Math.abs(aside) > 0.86 };
  } };
  asToday(dt, view);
  sheet.draw(state.way, view);
  voices.step(round, me, (l) => l.to !== 'me' && state.way > 0 && ((round.mine !== null) || (state.way !== 1 && (listens.follows ?? listens.circle) !== l.circle) || aimOf(l.who, me).aside > 1.9));
  paced(now);
}

function asToday(dt, view) {
  const { today, round } = made, all = today.all;
  for (const l of all) {
    l.t = Math.max(l.t, round.now - l.line_.from - dt);
    if (l.line_.cut !== null && l.over === null) l.over = l.t;
  }
  today.all = all.filter((l) => state.way === 0 && shown(0, l.line_, view).words > 0);
  const kept = new Set(today.all);
  today.draw({ shared: (Date.now() / 1000) % 86400, fov: Fov }, dt);
  const left = new Set(today.all);
  today.all = all.filter((l) => (kept.has(l) ? left.has(l) : round.now < l.line_.from + l.lasts + 0.5 || (today.sheets.push(l.sheet), false)));
}

function paced(now) {
  const f = state.frames;
  f.push(now);
  if (f.length > 60) f.shift();
  if (f.length < 60 || state.held) return;
  const rate = (59 * 1000) / (now - f[0]);
  if (rate < 50 && state.share > 0.5) [state.share, state.frames] = [state.share * 0.88, []];
  else if (rate > 59 && state.share < 1 && now - (state.sharpened ?? 0) > 8000) [state.share, state.frames, state.sharpened] = [Math.min(1, state.share * 1.06), [], now];
}

function turnBy(dx, dy, k) {
  state.yaw += dx * k;
  state.pitch = Math.max(-1.4, Math.min(1.4, state.pitch - dy * k));
}

addEventListener('keydown', (e) => {
  if (!state.ready || e.ctrlKey || e.metaKey || e.altKey) return;
  const digit = /^(?:Digit|Numpad)([1-4])$/.exec(e.code);
  if (digit) toWay(Number(digit[1]) - 1);
  if (e.code === 'KeyN' && !e.repeat) toNight(!state.wantNight);
  if (e.code.startsWith('Arrow') && !e.target.closest?.('[role=radiogroup]')) e.preventDefault();
  state.keys.add(e.code);
  made.voices.begins().catch((x) => console.error(x));
});
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => {
  state.keys.clear();
  state.hand = false;
});
document.addEventListener('visibilitychange', () => made.voices?.quiet(document.hidden));

const picture = $('picture');
picture.addEventListener('pointerdown', (e) => {
  if (!state.ready) return;
  document.activeElement?.blur?.();
  made.voices.begins().catch((x) => console.error(x));
  if (document.pointerLockElement) return void (state.hand = true);
  state.drag = [e.clientX, e.clientY];
  try {
    picture.requestPointerLock?.()?.catch?.(() => {});
  } catch {}
  picture.setPointerCapture?.(e.pointerId);
});
addEventListener('pointermove', (e) => {
  if (document.pointerLockElement) return turnBy(e.movementX, e.movementY, 0.0022);
  if (!state.drag) return;
  turnBy(e.clientX - state.drag[0], e.clientY - state.drag[1], 0.004);
  state.drag = [e.clientX, e.clientY];
});
addEventListener('pointerup', () => Object.assign(state, { hand: false, drag: null }));
picture.addEventListener('contextmenu', (e) => e.preventDefault());
picture.addEventListener('webglcontextlost', () => location.reload());
document.querySelectorAll('#ways [data-way]').forEach((b) => b.addEventListener('click', () => {
  toWay(Number(b.dataset.way));
  b.blur();
}));
document.querySelector('#ways div').addEventListener('keydown', (e) => {
  const by = { ArrowRight: 1, ArrowLeft: -1 }[e.code];
  if (!by) return;
  e.stopPropagation();
  toWay((state.way + by + 4) % 4);
  document.querySelector(`#ways [data-way="${state.way}"]`).focus();
});
$('night').addEventListener('click', () => {
  toNight(!state.wantNight);
  $('night').blur();
});

window.ways = { state, made, toWay, toNight, ticks };
begins().catch((e) => {
  $('wait-said').textContent = `The village did not come: ${e.message}`;
  console.error(e);
});
