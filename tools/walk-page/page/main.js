// The page itself: who one is and the list of places to choose from, the wait while one comes, and the walk: keys and mouse, or two thumbs, moved through the body (body.js) and drawn (draw.js), with whoever else is there (friends.js); one small button for the hour, sitting down, waving, the way back to where one began, and the places. A site laid round the walk (window.walkSite, tools/web-game/site) takes the place of the list: it says where one goes in, beside whom, and when the picture may begin.
import { fetched } from './town.js';
import { Drawn } from './draw.js';
import { within } from './gl.js';
import { OwnRest$, Rest$ } from './rules.js';
import { Body, Eye, Ladder, Solid, SwimFigure } from './body.js';
import { Folk } from './people.js';
import { Together, Who } from './friends.js';
import { Life } from './life.js';
import { Firm, Slides } from './manners.js';
import { Marks } from './marks.js';
import { Finds } from './finds.js';
import { Evening, goneAt } from './evening.js';
import { Falls, Lift, Outward, turnsTo } from './peak.js';
import { startsAt } from './measure.js';
import { cardOf } from './speed.js';
import { Sits } from './sits.js';
import { follows, hand, thumbs, walkingSide } from './screen.js';
import './sound.js';

const site = window.walkSite ?? null, $ = (id) => document.getElementById(id), touch = matchMedia('(pointer: coarse)').matches;
const small = touch || Math.min(screen.width, screen.height) < 600, debug = location.hash.endsWith('debug');
const state = { t: 0.5, want: 0.5, yaw: 0, pitch: 0, keys: new Set(), stick: null, look: null, high: 0, walking: false, who: 0, waves: 0, hourTurn: 0, same: true, sat: null, climb: null, air: 0, words: { size: 0, glow: 0, under: 0 } };
const canvas = $('view');
const together = new Together({ onChange: () => company() }), marks = new Marks($('marks')), finds = new Finds($('birds'), $('house')), sits = new Sits($('sits'), touch), DayLasts = 1200;
sits.markOf = (who) => Who[who].mark;
let diver = null, slides = new Slides(), firm = new Firm(), drawn = null, body = null, solid = null, list = [], began = 0, frames = [], people = null, folk = null, life = null, key = null, first = null, voyage = null, setsOut = null, turn = 0, plain = null;
const Crossing = { 'the-cay': 'the-crossing', 'home-village': 'the-crossing', ...(site ? { 'cap-landing': 'the-crossing', 'cone-landing': 'the-crossing', 'salt-quarter': 'the-crossing' } : {}) }, DeckWalk = 1.4, DeckRun = 4, ByTheRaft = { eye: [161.2, 183.4], look: [160, 191.2] };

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

const slid = (t) => (state.nights && t > 1 ? 1 + (t - 1) / 2 : t), hourOf = (v) => (state.nights && v > 1 ? 1 + (v - 1) * 2 : v);

async function choose() {
  state.walking = false;
  unties();
  key = null;
  voyage?.drops();
  state.evening = null;
  together.leave();
  marks.clear();
  if (document.pointerLockElement) document.exitPointerLock();
  shown('bar', false);
  shown('birds', false);
  shown('panel', false);
  shown('wait', false);
  if (!site) shown('places', true);
}

function company() {
  site?.company();
  const n = [...together.friends.values()].filter((f) => !f.said?.own).length, here = together.here && together.reached;
  $('company').textContent = !together.room ? 'You walk alone.' : !here ? 'The others cannot be reached just now.' : n ? `${n + 1} of you are here.` : 'Nobody else is here yet.';
  $('same-row').style.display = together.room ? '' : 'none';
  for (const p of list) if (p.said) {
    const k = together.in(p.key);
    p.said.textContent = k ? `${k} ${k > 1 ? 'are' : 'is'} walking here now` : '';
  }
}

function chosen(who) {
  state.who = who;
  kept('who', String(who));
  document.querySelectorAll('#who button').forEach((b, i) => b.setAttribute('aria-pressed', String(i === who)));
}

function spotOf(eye, look, who) {
  const a = Math.atan2(look[0] - eye[0], look[2] - eye[2]), out = [];
  for (const [side, back] of [[0, 0], [1, 0], [-1, 0], [0, 1], [1, 1], [-1, 1], [2, 0], [-2, 0], [0, 2], [2, 1], [-2, 1], [1, 2], [-1, 2], [0, -1], [1, -1], [-1, -1]]) {
    const x = eye[0] + (side * Math.cos(a) - back * Math.sin(a)) * 0.85, z = eye[2] + (-side * Math.sin(a) - back * Math.cos(a)) * 0.85;
    body.set(x, eye[1] ?? undefined, z);
    const y = body.at[1], held = body.held(x, y, z);
    if (!out.length || (Math.abs(y - out[0][1]) < 0.35 && Math.abs(body.floor(x, z, y + 0.6) - y) < 0.05 && held.deep < 0.01)) out.push([x, y, z]);
  }
  return out[who % out.length];
}

async function enter(place, from = null, skips = false, holds = null) {
  const own = ++turn;
  unties();
  const came = from ?? (skips ? ByTheRaft : null);
  if (!from && voyage && (place.key === 'the-cay' || voyage.morning?.quiet)) {
    ends();
  }
  shown('been', false);
  shown('places', false);
  shown('trouble', false);
  shown('wait', !site);
  $('wait-name').textContent = place.name;
  $('wait-line').textContent = place.line;
  began = performance.now();
  const told = (share) => own === turn && ($('wait-share').style.width = `${Math.round(share * 100)}%`);
  told(0.02);
  try {
    await wait();
    voyage?.drops();
    drawn = first ??= new Drawn(canvas, small);
    if (place.key === 'the-cay') import('./voyage.js').catch(() => {});
    const town = await fetched(place.key, place.parts, (s) => told(s * 0.6), small ? 36 : 0, place.later);
    town.hangs = place.hangs;
    told(0.7);
    await wait();
    if (own !== turn) return false;
    sized();
    const deep = town.facts.under ? await Promise.all([import('./dived.js'), import('./diver.js')]) : null;
    drawn.dives = deep?.[0].dived;
    drawn.take(town, place.key);
    solid = new Solid(town);
    body = new Body(solid, town.facts.water);
    diver?.ends?.();
    diver = deep ? new deep[1].Diver(drawn.under, body, solid, drawn.under.reef?.tops()) : null;
    document.body.classList.toggle('dives', !!diver);
    const begins = !came && place.starts ? town.facts.peak?.rope : null, [x, up, z] = begins ? [begins.edge[0] + 0.3, begins.edge[1], begins.edge[2] + 1.9] : came ? [came.eye[0], came.up ?? null, came.eye[1]] : town.facts.eye, [lx, , lz] = begins ? [begins.edge[0] - 0.4, 0, begins.edge[2] - 4] : came ? [came.look[0], 0, came.look[1]] : town.facts.look, hourWas = state.t;
    for (const c of solid.near(x, z, 3)) drawn.near(c, solid);
    told(0.85);
    await wait();
    for (let left = 1; left && own === turn && performance.now() - began < 20000; ) {
      left = drawn.fill([x, (up ?? town.heightAt(x, z)) + 1.6, z], 60, solid);
      told(0.98 - Math.min(0.13, left / 3000));
      await wait();
    }
    if (own !== turn) return false;
    const [sx, sy, sz] = begins ? [x + 0.55 * ((state.who % 4) - 1.2), up, z + 0.5 * (state.who >> 2)] : spotOf([x, up, z], [lx, 0, lz], state.who);
    body.home = null;
    body.set(sx, sy, sz);
    for (let i = 0; i < 240 && drawn.under?.reef?.comes([sx, sy + 1.6, sz], small ? 14 : 24); i++) await new Promise((r) => setTimeout(r, 25));
    folk = life = null;
    drawn.paintedFrom(place.key).catch((e) => console.error(e));
    const here = { key: place.key, place, town, drawn, solid, body };
    if (Crossing[place.key] && (voyage || place.key === 'the-cay' || site || place.key === setsOut)) await sails(here, told, skips);
    if (own !== turn) return false;
    if (site && voyage) together.enter(place.key, town, plain, Crossing[place.key]);
    people ??= Folk.fetched(state.people).catch(() => null);
    people.then(() => town.follows?.()).then((bytes) => {
      if (!bytes || drawn.town !== town) return;
      drawn.comes(bytes);
      here.solid.gathers();
    }).catch((e) => console.error(e));
    peoples(here).then((came) => came && drawn.town === town && lived(here, came));
    await holds?.(told);
    if (own !== turn) return false;
    Object.assign(state, { sat: null, climb: null, ladder: null, hourTurn: 0, wakes: skips || from ? null : town.facts.wakes });
    key = place.key;
    finds.take(town, solid, Number(kept(`birds ${key}`) ?? 0) & 31);
    company();
    state.high = body.at[1];
    state.yaw = begins ? Math.atan2(begins.edge[0] - 0.3 - sx, begins.edge[2] - 0.6 - sz) : Math.atan2(lx - x, lz - z);
    state.pitch = state.wakes ? town.facts.wakes.pitch : begins ? -0.1 : town.facts.tilt ?? 0.05;
    if (state.wakes) Object.assign(state, { yaw: state.wakes.yaw, low: 0.34, rises: null });
    state.t = state.want = from ? Math.min(1, hourWas) : town.facts.hour ?? Number(kept('hour') ?? 0.5);
    const sets = town.facts.sets;
    state.evening = sets ? new Evening(sets, Date.now() / 1000) : null;
    state.nights = !!(sets || town.facts.nights || (town.facts.hours.after && !town.facts.hoursNamed));
    drawn.lift = town.facts.peak && !from && !begins ? new Lift(town.facts.peak) : null;
    state.rides = null;
    if (drawn.lift) {
      state.rides = { yaw: state.yaw, pitch: state.pitch };
      Object.assign(state, { yaw: Outward[0], pitch: Outward[1] });
    }
    state.falls = null;
    const dawns = !!town.facts.hours.before;
    $('hour-said').replaceChildren(...[...(dawns ? ['Dawn'] : []), 'Noon', 'Low sun', 'Dusk', ...(state.nights ? ['Night'] : [])].map((n, i) => town.facts.hoursNamed?.[i] ?? n).concat(town.facts.hoursNamed?.slice(sets ? 4 : 3) ?? []).map((n) => Object.assign(document.createElement('span'), { textContent: n })));
    $('hour').min = dawns ? -0.5 : 0;
    $('hour').max = state.nights || town.facts.hours.after ? 1.5 : 1;
    $('hour').value = slid(state.t);
    state.joins = joined(place);
    drawn.measure.starts = startsAt(cardOf(drawn.gl), Number(kept('dots')));
    drawn.measure.begins();
    state.walking = true;
    import('./talk.js').catch(() => {});
    state.ready = performance.now() - began;
    state.bytes = place.bytes;
    shown('wait', false);
    shown('bar', true);
    shown('birds', !begins);
    if (skips === true) been();
    shown('been', !site && place.key === 'the-cay' && !!voyage?.morning?.quiet && kept('been') === '1');
    if (voyage?.morning?.quiet) $('hint').textContent = '';
    else $('hint').textContent = state.wakes ? (touch ? thumbs( 'Left thumb gets you up, right thumb looks') : 'W A S D gets you up, drag or click to look') : touch ? thumbs('Left thumb walks, right thumb looks') : 'W A S D to walk, drag or click to look, Shift to run, Space to jump, F to wave, C to sit';
    shown('hint', true);
    clearTimeout(state.hinting);
    state.hinting = setTimeout(() => shown('hint', false), 6000);
    return true;
  } catch (e) {
    if (own !== turn) return false;
    shown('wait', false);
    $('trouble-said').textContent = e.message;
    shown('trouble', true);
    console.error(e);
  }
}

async function peoples({ place, town, solid }) {
  people ??= Folk.fetched(state.people).catch(() => null);
  const all = await people, came = all && place.folk ? await all.joined(place.folk, place.folks).catch(() => all) : all;
  return came && { folk: came, life: town.facts.life ? new Life(came, town, new Body(solid, town.facts.water)) : null };
}

function lived(here, came) {
  ({ folk, life } = came);
  here.drawn.peopled(folk);
  slides = new Slides();
  voyage?.lived(here.key, came);
  if (site) dressed(folk);
  together.enter(here.key, here.town, folk, Crossing[here.key]);
  if (here.town.facts.peak?.rope) ties(here);
}

function dressed(as) {
  for (const [k, f] of together.friends) {
    if (!f.figure) together.friends.delete(k);
    else if (f.figure.folk.plain && !as.plain) f.becomes(as);
  }
}

async function standsIn() {
  plain = await Folk.plainOne();
  if (folk || !together.wants) return;
  together.wants[2] = together.folk = plain;
  dressed(plain);
}

async function ties({ town, drawn: on, solid }) {
  const { Tied } = await import('./tied.js');
  if (drawn !== on || on.town !== town) return;
  unties();
  state.tied = new Tied({ drawn: on, town, solid, folk, life, state, together, touch, kept, hints });
}

function unties() {
  state.tied?.gone();
  state.tied = null;
}

async function sails(here, told = () => {}, skips = false) {
  if (voyage) return void voyage.takes(here);
  try {
    const { Voyage, Mate } = await import('./voyage.js');
    voyage = await Voyage.begun({ state, together, canvas, small, touch, list: () => list, body: () => body, tall: () => innerHeight > innerWidth, folks: () => people, peoples, settles, lands, hint: hints, been }, here, (s) => told(0.85 + s * 0.02), skips);
    together.makes = (folk, who) => {
      if (folk?.plain && !drawn.crowd) drawn.peopled(folk);
      return folk ? Object.assign(new Mate(folk, who), { voyage }) : { who, heard() {}, step: () => false };
    };
    together.reads = (p) => voyage.reads(p);
    together.stay = (peers) => voyage.stay(peers);
    together.told = (peer, said, now, fresh) => fresh && voyage.heardOf(peer, said, now);
  } catch (e) {
    console.error(e);
    voyage = null;
  }
}

together.sees = () => {
  if (voyage || setsOut || !key || !state.walking) return;
  setsOut = key;
  sails({ key, place: list.find((p) => p.key === key), town: drawn.town, drawn, solid, body });
};

function settles(p) {
  ({ key, drawn, solid, body } = p);
  if (site && !drawn.crowd && (folk ?? plain)) drawn.peopled(folk ?? plain);
  finds.take(p.town, solid, Number(kept(`birds ${key}`) ?? 0) & 31);
  state.joins = joined(p.place);
  if (p.folk) lived(p, p);
  else peoples(p).then((came) => came && drawn === p.drawn && lived(p, came));
  company();
}

function ends() {
  voyage.ends();
  voyage = null;
  for (const k of ['makes', 'reads', 'stay', 'told']) delete together[k];
}

function been() {
  kept('been', '1');
}

function skipsTheMorning() {
  state.walking = false;
  together.leave();
  marks.clear();
  shown('bar', false);
  enter(list.find((p) => p.key === 'the-cay'), null, true);
}

function lands(from) {
  Object.assign(state, { climb: { from, u: 0 }, high: body.at[1], air: 0, stoodAt: null });
}

const joined = (place) => (place.joins ?? []).map((j) => ({ ...j, place: list.find((p) => p.key === j.to) })).filter((j) => j.place);

function hints(html, seconds) {
  $('hint').innerHTML = html;
  shown('hint', true);
  clearTimeout(state.hinting);
  state.hinting = setTimeout(() => shown('hint', false), seconds * 1000);
}

function goesOn(join) {
  state.walking = false;
  together.leave();
  marks.clear();
  shown('bar', false);
  shown('birds', false);
  if (document.activeElement) document.activeElement.blur();
  enter(join.place, join);
}

function sized() {
  const k = drawn.measure.dots * (state.share ?? 1), w = Math.round(innerWidth * k), h = Math.round(innerHeight * k);
  if (canvas.width !== w || canvas.height !== h) Object.assign(canvas, { width: w, height: h });
}

function wish() {
  let x = 0, z = 0, runs = state.keys.has('ShiftLeft') || state.keys.has('ShiftRight');
  if (state.keys.has('KeyW') || state.keys.has('ArrowUp')) z++;
  if (state.keys.has('KeyS') || state.keys.has('ArrowDown')) z--;
  if (state.keys.has('KeyD')) x++;
  if (state.keys.has('KeyA')) x--;
  if (state.keys.has('ArrowLeft') || state.keys.has('ArrowRight')) state.rides = null;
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
  state.ahead = z ? (z / Math.hypot(x, z)) * much : 0;
  state.aside = x ? (x / Math.hypot(x, z)) * much : 0;
  state.hastes = runs;
  const m = (Math.hypot(x, z) || 1) / (much || 1), s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  return [(x * c + z * s) / m, (z * c - x * s) / m, runs && !voyage?.morning?.carries];
}

let last = 0, jumped = false, rested = false, last_ = 0;
function frame(now) {
  requestAnimationFrame(frame);
  if (!state.walking) return void (last = now);
  if (!drawn.measure.due(now)) return;
  const from = performance.now();
  const dt = Math.min(0.05, (now - last) / 1000 || 0.016);
  last = now;
  sized();
  const at = body.at;
  voyage?.before(dt, now);
  for (const c of solid.near(at[0], at[2], 2.5)) if (!c.solid) drawn.near(c, solid);
  drawn.town.gorge?.hangs((Date.now() / 1000) % 86400, [body.at, ...[...together.friends.values()].flatMap((f) => (f.at ? [f.at] : []))], dt);
  if (!state.held) moved(dt);
  jumped = false;
  timeRuns(dt);
  const join = state.held || voyage?.on ? null : state.joins?.find((j) => Math.hypot(body.at[0] - j.at[0], body.at[2] - j.at[1]) < j.near);
  if (join) return void goesOn(join);
  const { evening } = state, second = Date.now() / 1000;
  if (evening && !state.held) state.want = evening.hour(second);
  const shared = state.held ? null : (site?.hour?.(voyage) ?? null);
  if (shared !== null) Object.assign(state, { want: shared, hourTurn: 1 });
  state.t += Math.max(-dt * 0.6, Math.min(dt * 0.6, state.want - state.t));
  state.gone = !evening ? null : state.held ? (state.heldAt ?? goneAt(evening.sets, state.t)) : evening.gone(second);
  if (evening && !state.held && !(now - state.slidAt < 700) && document.activeElement !== $('hour')) {
    state.slidAt = now;
    $('hour').value = slid(state.want);
  }
  const stood = shownAt(), afloat = !!voyage?.on, low = afloat ? voyage.low : body.eyes(dt) + (state.seat = (state.seat ?? 0) + ((state.sat?.high ?? 0) - (state.seat ?? 0)) * (1 - Math.exp(-dt / body.numbers.posesIn)));
  if (state.wakes) state.low = 0.34;
  else if (state.rises) rising(dt);
  else state.low = afloat ? state.low + (low - state.low) * (1 - Math.exp(-dt * 7)) : site && !state.held ? ducks(dt, stood, low) : low;
  const seen = afloat ? voyage.eye(dt, stood, state.low) : null, swum = diver && !afloat ? diver.eye(dt, state.yaw) : null, borne = drawn.crown && !state.held ? drawn.crown.carries(stood, now / 1000) : [0, 0, 0], back = body.own.backBy, turned = (body.own.bodyYaw * Math.PI) / 180, own = [stood[0] - Math.sin(turned) * back + borne[0], stood[1] + state.low + borne[1], stood[2] - Math.cos(turned) * back + borne[2]], eye = state.held?.eye ?? seen?.eye ?? swum ?? (state.tied?.body ? (state.tied.eyeAt = state.tied.eye(own, null, dt)) : own), way = state.held?.way ?? [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)];
  const wet = afloat || diver ? 0 : body.water - eye[1];
  $('wet').style.opacity = wet > 0 ? Math.min(0.9, 0.62 + wet * 0.12).toFixed(2) : 0;
  state.left = drawn.fill(eye, state.held ? 40 : 5, solid);
  voyage?.fills(eye);
  last_ = now;
  const tall = innerHeight > innerWidth, others = together.step(dt);
  if (state.tied?.body) state.figures = state.tied.figures(dt, stood);
  const sea = voyage?.after(dt, now, eye, way), told = { at: stood.map((v, i) => Math.round((v + (i === 1 && body.swims && !afloat ? SwimFigure : 0)) * 1000) / 1000), yaw: Math.round(state.yaw * 1000) / 1000, pitch: Math.round(state.pitch * 1000) / 1000, doing: doing(), who: state.who, sits: sits.says(), s: Math.round(now) / 1000, waves: state.waves, ...(Crossing[key] ? { place: key } : {}), high: state.sat?.high ?? 0.42, found: finds.now, ...(state.tied?.body ? { rope: state.tied.tells() } : {}), ...(evening ? { evening: evening.told(second) } : site?.isCommon ? {} : { hour: [state.want, state.hourTurn] }) }, says = voyage ? voyage.tells(told, now / 1000) : key ? told : null;
  if (key && says) together.tell(says);
  if (!state.held && !voyage?.on) {
    noted(finds.step(stood), now / 1000);
    finds.enters(stood, now);
  }
  if (drawn.peak) drawn.peak.down = state.held ? (state.held.down ?? 0) : (drawn.lift?.down ?? 0);
  if (drawn.under) dives(dt, now, eye, way);
  drawn.terns?.step([...(state.held ? [eye] : [stood]), ...others.map((f) => f.at)], dt);
  const shows = () => drawn.frame({ eye, way, also: state.tied?.body ? [state.tied.sketch] : [], fov: state.held?.fov ?? (tall ? 76 : 64) + (voyage?.wide ?? 0) + (state.tied?.narrows ?? 0), ...(sea ?? {}), roll: state.held ? null : (seen?.roll ?? null), t: state.t, clock: now / 1000, shared: state.shared ?? (Date.now() / 1000 + sits.ahead) % 86400, still: !(evening && state.gone > 0 && state.want < 2) && Math.abs(state.want - state.t) < 1e-3, gone: state.gone, figures: [...others.map((f) => f.figure), ...lives(dt, eye, stood, others), ...(state.figures ?? [])] });
  if (debug) drawn.timed(shows);
  else shows();
  marks.step(state.tied?.near ? [] : others.filter((f) => !f.said?.stays && !(voyage?.on === 'raft' && f.said?.on === 'raft' && f.said.raft === voyage.raft)), { eye, seen: drawn.seen, solid, now });
  frames.push(now);
  if (frames.length > 90) frames.shift();
  const rate = frames.length > 2 ? ((frames.length - 1) * 1000) / (now - frames[0]) : 0;
  if (!state.held) drawn.measure.took(now, performance.now() - from, state.left);
  if (small && drawn.measure.found && drawn.measure.ceiling < 9 && state.settled !== drawn.measure.ceiling) kept('dots', (state.settled = drawn.measure.ceiling).toFixed(2));
  if (debug && Math.floor(now / 250) !== Math.floor((now - dt * 1000) / 250)) $('debug').textContent = `${rate.toFixed(0)} a second, ${drawn.timer.own.toFixed(1)} ms to ask for it, ${drawn.timer.card === null ? 'the card says no time' : `${drawn.timer.card.toFixed(1)} ms on the card`}, ${canvas.width} x ${canvas.height} (${drawn.measure.says()})\n${Math.round(drawn.counted.triangles).toLocaleString('en')} triangles, ${drawn.counted.draws} draws (shadows ${Math.round(drawn.shadowed.triangles).toLocaleString('en')})\n${(state.bytes / 1e6).toFixed(2)} MB, ${(state.ready / 1000).toFixed(1)} s to walk, ${state.left} to lay\nat ${eye.map((v) => v.toFixed(1)).join(' ')}`;
}

function dives(dt, now, eye, way) {
  const { under } = drawn, clock = state.held?.clock ?? (Date.now() / 1000) % 86400, held = !!state.held;
  under.step(dt, clock);
  under.reef?.step(eye);
  under.shoals?.step(dt, clock, eye, under.depth > -0.4);
  under.slow?.step(dt, clock, eye);
  if (!held) under.breathes(dt, eye, way, diver.breath <= 0);
  if (!held) under.stirs(dt, eye, diver.moved ?? 0);
  under.moves(dt);
  diver.heard?.step(under.depth > 0, now / 1000, document.hidden);
  diver.moved = 0;
}

function timeRuns(dt) {
  if (state.held || site?.isCommon) return;
  const { evening } = state, holds = !!voyage?.on || !!voyage?.morning?.quiet, own = voyage?.ownsTheHour, dusk = own ? voyage.untilDusk : evening ? evening.sets.marks.find((m) => m[1] >= 1)?.[0] - evening.gone(Date.now() / 1000) : (1 - state.want) * DayLasts * 0.25;
  const more = sits.step(dt, { seated: (Rest$.Seated(body.own.pose) || !!state.sat) && !holds && !voyage?.minds?.visits, lies: !holds && body.own.pose === 3, yaw: state.yaw, pitch: state.pitch, busy: holds || body.swims || !!state.climb || !!state.ladder || !!body.down, me: together.me, friends: new Map([...together.friends].filter(([, f]) => !f.said?.own)), mark: dusk > 0 ? dusk : undefined });
  if (more <= 0 || holds) return;
  if (own) return void voyage.sitsOut(more);
  if (evening) return evening.passes(more);
  state.want = Math.max(state.want, Math.min(1, state.want + more / (DayLasts * 0.25)));
  if (document.activeElement !== $('hour')) $('hour').value = slid(state.want);
}

function lives(dt, eye, stood, others) {
  if (!life) return [];
  const clock = (Date.now() / 1000 + sits.ahead) % 86400, me = { at: stood, low: state.low, vel: state.stoodAt ? stood.map((v, i) => (v - state.stoodAt[i]) / Math.max(dt, 1e-3)) : [0, 0, 0] };
  state.stoodAt = stood;
  life.sees = (at) => !drawn.seen || within(drawn.seen, [at[0] - 1, at[1], at[2] - 1], [at[0] + 1, at[1] + 2, at[2] + 1]);
  life.gone = state.gone;
  life.hour(state.t > 0.7 && !voyage?.morning?.light ? 'dusk' : 'noon', eye, clock, voyage?.morning?.light ? 0.4 : state.t);
  return life.step(dt, clock, eye, [me, ...others.map((f) => ({ at: f.at, vel: f.vel ?? [0, 0, 0] }))], drawn.can.folkTo);
}

function noted(found, now) {
  if (!found) return;
  for (const i of found.fresh) drawn.birds[i].found = now;
  kept(`birds ${key}`, String(finds.had | finds.now));
  $('birds').classList.add('now');
  clearTimeout(state.birding);
  state.birding = setTimeout(() => $('birds').classList.remove('now'), 6000);
  $('hint').textContent = found.all ? 'That was the fifth. Look around you.' : 'A carved bird!';
  shown('hint', true);
  clearTimeout(state.hinting);
  state.hinting = setTimeout(() => shown('hint', false), found.all ? 5000 : 1800);
  if (found.all) drawn.flying.begins(now);
}

together.foundSaid = (mask) => state.walking && noted(finds.together(mask), performance.now() / 1000);

function moved(dt) {
  let [vx, vz, runs] = wish();
  const slows = voyage?.slows ?? 1;
  if (slows !== 1) [vx, vz, runs] = [vx * slows, vz * slows, false];
  if (sits.waits(!!(vx || vz), dt)) vx = vz = 0;
  if (voyage?.gaze && !voyage.on) [vx, vz, runs] = voyage.gaze.halts(vx, vz, runs, dt);
  if (voyage?.on) return void voyage.moves(dt, vx * (runs ? DeckRun : DeckWalk), vz * (runs ? DeckRun : DeckWalk), jumped, body, state.high);
  if (state.wakes) {
    if (vx || vz || jumped) {
      Object.assign(state, { wakes: null, rises: { u: 0, pitch: state.pitch } });
      shown('been', false);
    }
    return;
  }
  if (state.rises && state.rises.u < 0.75) return;
  if (state.climb) {
    state.climb.u += dt / 0.6;
    if (state.climb.u >= 1) state.climb = null;
    state.high = body.at[1];
    return;
  }
  [state.yaw, state.pitch] = body.turns(state.yaw, state.pitch);
  const leaps = body.rests(dt, rested, !!(vx || vz), runs && !!(vx || vz), jumped);
  rested = false;
  if (state.sat && !Rest$.Seated(body.own.pose)) state.sat = null;
  if (state.sat || body.down || Rest$.Seated(body.own.pose)) return;
  const { tied } = state;
  if (tied && !drawn.lift && !state.falls) {
    tied.before(dt, body);
    const by = tied.moves(dt, vx, vz, body, jumped);
    if (by === 'out') return void (state.high = body.at[1]);
    if (by) {
      [vx, vz] = by;
      jumped = false;
    }
  }
  state.ladder ??= Ladder.met(drawn.town.facts.ladders, body, vx, vz);
  if (state.ladder) {
    const from = [body.at[0], state.high, body.at[2]], left = jumped || state.ladder.step(dt, state.ahead, body, state.pitch);
    if (jumped) body.stands = false;
    if (left) {
      state.ladder = null;
      if (!jumped) state.climb = { from, u: 0 };
    }
    state.high = left && !jumped ? state.high : state.high + (body.at[1] - state.high) * (1 - Math.exp(-dt * 13));
    return;
  }
  if (voyage?.moves(dt, vx * DeckWalk, vz * DeckWalk, jumped, body, state.high)) return;
  if (diver) {
    if (jumped && diver.dives) diver.rises = 0.9;
    if (diver.step(dt, { ahead: state.ahead, aside: state.aside, hastes: state.hastes, yaw: state.yaw, pitch: state.pitch, up: state.keys.has('Space') })) {
      state.high = body.at[1];
      state.air = 0;
      return;
    }
  }
  if (drawn.lift) return lifted_(dt, vx, vz);
  if (state.falls || (drawn.peak && body.at[1] < -Falls)) return falls(dt);
  const { gorge } = drawn.town;
  if (gorge) body.water = gorge.water(body.at[0], body.at[2]) ?? drawn.town.facts.water;
  if (gorge?.walks(dt, vx * (runs ? DeckRun : DeckWalk), vz * (runs ? DeckRun : DeckWalk), jumped, body)) {
    state.air = body.stands ? 0 : state.air + dt;
    state.high += (body.at[1] - state.high) * (1 - Math.exp(-dt * 16));
    return;
  }
  if (drawn.crown?.rides(dt, vx, vz, body, (Date.now() / 1000 + sits.ahead) % 86400, fell)) {
    state.air = 0;
    state.high += (body.at[1] - state.high) * (1 - Math.exp(-dt * 9));
    return;
  }
  const was = [...body.at], high = state.high;
  const goes = body.strides(dt, [vx, vz], runs), [gx, gz] = life && body.stands ? slides.bent(body, state.low, goes, dt, life.all) : goes;
  body.step(dt, gx * dt, gz * dt, leaps);
  if (life && body.stands) firm.holds(body, was, life.all, goes, dt);
  voyage?.keepsOff(body);
  const up = body.at[1] - was[1], far = Math.hypot(body.at[0] - was[0], body.at[2] - was[2]);
  if (up > 0.5 && up < 3 && far < 1.2) state.climb = { from: [was[0], high, was[2]], u: 0 };
  state.air = body.stands || body.swims ? 0 : state.air + dt;
  state.steep = (state.steep ?? 0) * Math.exp(-dt * 6) + (up > 0 && far < up * 0.8 && body.stands ? dt * 6 : 0);
  if (!state.climb) state.high = body.shown;
}

function fell(begins) {
  shown('fall', begins);
  if (begins) return;
  Object.assign(state, { climb: null, ladder: null, sat: null, high: body.at[1], air: 0 });
  hints('Somebody shakes their head at you, kindly.', 5);
}

function lifted_(dt, vx, vz) {
  drawn.lift.step(dt, body, [vx, vz]);
  const { rides } = state;
  if (rides) {
    const was = rides.u ?? 0, u = (rides.u = turnsTo(drawn.lift.left)), part = u < 1 ? (u - was) / (1 - was) : 1, off = Math.atan2(Math.sin(rides.yaw - state.yaw), Math.cos(rides.yaw - state.yaw));
    state.yaw += off * part;
    state.pitch += (rides.pitch - state.pitch) * part;
  }
  state.high = body.at[1];
  if (!drawn.lift.there) return;
  drawn.lift = null;
  drawn.peak.down = 0;
  hints(touch ? 'Left thumb walks, right thumb looks' : 'W A S D to walk, drag or click to look', 6);
}

function falls(dt) {
  const f = (state.falls ??= { s: 0, up: body.up });
  f.s += dt;
  f.up = Math.max(-46, f.up - 9 * dt);
  body.at[1] += f.up * dt * (f.s < 2.6 ? 1 : 0);
  Object.assign(body, { stands: false, swims: false, up: f.up });
  state.high = body.at[1];
  $('dark').style.opacity = f.s < 2.7 ? Math.min(1, Math.max(0, (f.s - 0.7) / 1.5)) : Math.max(0, 1 - (f.s - 2.9) / 1.6);
  if (f.s < 2.7) return;
  if (!f.back) {
    f.back = true;
    const { again, faces } = drawn.town.facts.peak;
    body.back(again);
    state.high = body.at[1];
    state.yaw = Math.atan2(faces[0] - again[0], faces[2] - again[2]);
    state.pitch = 0.02;
  }
  body.at = [...drawn.town.facts.peak.again];
  if (f.s < 4.4) return;
  state.falls = null;
  $('dark').style.opacity = 0;
}

function rising(dt) {
  const r = state.rises, soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), was = r.u;
  r.u += dt / 2.6;
  state.low = 0.34 + (0.8 - 0.34) * soft(r.u * 2.2) + (Eye - 0.8) * soft(r.u * 2.2 - 1.2);
  state.pitch += (0.02 - r.pitch) * (soft(r.u * 1.7) - soft(was * 1.7));
  if (r.u >= 1) state.rises = null;
}

function ducks(dt, [x, y, z], low) {
  const stands = body.stands && !state.sat && !state.climb && !state.ladder && Rest$.Seated(body.own.pose) === false, s = Math.sin(state.yaw), c = Math.cos(state.yaw), bare = (d) => {
    const at = [x, y + low - d, z];
    return !solid.between([x, y + 1, z], at) && [[0.34, 0, 0], [0.28, 0.2, 0], [0.28, -0.2, 0], [0.26, 0, 0.17], [0.26, 0, -0.17]].every(([on, side, up]) => !solid.between(at, [x + s * on + c * side, at[1] + up, z + c * on - s * side]));
  }, wants = stands ? ([0, 0.14, 0.28, 0.42, 0.54].find(bare) ?? state.ducks ?? 0) : 0;
  state.ducks = (state.ducks ?? 0) + (wants - (state.ducks ?? 0)) * (1 - Math.exp(-dt * (wants > (state.ducks ?? 0) ? 16 : 4)));
  return low - state.ducks;
}

function shownAt() {
  if (voyage?.on) return voyage.feet();
  if (state.sat) return [...state.sat.at];
  if (!state.climb) return [body.at[0], state.high, body.at[2]];
  const { from, u } = state.climb, soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), a = soft(u * 1.6 - 0.6), b = soft(u * 1.5);
  return [from[0] + (body.at[0] - from[0]) * a, from[1] + (body.at[1] - from[1]) * b, from[2] + (body.at[2] - from[2]) * a];
}

function doing() {
  if (state.wakes) return 'sit';
  if (state.sat) return 'seat';
  if (Rest$.Seated(body.own.pose)) return 'sit';
  if (state.climb || state.ladder || state.steep > 0.6) return 'climb';
  return body.swims ? 'swim' : state.air > 0.1 ? 'air' : 'walk';
}

function sitsDown() {
  if (voyage?.on) return void voyage.sitsDown();
  if (state.wakes) return;
  if (sits.answers(true) && (state.sat || Rest$.Seated(body.own.pose))) return;
  if (!body.stands || body.down) return;
  if (state.tied?.out) return void (state.tied.low = !state.tied.low);
  if (state.tied?.holds) return state.tied.sits(!state.tied.sat);
  if (state.sat) return stands();
  if (Rest$.Seated(body.own.pose) || Math.hypot(body.own.pace.x, body.own.pace.z) > 0.2) return void (rested = true);
  const [x, y, z] = body.at, s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  for (const far of [0.3, 0.42, 0.55, 0.7]) {
    const px = x + s * far, pz = z + c * far, top = solid.over(px, pz, y + 0.25, y + 0.66);
    if (top === -Infinity || solid.under(px, pz, top + 0.1, top + 1) < Infinity) continue;
    state.sat = { high: Math.min(0.7, Math.max(0.24, top - y)), at: [px, y, pz] };
    state.yaw += Math.PI;
    OwnRest$.Takes(body.numbers, body.own, (state.yaw * 180) / Math.PI, 2, false, -1);
    body.gave = [body.own.yaw, body.own.pitch];
    return;
  }
  rested = true;
}

function stands() {
  state.sat = null;
  OwnRest$.StandsUp(body.numbers, body.own);
}

function waves() {
  state.waves = (state.waves + 1) % 1000000;
  $('hint').textContent = together.friends.size ? 'You wave' : 'You wave, though nobody is here to see it';
  shown('hint', true);
  clearTimeout(state.hinting);
  state.hinting = setTimeout(() => shown('hint', false), 1400);
}

together.hourSaid = (hour, before) => {
  if (!hour || !state.same || !state.walking || site?.isCommon || (site && voyage?.morning?.light && hour[1] === state.hourTurn)) return;
  if (hour[1] < state.hourTurn || (hour[1] === state.hourTurn && (!(before || (site && voyage && (!voyage.morning || voyage.morning.after))) || Math.abs(hour[0] - state.want) < 1e-4))) return;
  if (voyage?.ownsTheHour && hour[1] === state.hourTurn) return void voyage.hearsTheHour(hour[0]);
  [state.want, state.hourTurn] = hour;
  $('hour').value = state.want;
};

together.eveningSaid = (said) => {
  if (said && state.evening && state.same && state.walking) state.evening.heard(said, Date.now() / 1000);
};

function turnBy(dx, dy, k) {
  state.rides = null;
  state.yaw += dx * k;
  state.pitch = Math.max(-1.45, Math.min(1.45, state.pitch - dy * k));
}

const writes = (e) => !!e.target.closest?.('input:not([type=range], [type=checkbox]), textarea');
addEventListener('keydown', (e) => {
  if (!state.walking || writes(e)) return;
  if (e.code === 'Space' && !e.repeat) jumped = true;
  if (e.code === 'KeyF' && !e.repeat) waves();
  if (e.code === 'KeyC' && !e.repeat) sitsDown();
  if (e.code === 'KeyE' && !e.repeat) voyage?.uses();
  if (e.code === 'Space' || e.code.startsWith('Arrow')) e.preventDefault();
  state.keys.add(e.code);
});
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => state.keys.clear());
addEventListener('pointerdown', () => diver && !diver.heard && import('./diver.js').then((m) => (diver.heard ??= new m.Heard())).catch(() => {}));
$('breath').addEventListener('change', (e) => {
  if (diver) diver.endless = !e.target.checked;
  e.target.blur();
});

const walksFrom = (x, y) => walkingSide(x) && (innerHeight <= innerWidth || y > innerHeight / 2);
const fingers = {
  all: new Map(),
  pair: null,
  down(e) {
    this.all.set(e.pointerId, { x: e.clientX, y: e.clientY, at: performance.now() });
    const [a, b] = [...this.all.values()];
    this.pair = this.all.size === 2 && Math.abs(a.at - b.at) < 220 ? { at: performance.now(), up: 0, far: 0 } : null;
    return true;
  },
  up(e) {
    const was = this.all.get(e.pointerId), p = this.pair;
    this.all.delete(e.pointerId);
    if (!p || !was || e.type !== 'pointerup') return false;
    p.far = Math.max(p.far, Math.hypot(e.clientX - was.x, e.clientY - was.y));
    p.up++;
    return p.up === 2 && p.far < 22 && performance.now() - p.at < 420;
  },
};

canvas.addEventListener('pointerdown', (e) => {
  shown('panel', false);
  const mouse = e.pointerType === 'mouse';
  const taken = voyage?.down({ id: e.pointerId, x: e.clientX, y: e.clientY, at: e.timeStamp }, mouse);
  if ((taken !== 'hand' || (voyage.morning?.rows && !mouse)) && !(mouse && voyage?.works)) voyage?.looks.presses(e.pointerId, document.pointerLockElement ? innerWidth / 2 : e.clientX, document.pointerLockElement ? innerHeight / 2 : e.clientY);
  if (taken) taken === 'hand' || fingers.down(e);
  else if (!mouse && state.tied?.thumb(e.clientX, true)) (state.thumbs ??= new Map()).set(e.pointerId, state.tied.thumb(e.clientX, false)), (e.clientX < innerWidth / 2 ? (state.stick ??= { id: e.pointerId, x0: e.clientX, y0: e.clientY, x: e.clientX, y: e.clientY }) : (state.look ??= { id: e.pointerId, x: e.clientX, y: e.clientY, from: performance.now(), far: 99 }));
  else if (mouse) {
    if (voyage?.on === 'raft' && (document.pointerLockElement || voyage.calling() || voyage.pointsAt(e.clientX, e.clientY))) voyage.uses();
    state.look = { id: e.pointerId, x: e.clientX, y: e.clientY };
    if (!document.pointerLockElement)
      try {
        canvas.requestPointerLock?.()?.catch?.(() => {});
      } catch {}
  } else if (fingers.down(e) && walksFrom(e.clientX, e.clientY) && !(state.stick?.id >= 0)) state.stick = { id: e.pointerId, x0: e.clientX, y0: e.clientY, x: e.clientX, y: e.clientY };
  else if (!state.look) state.look = { id: e.pointerId, x: e.clientX, y: e.clientY, from: performance.now(), far: 0 };
  try {
    canvas.setPointerCapture(e.pointerId);
  } catch {}
  e.preventDefault();
});
addEventListener('pointermove', (e) => {
  if (document.pointerLockElement) voyage?.looks.turned(Math.abs(e.movementX) + Math.abs(e.movementY));
  else voyage?.looks.moves(e.pointerId, e.clientX, e.clientY);
  if (document.pointerLockElement) return turnBy(e.movementX, e.movementY, 0.0022);
  if (voyage?.drags(e.pointerId, e.clientX, e.clientY)) return;
  if (state.stick?.id === e.pointerId) Object.assign(state.stick, { x: e.clientX, y: e.clientY });
  if (state.look?.id !== e.pointerId) return;
  if (voyage?.gaze && e.pointerType !== 'mouse') {
    state.rides = null;
    voyage.gaze.turns(e.clientX - state.look.x, e.clientY - state.look.y, e.timeStamp - (state.look.moved ?? e.timeStamp - 16), e.clientX, (state.look.x0 ??= state.look.x));
    state.look.moved = e.timeStamp;
  } else turnBy(e.clientX - state.look.x, e.clientY - state.look.y, (e.pointerType === 'mouse' ? 0.004 : 0.0062) * follows());
  state.look.far += Math.abs(e.clientX - state.look.x) + Math.abs(e.clientY - state.look.y);
  Object.assign(state.look, { x: e.clientX, y: e.clientY });
});
const lifted = (e) => {
  const pointed = voyage?.looks.lifts(e.pointerId);
  const thumb = state.thumbs?.get(e.pointerId);
  if (thumb) {
    state.thumbs.delete(e.pointerId);
    if (state.tied) state.tied.hands[thumb] = false;
    if (state.stick?.id === e.pointerId) state.stick = null;
    if (state.look?.id === e.pointerId) state.look = null;
    return;
  }
  if (voyage?.up(e.pointerId, e.type === 'pointerup', e.timeStamp)) return void fingers.up(e);
  if (e.pointerType !== 'mouse' && fingers.up(e)) {
    state.stick = state.look = null;
    return waves();
  }
  if (state.stick?.id === e.pointerId) state.stick = null;
  if (state.look?.id === e.pointerId) {
    if (!pointed && e.type === 'pointerup' && e.pointerType !== 'mouse' && state.look.far < 8 && performance.now() - state.look.from < 250 && !fingers.pair && !voyage?.tapped(e.clientX, e.clientY, e.timeStamp)) jumped = true;
    state.look = null;
  }
};
addEventListener('pointerup', lifted);
addEventListener('pointercancel', lifted);
canvas.addEventListener('contextmenu', (e) => e.preventDefault());

$('button').addEventListener('click', () => {
  if (document.pointerLockElement) document.exitPointerLock();
  shown('panel', !$('panel').classList.contains('on'));
});
$('hour').addEventListener('input', (e) => {
  state.want = hourOf(Number(e.target.value));
  e.target.blur();
  if (state.evening) return state.evening.turned(state.want, Date.now() / 1000);
  state.hourTurn++;
  kept('hour', e.target.value);
});
$('sits').addEventListener('click', sitsDown);
$('been').addEventListener('click', skipsTheMorning);
$('wave').addEventListener('click', () => {
  shown('panel', false);
  waves();
});
$('sit').addEventListener('click', () => {
  shown('panel', false);
  sitsDown();
});
for (const name of ['size', 'glow', 'under']) {
  const at = $(`words-${name}`), most = Number(at.max) || 1, was = Math.max(0, Math.min(most, Math.round(Number(kept(`words ${name}`) ?? 0)) || 0)), box = at.type === 'checkbox';
  state.words[name] = was;
  if (box) at.checked = was > 0;
  else at.value = was;
  at.addEventListener('input', () => {
    state.words[name] = box ? Number(at.checked) : Number(at.value);
    kept(`words ${name}`, String(state.words[name]));
    at.blur();
  });
}
$('same').addEventListener('change', (e) => (state.same = e.target.checked));
$('back').addEventListener('click', () => {
  Object.assign(state, { sat: null, climb: null, ladder: null, wakes: null, rises: null, falls: null });
  drawn.lift = null;
  voyage?.goesBack();
  body.back();
  state.high = body.at[1];
  shown('panel', false);
});
$('others').addEventListener('click', choose);
$('again').addEventListener('click', choose);

async function start() {
  if (site) standsIn().catch((e) => console.warn(e.message));
  const r = await fetch('places.json'), said = await r.json();
  list = said.places;
  state.people = said.people ?? 0;
  for (const p of list) if (p.sound) window.walk.sounds.add(p.key);
  state.low = Eye;
  Who.forEach((w, i) => {
    const b = document.createElement('button');
    b.style.backgroundPositionX = `${(i * 100) / (Who.length - 1)}%`;
    b.style.setProperty('--mark', w.mark);
    b.setAttribute('aria-label', `Somebody to be, ${i + 1} of ${Who.length}`);
    b.addEventListener('click', () => chosen(i));
    $('who').append(b);
  });
  const was = Number(kept('who') ?? NaN);
  chosen(Number.isInteger(was) && was >= 0 && was < Who.length ? was : Math.floor(Math.random() * Who.length));
  $('title').textContent = said.title;
  $('said').textContent = said.said;
  for (const [i, p] of list.entries()) {
    const step = document.createElement('li'), b = document.createElement('button'), words = document.createElement('div'), name = document.createElement('strong'), line = document.createElement('span');
    if (p.leg) step.append(Object.assign(document.createElement('p'), { textContent: p.leg }));
    if (p.picture) b.append(Object.assign(document.createElement('img'), { loading: 'lazy', src: p.picture, alt: '', width: 800, height: 450 }));
    name.textContent = p.name;
    line.textContent = p.tale ?? p.line;
    p.said = document.createElement('em');
    words.append(name, line, p.said);
    b.append(words);
    b.addEventListener('click', () => enter(p));
    step.style.setProperty('--on', i / (list.length - 1));
    step.append(b);
    if (p.key === 'the-cay') {
      const past = Object.assign(document.createElement('button'), { className: 'past', textContent: $('been').textContent });
      past.addEventListener('click', () => enter(p, null, true));
      step.append(past);
    }
    $('list').append(step);
  }
  if (debug) shown('debug', true);
  requestAnimationFrame(frame);
  if (site) return void site.begins({ enter: (key, ...how) => enter(list.find((p) => p.key === key), ...how), chosen, leaves: choose, ends: () => voyage && ends(), places: list, hints });
  const asked = list.find((p) => location.hash.startsWith(`#${p.key}`));
  if (asked) enter(asked);
  else shown('places', true);
  together.start();
}

window.walk = { state, together, marks, sits, ducks, sounds: new Set(), get voyage() { return voyage; }, get key() { return key; }, get folk() { return folk; }, get life() { return life; }, get tied() { return state.tied; }, get body() { return body; }, get diver() { return diver; }, get drawn() { return drawn; }, get solid() { return solid; } };
start().catch((e) => {
  $('trouble-said').textContent = e.message;
  shown('trouble', true);
});
