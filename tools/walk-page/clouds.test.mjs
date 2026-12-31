// The clouds on a page are the game's: page/clouds/ was turned from the sky's shaders as they stand now, word for word where the sky bench's tools are here to turn them again; every number a shader asks for is told; the hours run round the day; and the page keeps within what a page may weigh.
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { Hours, Moons, Programs, Weathers, kept, shaders, shortened, sources } from './clouds.mjs';
import { CastWhole, NeverTold, heldIn, kindsOf, Skies } from './cloudkinds.mjs';
import { Clouds, Ladder, kindFor } from './page/clouds.js';
import { askedFor } from './page/heaven.js';

const read = (f) => JSON.parse(readFileSync(join(kept, f), 'utf8')), told = read('shaders.json'), light = read('light.json');

test('the page\'s cloud shaders were turned from the game\'s as they are now', () => {
  assert.equal(told.from, sources(), 'a sky shader has changed: node tools/walk-page/clouds.mjs');
});

test('only what the clouds read makes them stale', () => {
  const now = sources(), stale = (path, before = '') => {
    const file = fileURLToPath(new URL(`../../${path}`, import.meta.url)), text = readFileSync(file, 'utf8');
    assert.ok(text.includes(before), `${path} has ${before}`);
    return sources((f) => (f === file ? text.replace(before, () => `static float Changed;\n${before}`) : readFileSync(f, 'utf8'))) !== now;
  };
  const scripts = 'unity/Assets/Boat/Scripts', sky = `${scripts}/Sky/Shaders`, page = 'tools/walk-page', cloudPass = `${sky}/CloudPass.shader`;
  for (const [path, before] of [[`${sky}/SkyCommon.hlsl`], [`${sky}/StormShade.hlsl`], [`${scripts}/Air/Shaders/PeakShape.hlsl`], [`${sky}/ToneCurve.shader`, '#include "PeakCapForm.hlsl"'], [cloudPass, '#include "CloudTraced.hlsl"'], [`${page}/cloudpasses.shader`, 'struct AirMet'], [`${page}/cloudkinds.mjs`]]) assert.ok(stale(path, before), `${path} is read`);
  for (const [path, before] of [[`${scripts}/Light/Shaders/LeafShadow.hlsl`], [`${scripts}/World/Shaders/EffectClock.hlsl`], [`${scripts}/Air/Shaders/AiredLit.hlsl`], [`${sky}/Bolt.shader`], [`${sky}/LandLit.hlsl`], [cloudPass, '#include "LandLit.hlsl"']]) assert.ok(!stale(path, before), `${path} is not read`);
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

test('a picture read by two ways of sampling is said once', () => {
  const twice = 'uniform highp sampler2D SPIRV_Cross_Combined_Asampler_A;\nuniform highp sampler2D SPIRV_Cross_Combined_ASPIRV_Cross_DummySampler;\nuniform highp sampler2D SPIRV_Cross_Combined_Bsampler_A;\n';
  assert.equal(shortened(twice), 'uniform highp sampler2D _A;uniform highp sampler2D _B;');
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
  const cs = ['Lightning', 'StormAloft'].map((n) => readFileSync(new URL(`../../unity/Assets/Boat/Scripts/Sky/${n}.cs`, import.meta.url), 'utf8')).join(''), js = readFileSync(new URL('page/clouds.js', import.meta.url), 'utf8');
  for (const [game, page] of [['spell = 2.4f', 'Spell = 2.4'], ['=> 0.08f + 0.07f * h;', 'second = 0.08 + 0.07 * h'], ['=> 0.2f + 0.12f * h;', 'third = 0.2 + 0.12 * h'], ['HeartLow = 0.06f, HeartMiddle = 0.3f, HeartHigh = 0.62f', 'tall * (0.62 - 0.1 * h)'], ['StrokeFades = 0.07f', '-s / 0.07'], ['Tint = new(0.72f, 0.82f, 1f)', 'FlashTint = [0.72, 0.82, 1]']]) assert.ok(cs.includes(game) && js.includes(page), game);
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

test('no file is over what a page may hold', () => {
  for (const f of readdirSync(kept)) assert.ok(statSync(join(kept, f)).size < 940000, f);
});
