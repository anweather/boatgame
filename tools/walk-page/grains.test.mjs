// The page's noise laid once is the noise it was: the atlas and the flat picture give, read as a graphics card reads them, what the old sums gave; and the rock's shader takes the reading in place of the sums.
import test from 'node:test';
import assert from 'node:assert/strict';
import { Deep, Flat, flatChances, readsRock, rockChance, rockChances, Side } from './page/grains.js';
import { rockShader } from './page/gorge.js';
import * as paint from './page/gorgeshaders.js';

const soft = (f) => f * f * (3 - 2 * f), mix = (a, b, t) => a + (b - a) * t;
const across = (data, wide, deep, kinds, kind, x, y) => {
  const i = Math.floor(x - 0.5), j = Math.floor(y - 0.5), at = (p, q) => data[(((q + deep) % deep) * wide + ((p + wide) % wide)) * kinds + kind] / 255;
  return mix(mix(at(i, j), at(i + 1, j), x - 0.5 - i), mix(at(i, j + 1), at(i + 1, j + 1), x - 0.5 - i), y - 0.5 - j);
};

test('the rock\'s noise read from its atlas is the one the game reckons, within 64 corners of the middle', () => {
  const { data, wide, deep } = rockChances();
  assert.deepEqual([wide, deep, data.length], [Side * 16, Side * 8, Side * Side * Deep * 2]);
  for (let n = 0; n < 4000; n++) {
    const p = [0, 1, 2].map((c) => -63.9 + ((n * [0.7548776, 0.5698402, 0.3247179][c]) % 1) * 126.8), i = p.map(Math.floor), f = p.map((v, c) => soft(v - i[c])), at = (x, y, z) => rockChance(i[0] + x, i[1] + y, i[2] + z), level = (z) => mix(mix(at(0, 0, z), at(1, 0, z), f[0]), mix(at(0, 1, z), at(1, 1, z), f[0]), f[1]);
    const c = i.map((v) => v & (Deep - 1)), x = c[0] + Side * (c[2] & 15) + f[0] + 0.5, y = c[1] + Side * (c[2] >> 4) + f[1] + 0.5, read = mix(across(data, wide, deep, 2, 0, x, y), across(data, wide, deep, 2, 1, x, y), f[2]);
    assert.ok(Math.abs(read - mix(level(0), level(1), f[2])) < 0.005, `${p}: ${read}`);
  }
});

test('the flat noise read from its picture is the one reckoned, and comes again after 1,021 corners', () => {
  const data = flatChances(), chance = (x, y) => {
    const v = Math.fround(Math.sin(Math.fround(Math.fround(x * Math.fround(127.1)) + Math.fround(y * Math.fround(311.7)))) * Math.fround(43758.5453));
    return Math.fround(v - Math.floor(v));
  };
  for (let n = 0; n < 2000; n++) {
    const x = ((n * 0.7548776) % 1) * 1019, y = ((n * 0.5698402) % 1) * 1019, i = Math.floor(x), j = Math.floor(y), a = soft(x - i), b = soft(y - j), was = mix(mix(chance(i, j), chance(i + 1, j), a), mix(chance(i, j + 1), chance(i + 1, j + 1), a), b);
    assert.ok(Math.abs(across(data, Flat, Flat, 1, 0, i + a + 0.5, j + b + 0.5) - was) < 0.005);
  }
});

test('the rock reads its noise, on the peak and in the gorge, and a rock with none to read is said', () => {
  for (const high of [true, false]) {
    const { frag } = rockShader(false, high);
    assert.ok(frag.includes('textureLod(rockGrains') && !frag.includes('vec4 low = fract'));
  }
  assert.ok(paint.rock.includes('vec4 low = fract'));
  assert.throws(() => readsRock('float Other() { return 1.0; }'));
});
