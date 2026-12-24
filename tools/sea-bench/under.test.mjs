// The views under the water and the film through its line, and the numbers said in more than one place (the water's in the shader and in the game's plain code, Underwater.cs's in the bench's), proved with no GPU, compiler or Unity.
import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { allAtOnce, argsOf, viewsOf } from './under-views.mjs';
import { depthAt, sinceUpAt } from './under-film.mjs';
import { options } from './bench.mjs';

const sea = new URL('../../unity/Assets/Boat/Scripts/Sea/', import.meta.url);
const read = (file, from = sea) => readFileSync(new URL(file, from), 'utf8');
const triple = (text, name) => new RegExp(`\\b${name} = (?:float3|new)\\(([^)]+)\\)`).exec(text)[1].split(',').map(parseFloat);
const single = (text, name) => parseFloat(new RegExp(`\\b${name} = (-?[\\d.]+)f?[,;]`).exec(text)[1]);

test('every view is one the bench can draw, before and after', () => {
  const views = viewsOf(read('under-views.txt', import.meta.url));
  assert.ok(views.length > 30);
  assert.equal(new Set(views.map((v) => v.name)).size, views.length);
  for (const v of views) for (const which of ['before', 'after']) {
    const asked = options(argsOf(v, which, '/x.png').slice(1));
    assert.equal(asked.under, true);
    assert.equal(asked.more.clear, which === 'after' ? '1' : '0');
    assert.equal(asked.reefInLife, which === 'after');
  }
});

test('the film goes under once and comes up once, and its drops begin as it does', () => {
  const frames = 72, depths = Array.from({ length: frames }, (_, n) => depthAt(n / (frames - 1), 0.35, 1.1));
  assert.equal(depths.slice(1).filter((d, n) => d >= 0 !== depths[n] >= 0).length, 2);
  assert.ok(Math.abs(depths[0] + 0.35) < 1e-9 && Math.max(...depths) > 1.09);
  const up = depths.findIndex((d, n) => n > 0 && d < 0 && depths[n - 1] >= 0);
  assert.equal(sinceUpAt(up, frames, 24, 0.35, 1.1), 0);
  assert.equal(sinceUpAt(up + 12, frames, 24, 0.35, 1.1), 0.5);
  assert.equal(sinceUpAt(up - 1, frames, 24, 0.35, 1.1), 99);
});

test('the clear water is the same in the shader and in the plain code', () => {
  const hlsl = read('Shaders/UnderClear.hlsl'), cs = read('UnderwaterClear.cs');
  for (const [there, here] of [['ClearFalls', 'Falls'], ['ShoalFalls', 'ShoalFalls'], ['ClearSent', 'Sent'], ['ShoalSent', 'ShoalSent']]) assert.deepEqual(triple(hlsl, there), triple(cs, here), there);
  for (const [there, here] of [['ShoalReach', 'BedReach'], ['ShoalFades', 'ShoalFades'], ['SkyEnters', 'SkyEnters'], ['SunEnters', 'SunEnters'], ['SkySent', 'SkySent']]) assert.equal(single(hlsl, there), single(cs, here), there);
});

test("today's water is the same in the bench as in Underwater.cs", () => {
  const game = read('Underwater.cs'), bench = read('Inputs/UnderWater.cs', import.meta.url);
  for (const [there, here] of [['lightFalls', 'LightFalls'], ['seeFor', 'SeeFor'], ['GlowFalls', 'GlowFalls']]) assert.equal(single(game, there), single(bench, here), there);
  assert.deepEqual(triple(game, 'FallsByColour'), triple(bench, 'FallsByColour'));
  assert.deepEqual(triple(game, 'water'), triple(bench, 'Water'));
});

test('every job is begun, the one named 0 too, and the failed are handed back', async () => {
  const begun = [], failed = await allAtOnce([0, 1, 2, 3, 4], 2, async (n) => begun.push(n) && n !== 3);
  assert.deepEqual(begun.sort(), [0, 1, 2, 3, 4]);
  assert.deepEqual(failed, [3]);
});
