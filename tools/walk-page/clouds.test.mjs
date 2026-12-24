// The clouds on a page are the game's: page/clouds/ was turned from the sky's shaders as they stand now, word for word where the sky bench's tools are here to turn them again; every number a shader asks for is told; the hours run round the day; and the page keeps within what a page may weigh.
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { gunzipSync } from 'node:zlib';
import { Hours, Moons, Programs, Weathers, kept, shaders, shortened, sources } from './clouds.mjs';
import { CastWhole, NeverTold, heldIn, kindsOf, Skies } from './cloudkinds.mjs';
import { Clouds, Ladder, kindFor } from './page/clouds.js';
import { Heaven, askedFor, eveningHour } from './page/heaven.js';

const read = (f) => JSON.parse(readFileSync(join(kept, f), 'utf8')), told = read('shaders.json'), light = read('light.json');

test('the page\'s cloud shaders were turned from the game\'s as they are now', () => {
  assert.equal(told.from, sources(), 'a sky shader has changed: node tools/walk-page/clouds.mjs');
});

test('turned again they come out the same', { skip: !existsSync('/opt/vksdk') && 'no shader compiler here' }, async () => {
  const again = mkdtempSync(join(tmpdir(), 'clouds-again-'));
  try {
    await shaders(again);
    for (const [name] of Programs) assert.equal(readFileSync(join(again, `${name}.glsl`), 'utf8'), readFileSync(join(kept, `${name}.glsl`), 'utf8'), name);
  } finally {
    rmSync(again, { recursive: true });
  }
});

test('what is written into the shaders as a number is never told another', () => {
  for (const [sky, weathers] of Object.entries(Skies)) for (const w of weathers) for (const m of Object.values(light.weathers[w].moons)) for (const [name, value] of Object.entries(heldIn(light, sky))) {
    if (NeverTold.includes(name)) assert.ok(!m.still[name] && !m.moves.some(([n]) => n === name), name);
    else assert.deepEqual(m.still[name], value, `${w} ${name}`);
  }
  const page = ['clouds.js', 'heaven.js'].map((f) => readFileSync(new URL(`page/${f}`, import.meta.url), 'utf8')).join('');
  for (const name of [...NeverTold, ...Object.keys(heldIn(light))]) assert.ok(!page.includes(`${name}:`), name);
});

test('what a sky leaves out is not on its maps', () => {
  for (const [weather, { pictures }] of Object.entries(light.weathers)) {
    const raw = gunzipSync(Buffer.concat(pictures.files.map((f) => readFileSync(join(kept, f)))));
    const most = (name, channel) => {
      const p = pictures.index[name], from = p.at, whole = p.eight ? p.long : p.long / 4;
      let top = 0;
      for (let i = channel; i < whole; i += p.channels) top = Math.max(top, p.eight ? raw[from + i] : raw.readFloatLE(from + i * 4));
      return top;
    };
    assert.ok(most('_CloudCeilings', 1) <= 0.5, `${weather}: a plain heap's map`);
    if (Skies.storm.includes(weather)) continue;
    for (const channel of [1, 2]) assert.equal(most('_CloudRegion', channel), 0, `${weather}: a storm`);
    for (const channel of [0, 1, 2, 3]) assert.equal(most('_CloudRegion2', channel), 0, `${weather}: a sheet of rain`);
  }
  assert.equal(heldIn(light)._CloudRegionRect[3], 1);
  const { pictures } = light.weathers.whole, raw = gunzipSync(Buffer.concat(pictures.files.map((f) => readFileSync(join(kept, f))))), p = pictures.index._CloudRegion;
  for (let i = 3; i < p.long; i += p.channels) assert.ok(raw[p.at + i] / 255 >= CastWhole, 'a gap in the whole overcast');
});

test('every place of the eye and every weather has its march, and another stands in until it is ready', () => {
  const names = kindsOf().map((k) => k.name), at = (weather, high) => kindFor(weather, high, light.weathers.whole.moons.full.still._CloudBase[0]);
  for (const weather of Object.keys(Weathers)) for (const high of [2, 1500, 1501, 2189, 2190, 9000]) assert.ok(names.includes(at(weather, high)));
  assert.deepEqual([1500, 1501, 2189, 2190].map((h) => at('whole', h)), ['under', 'within', 'within', 'above'].map((p) => `march-whole-${p}`));
  const asked = [], c = Object.assign(Object.create(Clouds.prototype), { now: { weather: 'whole' }, file: { still: { _CloudBase: [1500] } }, programs: {}, program: async (n) => void (c.programs[n] ??= { p: true, loading: asked.push(n) }) }), made = (n) => (c.programs[n].loading = null);
  assert.equal(c.marches(2300), null);
  made('march-whole-above');
  assert.equal(c.marches(2300), null);
  made('ends-fair');
  assert.equal(c.marches(2300), 'march-whole-above');
  assert.equal(c.marches(1800), 'march-whole-above');
  c.now.weather = 'storm';
  assert.equal(c.marches(2300), 'march-whole-above');
  ['march-storm-above', 'ends-storm'].forEach(made);
  assert.equal(c.marches(2300), 'march-storm-above');
  assert.deepEqual([...new Set(asked)], ['ends-fair', 'march-whole-above', 'march-whole-within', 'ends-storm', 'march-storm-above']);
});

test('the page\'s last pass lays the rain and the far storms as the game\'s does', () => {
  const game = readFileSync(new URL('../../unity/Assets/Boat/Scripts/Sky/Shaders/TracedClouds.hlsl', import.meta.url), 'utf8'), page = readFileSync(new URL('cloudpasses.shader', import.meta.url), 'utf8'), bare = (t) => t.replace(/\[branch\]\s*/g, '').replace(/\s+/g, ' ');
  const laid = bare(game.slice(game.search(/\[branch\] if \(!below/), game.indexOf('o.clouds = clouds;'))).replace('RAINED(d, jitter, air)', 'Rain(d, jitter, air.rgb)').replace('air, over.deck)', 'air.rgb, air.a)');
  assert.ok(laid.length > 100 && bare(page).includes(laid), `cloudpasses.shader's Ends must say: ${laid}`);
  const least = /CloudsLeftLeast = [\d.]+/.exec(game)?.[0];
  assert.ok(least && page.includes(least), `cloudpasses.shader's Ends must say: ${least}`);
});

test('shortening keeps every number and name apart', () => {
  assert.equal(shortened('highp float _12 = 0.00999999977648258209228515625;\nhighp float _13 = _12 - -1.0;').replace(/\s/g, ''), 'highpfloatv0=0.00999999978;highpfloatv1=v0--1.0;');
});

const opened = (weather, moon) => {
  const file = { ...light.weathers[weather].moons[moon] };
  file.wide = file.moves.reduce((n, [, k]) => n + k, 0);
  const raw = gunzipSync(readFileSync(join(kept, file.file)));
  file.rows = new Float32Array(raw.buffer.slice(raw.byteOffset, raw.byteOffset + raw.length));
  return Object.assign(Object.create(Clouds.prototype), { light, file });
};

test('every hour of every weather has its light, and midnight joins on', () => {
  for (const weather of Object.keys(Weathers)) for (const moon of Object.keys(Moons)) {
    const c = opened(weather, moon);
    assert.equal(c.file.rows.length, Hours.length * c.file.wide);
    for (let h = 0; h < 24; h += 0.13) for (const [name, v] of Object.entries(c.at(h))) assert.ok(v.every(Number.isFinite), `${weather} ${moon} ${h} ${name}`);
    const [late, early] = [c.at(23.999)._SunDirection, c.at(0)._SunDirection];
    assert.ok(late.every((v, i) => Math.abs(v - early[i]) < 0.02), `${weather} ${moon}`);
  }
});

test('the ladder only ever gets lighter', () => {
  Ladder.slice(1).forEach((l, i) => assert.ok(l.shown * l.kept < Ladder[i].shown * Ladder[i].kept && l.most < Ladder[i].most));
});

test('a slow machine goes down the ladder within seconds, a quick one stays, and none hops to and fro', () => {
  const on = (ms, frames) => {
    const c = Object.assign(Object.create(Clouds.prototype), { step: 0, times: [], forced: null });
    for (let i = 0; i < frames; i++) c.judged(typeof ms === 'function' ? ms(c.step) : ms);
    return c.step;
  };
  assert.equal(on(400, 20), 2);
  assert.equal(on(40, 100), 2);
  assert.equal(on(16.7, 600), 0);
  assert.equal(on((step) => (step ? 16.7 : 34), 600), 1);
  assert.equal(on((step) => (step ? 16.7 : 16.7 + 900 * (Math.random() < 0.02)), 600), 0);
});

test('a place\'s own sun is found again in the clouds\' day', () => {
  const c = opened('broken', 'full');
  for (const [high, side] of [[58, 205], [17, 96], [3, 262]]) {
    const a = (high * Math.PI) / 180, b = (side * Math.PI) / 180, { hour, turn } = c.like([Math.sin(b) * Math.cos(a), Math.sin(a), Math.cos(b) * Math.cos(a)]), own = c.at(hour)._TrueSun ?? c.at(hour)._SunDirection;
    assert.ok(Math.abs(own[1] - Math.sin(a)) < 0.01, `${high}`);
    assert.ok(Math.abs(Math.cos(Math.atan2(own[0], own[2]) - b - turn) - 1) < 1e-6, `${side}`);
  }
});

test('a flash has the strokes of the game\'s lightning', () => {
  const cs = readFileSync(new URL('../../unity/Assets/Boat/Scripts/Sky/Lightning.cs', import.meta.url), 'utf8'), js = readFileSync(new URL('page/clouds.js', import.meta.url), 'utf8');
  for (const [game, page] of [['spell = 2.4f', 'Spell = 2.4'], ['0.08f + 0.07f * h, third = 0.2f + 0.12f * h', '0.08 + 0.07 * h, third = 0.2 + 0.12 * h'], ['Tint = new(0.72f, 0.82f, 1f)', 'FlashTint = [0.72, 0.82, 1]']]) assert.ok(cs.includes(game) && js.includes(page), game);
  const c = Object.assign(Object.create(Clouds.prototype), { now: { weather: 'storm' }, light }), lit = Array.from({ length: 6000 }, (_, i) => c.flashed(i / 10).flash[0] > 0.02).filter(Boolean).length;
  assert.ok(lit > 60 && lit < 1500, `${lit}`);
  assert.deepEqual(Object.assign(c, { now: { weather: 'whole' } }).flashed(25.62).flash, [0, 0, 0]);
});

test('a place asks for its clouds, and the address may ask for others', () => {
  assert.equal(askedFor({}, '#the-cay') ?? null, null);
  assert.deepEqual(askedFor({ heaven: { weather: 'whole', lift: 2250 } }, '#peak'), { weather: 'whole', lift: 2250 });
  assert.deepEqual(askedFor({ heaven: { weather: 'whole', lift: 2250, moon: 'none' } }, '#peak&clouds=storm'), { weather: 'storm', lift: 2250, moon: 'none' });
  assert.equal(askedFor({}, '#the-cay&clouds=broken,40').lift, 40);
});

test('a place with nights goes from its low sun through sunset into the night and never back, and the address may keep its own sky', () => {
  const c = opened('storm-west', 'full'), heaven = Object.assign(Object.create(Heaven.prototype), { nights: true, morning: false, clouds: c }), sun = (high, side) => [Math.sin(side) * Math.cos(high), Math.sin(high), Math.cos(side) * Math.cos(high)], dusk = sun(0.087, 4.43);
  const hours = Array.from({ length: 41 }, (_, i) => i / 20).map((t) => heaven.hourOf(t < 1 ? sun(0.77 - 0.683 * t, 3.46 + 0.97 * t) : sun(0.3, 2), t, dusk).hour);
  hours.slice(1).forEach((h, i) => assert.ok(h >= hours[i] - 0.03, `${i} ${h}`));
  assert.ok(hours[20] > 17.7 && hours[20] < 18 && c.at(hours[40])._MoonDir[1] > 0.3);
  assert.equal(eveningHour(0.6, 17), 17);
  assert.equal(askedFor({ heaven: { weather: 'whole' } }, '#peak-hanging&own'), null);
});

test('the storm in the west is the storm, only elsewhere, and its flashes stand in it', () => {
  const [east, west] = ['storm', 'storm-west'].map((w) => light.weathers[w].moons.full.still);
  assert.equal(kindFor('storm-west', 2250), 'march-storm-above');
  assert.deepEqual(west._StormAfarWay, east._StormAfarWay);
  assert.ok(west._StormAfar[0] < light.place[0]);
  const c = Object.assign(Object.create(Clouds.prototype), { now: { weather: 'storm-west' }, light });
  for (let i = 0; i < 2000; i++) {
    const { flash, flashAt } = c.flashed(i / 10);
    if (flash[0]) assert.ok(Math.hypot(flashAt[0] - west._StormAfar[0], flashAt[2] - west._StormAfar[1]) < 3700);
  }
});

test('no file is over what a page may hold', () => {
  for (const f of readdirSync(kept)) assert.ok(statSync(join(kept, f)).size < 940000, f);
});
