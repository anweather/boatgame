// The page of the city under the sea, held without drawing: its water is the game's, the bell comes down and lets one out and in again, nothing that could be seen is left undrawn, the lamps are fed one after another, a swimmer who does nothing is carried round the whole ring of currents, every door lets one through, a bell of air holds one at its water's skin, and the made page keeps within what a page may be. Left out where the page is not made. Usage: node --test tools/deep-page/page.test.mjs.
import assert from 'node:assert/strict';
import { existsSync, mkdirSync, readFileSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { Breath, Lasts } from './page/breath.js';
import { Deep } from './page/deep.js';
import { LampEvery, LampFrom, Lamps, burns, feeds, passes, pastured } from './page/hours.js';
import { Rescue } from './page/rescue.js';
import { Ride } from './page/ride.js';
import { Swimmer, Wide } from './page/swim.js';
import { hasNet } from '../walk-code/make.mjs';
import { Files, told } from './numbers.mjs';
import { File, fresh } from './rules.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), made = existsSync(join(out, 'deep.json')), scripts = join(here, '../../unity/Assets/Boat/Scripts');
const read = (f) => readFileSync(join(scripts, f), 'utf8'), numbers = (t) => [...t.matchAll(/([\d.]+)f?/g)].map((m) => Number(m[1]));
mkdirSync(join(here, 'build'), { recursive: true });
writeFileSync(join(here, 'build/shaders.mjs'), readFileSync(join(here, 'page/shaders.js'), 'utf8').replace('./undershaders.js', '../../walk-page/page/undershaders.js').replace('./water.js', '../page/water.js'));
const { water } = await import('./build/shaders.mjs');
let kept;
const deep = () => {
  if (kept) return kept;
  const parts = JSON.parse(readFileSync(join(out, 'deep.json'), 'utf8')).parts, text = Array.from({ length: parts }, (_, i) => JSON.parse(readFileSync(join(out, `deep/${i}.json`), 'utf8'))).join('');
  return (kept = new Deep(new Uint8Array(gunzipSync(Buffer.from(text, 'base64')))));
};

test('the water takes the colours by the game’s own numbers', () => {
  const game = read('Sea/Shaders/UnderClear.hlsl'), own = read('LandPlan/Deep/DeepWater.cs'), of = (name) => numbers(game.match(new RegExp(`${name} = float3\\(([^)]*)\\)`))[1]);
  assert.deepEqual(numbers(own.match(/FallsDown = new\(([^)]*)\)/)[1]), of('ClearFalls'));
  assert.deepEqual(numbers(own.match(/TakesAlong = new\(([^)]*)\)/)[1]), of('ClearLost'));
  assert.match(water, /const vec3 ClearLost = vec3\(0\.3, 0\.075, 0\.045\)/);
});

test('the page\'s numbers and rules are the game\'s, turned from its C#', { skip: !hasNet() }, () => {
  assert.equal(readFileSync(Files.js, 'utf8'), told().js, 'node tools/deep-page/numbers.mjs');
  assert.equal(readFileSync(Files.hlsl, 'utf8'), told().hlsl, 'node tools/deep-page/numbers.mjs');
  assert.equal(readFileSync(File, 'utf8'), fresh(), 'node tools/deep-page/rules.mjs');
});

test('a swimmer who does nothing is carried round the whole ring', { skip: !made }, () => {
  const solid = deep().solid, s = new Swimmer(solid, [...solid.lines[0].at.slice(0, 3)]), seen = new Set();
  let back = 0;
  for (let i = 0; i < 60 * 400 && !back; i++) {
    s.step(1 / 60, {});
    seen.add(s.run.line);
    assert.ok(s.run.off < 3.4, `put out of ${solid.lines[s.run.line].name} at ${s.at.map((v) => v.toFixed(1))}`);
    if (seen.size === 3 && s.run.line === 0) back = i / 60;
  }
  assert.ok(back > 60, 'never came round');
  console.log(`round the ring in ${back.toFixed(0)} s`);
});

test('every door lets one through', { skip: !made }, () => {
  const solid = deep().solid.quiet(), shut = [];
  for (const h of deep().facts.homes) for (const d of h.doors) {
    const s = new Swimmer(solid, d.at.map((v, i) => v + d.way[i] * 0.75));
    for (let i = 0; i < 60 * 5; i++) s.step(1 / 60, { ahead: 1, yaw: Math.atan2(-d.way[0], -d.way[2]), pitch: Math.asin(-d.way[1]) });
    const through = d.at.reduce((n, v, i) => n + (v - s.at[i]) * d.way[i], 0);
    if (through < 0.4) shut.push(`${h.kind}, ${h.who}: ${through.toFixed(2)} m`);
  }
  assert.deepEqual(shut, []);
});

test('nobody is ever inside the rock, and a bell holds one at its water', { skip: !made }, () => {
  const solid = deep().solid, b = deep().facts.bells[0], s = new Swimmer(solid, [b.at[0], b.at[1] - 1.2, b.at[2]]);
  for (let i = 0; i < 300; i++) {
    s.step(1 / 60, { up: 1 });
    assert.ok(solid.off(s.at) > Wide - 0.12);
  }
  assert.ok(s.dry && Math.abs(s.at[1] - b.at[1] - 0.62) < 0.25, `${s.at}`);
});

test('the bell comes down over the town, lets one out under its rim and in again', { skip: !made }, () => {
  const { solid } = deep(), ride = new Ride(deep()), begun = solid.diving.at[1];
  let was = begun;
  for (let i = 0; i < 60 * 40 && !ride.done; i++) {
    ride.goes(1 / 60);
    assert.ok(solid.diving.at[1] < was + 0.06, 'it jumps');
    was = solid.diving.at[1];
  }
  assert.ok(ride.done && was < begun - 7);
  const s = new Swimmer(solid, ride.seat), goes = (t, how) => {
    for (let i = 0; i < 60 * t; i++) s.step(1 / 60, how);
  };
  goes(2, {});
  assert.ok(s.dry?.diving, 'no air in the bell');
  goes(3, { ahead: 1, pitch: -1.5, yaw: 1 });
  assert.ok(!s.dry && s.at[1] < was - 0.4, `not out: ${s.at}`);
  s.at = [solid.diving.at[0], was - 1.6, solid.diving.at[2]];
  goes(4, { up: 1 });
  assert.ok(s.dry?.diving, 'not in again');
  solid.diving = null;
});

const swims = (b, how, until) => {
  let t = 0;
  while (t < 999 && !until(b)) b.step(1 / 30, { ...how, time: (t += 1 / 30) });
  return t;
};

test('one breath is long, ends, and says so three ways before it does', () => {
  const b = new Breath(), signs = [];
  const long = swims(b, { stroke: 1 }, (b) => (signs.push([b.left, b.sight, b.last, b.puffs.at(-1)?.many ?? 17, b.puffs.at(-1)?.wide ?? 1]), b.gone));
  assert.ok(long > Lasts && long < Lasts * 1.5, `${long} s`);
  const early = signs.find((s) => s[0] < 0.6), late = signs.find((s) => s[0] < 0.08);
  assert.ok(early[1] > 0.99 && early[2] === 0 && late[1] < 0.7 && late[2] > 0.9 && late[3] < early[3] / 2 && late[4] < early[4] / 1.5);
  assert.ok(swims(new Breath(), { stroke: 0 }, (b) => b.gone) > long && swims(new Breath(), { stroke: 1, hurry: true }, (b) => b.gone) < long);
  assert.ok(swims(b, { air: true }, (b) => b.left === 1) < 6);
});

test('air is within one breath of every door and all along the ring, and whoever has none left is brought to it through water', { skip: !made }, () => {
  const { solid, facts } = deep(), from = [...facts.homes.flatMap((h) => h.doors.map((d) => d.at.map((v, i) => v + d.way[i]))), ...facts.homes.filter((h) => !h.away && h.kind !== 'Bell').flatMap((h) => h.rooms), ...solid.lines.flatMap((l) => Array.from({ length: Math.floor(l.at.length / 12) }, (_, i) => [...l.at.slice(i * 12, i * 12 + 3)]))].filter((p) => solid.off(p) > 0.2);
  let most = 0, longest = 0;
  for (const p of from) {
    const r = new Rescue(solid, p, 1), end = r.path.at(-1);
    assert.ok(end[1] > -0.6 || solid.bell(end), `led to no air from ${p.map((v) => v.toFixed(1))}: ${end.map((v) => v.toFixed(1))}`);
    let t = 0;
    for (; !r.done && t < 60; t += 1 / 20) {
      r.step(1 / 20);
      assert.ok(solid.off(r.eye) > -0.05, `through a wall from ${p.map((v) => v.toFixed(1))} at ${r.eye.map((v) => v.toFixed(1))}`);
    }
    most = Math.max(most, r.long);
    longest = Math.max(longest, t);
  }
  console.log(`air at most ${most.toFixed(0)} m off, ${longest.toFixed(0)} s by the wrist, from ${from.length} places`);
  assert.ok(most / 1.2 < Lasts * 0.75 && longest < 30);
});

test('nobody swims off the edge of what there is', { skip: !made }, () => {
  const { solid } = deep();
  for (const yaw of [0, 1.6, 3.1, -1.6]) for (const pitch of [0, -1.2]) {
    const s = new Swimmer(solid, [30, -20, 40]);
    for (let i = 0; i < 30 * 120; i++) s.step(1 / 30, { ahead: 1, yaw, pitch, hurry: true });
    assert.ok(s.at[0] > -125 && s.at[0] < 119 && s.at[1] > -72 && s.at[2] < 72, `${s.at}`);
  }
});

test('no shader takes a root or a power of what may lie under nothing, nor the way of what may have none', () => {
  const texts = [['the deep', readFileSync(join(here, 'page/shaders.js'), 'utf8')], ['the people', ['reef.js', 'skin.js'].map((f) => readFileSync(join(here, '../reef-people/page', f), 'utf8')).join('')]];
  for (const [name, text] of texts) {
    const bad = [...text.matchAll(/\b(pow|sqrt|log2|acos|asin)\(([^;]{0,60})/g)].filter(([, , a]) => !/^(max|clamp|saturate|level|toward|1\.75|0\.85|9\.8|1\.0 - facing)/.test(a)).filter((m) => !/Math\.$/.test(text.slice(m.index - 5, m.index))).map((m) => m[0]);
    assert.deepEqual(bad, [], name);
    assert.doesNotMatch(text, /normalize\((vOut|normal|ray|eyeAt - at|uEye - vAt|eye - p)\)/);
  }
});

test('nothing one can see is told as hidden', { skip: !made }, () => {
  const d = deep(), { solid, facts } = d, bits = d.part('sight'), { n, box } = facts.sight, wide = Math.ceil((n[0] * n[1] * n[2]) / 8), of = (p) => {
    const q = p.map((v, i) => Math.max(0, Math.min(n[i] - 1, Math.floor((v - solid.lo[i]) / box))));
    return (q[2] * n[1] + q[1]) * n[0] + q[0];
  };
  let s = 5, seen = 0, lost = 0;
  const r = () => (s = (s * 16807) % 2147483647) / 2147483647, things = facts.shapes.filter((k) => k.many > 1000).map((k) => d.floats(`things-${k.name}`));
  for (let i = 0; i < 60000; i++) {
    const eye = [-70 + r() * 160, -50 + r() * 46, -66 + r() * 100], t = things[i % things.length], k = Math.floor(r() * (t.length / 14)) * 14, to = [t[k], t[k + 1] + 0.4, t[k + 2]], far = Math.hypot(...to.map((v, c) => v - eye[c]));
    if (far > 58 || solid.off(eye) < 0.35) continue;
    let clear = true;
    for (let m = 0.4; m < far - 0.7 && clear; m += Math.max(0.3, solid.off(eye.map((v, c) => v + ((to[c] - v) * m) / far)) * 0.8)) clear = solid.off(eye.map((v, c) => v + ((to[c] - v) * m) / far)) > 0.05;
    if (!clear) continue;
    seen++;
    if (!((bits[of(eye) * wide + (of([t[k], t[k + 1], t[k + 2]]) >> 3)] >> (of([t[k], t[k + 1], t[k + 2]]) & 7)) & 1)) lost++;
  }
  console.log(`${seen} things seen, ${lost} of them told as hidden`);
  assert.ok(seen > 1000 && lost / seen < 0.002);
});

test('the day goes round, the lamps are fed one after another and the herd comes home', () => {
  let h = -1, fed = [], was = 999;
  for (let i = 0; i < 2000; i++) {
    const f = feeds(h), [front, low] = burns(h);
    if (f?.rests) fed.push(Math.round((LampFrom - f.x) / LampEvery));
    if (f) {
      assert.ok(f.x <= was + 1e-6);
      was = f.x;
      assert.ok(low < 0.2);
    }
    assert.ok(Number.isFinite(front) && pastured(h).at.every(Number.isFinite));
    h = passes(h, 0.45);
  }
  assert.deepEqual([...new Set(fed)], Array.from({ length: Lamps }, (_, i) => i));
  assert.ok(pastured(-0.45).out > 0.95 && pastured(0).out === 0);
});

test('the page keeps within its size', { skip: !made }, () => {
  const files = readdirSync(out, { recursive: true }).map((f) => join(out, f)).filter((f) => statSync(f).isFile()), sizes = files.map((f) => statSync(f).size);
  assert.ok(files.length <= 250 && Math.max(...sizes) <= 940000 && sizes.reduce((a, b) => a + b) < 45e6);
});
