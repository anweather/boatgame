// The evening inside the Evening Door (page/evening.js, life.js, places.json's sets) held to what it promises: the sun touches the water when the bell is struck, in the arch's middle; the lamps come house by house; the seven at the water go up to the fire and one stays a little; all sit before the song, which is sung whole with its low note once, on the last word, a quarter of an hour in; two who come at different moments, by clocks that disagree, see the same; the ship leans two or three degrees; and no two people near each other share a face.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';
import { Heave } from './page/alive.js';
import { Body, Solid } from './page/body.js';
import { Evening, goneAt, hourIn, kindledIn, sungAt } from './page/evening.js';
import { Life } from './page/life.js';
import { hourAt, housesOf } from './page/light.js';
import { Folk } from './page/people.js';
import { heard } from './page/sound.js';
import { townOf } from './route.mjs';

const here = dirname(fileURLToPath(import.meta.url)), read = (f) => JSON.parse(readFileSync(join(here, f), 'utf8')), sent = (d) => readdirSync(join(here, d)).filter((f) => f.endsWith('.json')).sort().map((f) => read(join(d, f)));
const made = existsSync(join(here, 'out/evening-door/0.json')), skip = made ? false : 'the page is not made', places = read('places.json').places, door = places.find((p) => p.key === 'evening-door'), sets = door.sets, Water = 866;
const folk = made ? await (async () => {
  const base = await Folk.opened(sent('people'));
  return base.with(...(await Folk.unpacked(sent('people/home'))));
})() : null, town = made ? await townOf('evening-door') : null, facts = town?.facts;

function lived(from, to, clock = 5000) {
  const life = new Life(folk, town, new Body(new Solid(town), facts.water)), eye = [900, 6, 632], dt = 0.1;
  for (let gone = from; gone < to; gone += dt) {
    life.gone = gone;
    life.hour('dusk', eye, clock + gone, hourIn(sets, gone));
    life.step(dt, clock + gone, eye, [], 900);
  }
  return life;
}

test('the hour goes on by itself and never back, and every hour set by hand has its moment', () => {
  let was = 0;
  for (let gone = 0; gone < 1200; gone += 5) {
    const hour = hourIn(sets, gone);
    assert.ok(hour >= was, `${gone} s`);
    was = hour;
    if (hour < 2) assert.ok(Math.abs(goneAt(sets, hour) - gone) < 0.01, `${gone} s`);
  }
  assert.equal(was, 2);
  assert.ok(goneAt(sets, 0.5) < 0);
});

test('two friends whose clocks disagree by a minute see the same evening, and a hand on the hour is followed', () => {
  const first = new Evening(sets, 1000), second = new Evening(sets, 1300 + 60);
  assert.ok(second.heard(first.told(1300), 1360));
  assert.ok(Math.abs(first.gone(1400) - second.gone(1460)) < 0.02);
  assert.equal(first.heard(second.told(1460), 1400), false);
  second.turned(2, 1500);
  assert.ok(first.heard(second.told(1500), 1440));
  assert.ok(Math.abs(first.hour(1440) - 2) < 1e-6);
  first.turned(0.5, 1441);
  assert.ok(second.heard(first.told(1450), 1510));
  assert.equal(second.hour(1600), first.hour(1540));
});

test('the bell is struck when the sun touches the water, in the middle of the arch', { skip }, () => {
  const list = read('heard/evening-door.json').sounds, bell = list.find((s) => s.clip === 'bell'), at = hourAt(facts.hours, hourIn(sets, bell.when));
  assert.ok(Math.abs(at.up - facts.disc) < 0.06, `its middle stands ${at.up.toFixed(2)} degrees up`);
  const from = Math.atan2(at.sun[0], at.sun[2]), arch = Math.atan2(338 - Water, 632 - 644), off = Math.abs(from - arch) * 57.3;
  assert.ok(Math.min(off, 360 - off) < 1.2, `${off.toFixed(1)} degrees off the middle`);
  assert.ok(hourAt(facts.hours, 1.15).up < -facts.disc && hourAt(facts.hours, 2).sunLight.every((c) => c === 0));
});

test('stars: none by the last of the sun, then one, then all', { skip }, () => {
  const stars = (gone) => hourAt(facts.hours, hourIn(sets, gone)).stars;
  assert.deepEqual(stars(500), [0, 0]);
  assert.ok(stars(660)[0] < 0.02 && stars(660)[1] > 0.9);
  assert.ok(stars(800)[0] > 0.99);
});

test('the lamps are lit house by house, after the sun has touched the water and before the song', { skip }, () => {
  const { many, of } = housesOf(town), lit = (gone) => of.filter((h) => h < 0 || kindledIn(sets, h, many, gone)).length;
  assert.ok(many >= 7);
  assert.equal(lit(430), of.filter((h) => h < 0).length);
  const steps = new Set();
  for (let gone = 430; gone < 800; gone += 2) steps.add(lit(gone));
  assert.ok(steps.size >= 7, `${steps.size} steps`);
  assert.equal(lit(sets.song.from), of.length);
});

test('the seven at the water go up to the fire, one stays a little, and all sit before the song', { skip }, () => {
  const near = (life) => life.by.dusk.filter((v) => v.at(5000 + life.gone)[0] < 874 && v.p.n !== 8), at = (gone) => lived(gone - 3, gone), far = (v, clock) => Math.hypot(v.at(clock)[0] - 940, v.at(clock)[2] - 626);
  assert.equal(near(at(430)).length, 7);
  const alone = near(at(680));
  assert.deepEqual(alone.map((v) => v.p.n), [12]);
  const life = at(sets.song.from - 2);
  for (const v of life.by.dusk.filter((o) => o.p.n !== 8)) {
    assert.ok(['sit', 'floor'].includes(v.kind) && !v.way, `${facts.who[v.p.n].name} does not sit`);
    assert.ok(far(v, 5000 + life.gone) < 7.5, `${facts.who[v.p.n].name} is ${far(v, 5000 + life.gone).toFixed(1)} m from the fire`);
  }
});

test('nobody jumps on the way up, and who comes in the middle of it sees them where the others do', { skip }, () => {
  const life = lived(585, 586), was = new Map(), clock = 5000;
  for (let gone = 586; gone < 800; gone += 0.1) {
    life.gone = gone;
    life.step(0.1, clock + gone, [900, 6, 632], [], 900);
    for (const v of life.by.dusk) {
      const p = v.at(clock + gone), o = was.get(v);
      if (o && v.later) assert.ok(Math.hypot(p[0] - o[0], p[2] - o[2]) < 0.75, `${facts.who[v.p.n].name} jumps at ${gone.toFixed(1)} s`);
      was.set(v, p);
    }
  }
  const early = lived(585, 640), late = lived(637, 640);
  early.by.dusk.forEach((v, i) => {
    const a = v.at(clock + early.gone), b = late.by.dusk[i].at(clock + late.gone);
    assert.ok(Math.hypot(a[0] - b[0], a[2] - b[2]) < 4, `${facts.who[v.p.n].name} is in two places`);
  });
});

test('the song is whole, its low note is sung once, on its last word, and it ends a quarter of an hour in', () => {
  const { notes } = read('heard-song.json'), last = notes.at(-1);
  assert.deepEqual(notes.filter((n) => n[4] === 0), [last]);
  assert.equal(new Set(notes.map((n) => n[2])).size, 8);
  assert.ok(Math.abs(sets.song.from + last[0] - 900) < 15, `${sets.song.from + last[0]} s`);
  const song = { notes }, mouths = (joins, line) => notes.filter((n) => n[2] === line).some((n) => sungAt(song, joins, n[0] + n[1] / 2) > 0.2);
  assert.ok(mouths(0, 0) && !mouths(1, 0) && mouths(1, 1) && !mouths(4, 3) && mouths(4, 7));
});

test('whoever comes late to the song hears it from where it is, once', () => {
  const list = read('heard/evening-door.json'), sound = list.sounds.find((s) => s.clip === 'village'), of = { seed: 1, clips: { village: { takes: [[0, 93]] } }, sounds: [sound] }, shape = { canopies: [], rooms: [] }, ear = [935, 6, 630];
  assert.equal(heard(of, shape, ear, { clock: 100, hour: 22, wet: 0, gone: 700, jumps: 0 }).length, 0);
  const [h] = heard(of, shape, ear, { clock: 100, hour: 22, wet: 0, gone: 862, jumps: 2 });
  assert.ok(Math.abs(100 - h.start - 40) < 1e-9);
  assert.equal(heard(of, shape, ear, { clock: 100, hour: 22, wet: 0, gone: 920, jumps: 0 }).length, 0);
  assert.equal(heard(of, shape, ear, { clock: 100, hour: 12, wet: 0, gone: null, jumps: 0 }).length, 0);
});

test('the ship leans two or three degrees and slowly, and who is aboard leans with her', () => {
  const ship = places.find((p) => p.key === 'greylag').heave, heave = new Heave({ grids: [{ x: 1300, z: 780, wide: 201, deep: 201, step: 1 }], heightAt: () => -6, facts: { water: 0 } }, ship);
  let most = 0, quick = 0;
  for (let t = 0; t < 400; t += 0.1) {
    const a = heave.leans(t) * 57.2958;
    most = Math.max(most, Math.abs(a));
    quick = Math.max(quick, Math.abs(heave.leans(t + 0.1) * 57.2958 - a) / 0.1);
  }
  assert.ok(most > 2 && most < 3, `${most} degrees`);
  assert.ok(quick < 2, `${quick} degrees a second`);
  const [a, b] = [[1398, 4, 878], [1398, 14, 878]].map((p) => heave.moves(p, 2.4)), long = Math.hypot(...a.map((v, i) => b[i] - v));
  assert.ok(Math.abs(long - 10) < 0.01 && Math.abs(Math.hypot(b[0] - a[0], b[2] - a[2]) / 10 - Math.sin(Math.abs(heave.leans(2.4)))) < 1e-3);
});

for (const [key, of] of [['home-village', 'home'], ['near-village', 'near'], ['greylag', 'home'], ['evening-door', 'home']])
  test(`${key}: nobody has the face of somebody near them`, { skip }, async () => {
    const { who, life } = (await townOf(key)).facts, all = read('cast/who.json')[of];
    assert.deepEqual(who, all);
    for (const hour of ['noon', 'dusk']) for (const [i, p] of life[hour].entries()) for (const o of life[hour].slice(i + 1)) {
      const a = who[p.n], b = who[o.n];
      assert.ok(a && b, `${hour} ${p.n} ${o.n} are nobody`);
      if (a.b !== b.b || Math.hypot(p.at[0] - o.at[0], p.at[2] - o.at[2]) > 16) continue;
      const shape = Math.hypot(...a.f.map((v, k) => v - b.f[k])), skin = Math.hypot(...a.w[0].map((v, k) => v - b.w[0][k])), hair = Math.hypot(...a.w[1].map((v, k) => v - b.w[1][k]));
      assert.ok((shape > 0.05 ? 1 : 0) + (skin > 25 ? 1 : 0) + (hair > 30 ? 1 : 0) >= 2, `${hour}: ${a.name} and ${b.name} have one face`);
    }
  });
