// The sums of the steadiness of a dusk (steadiness.mjs): a picture's parts and bands, what a jump and a slow drift ask to be drawn again, and the steps named with what half a second makes of them; none needs a compiler or Vulkan.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Across, Down, HalfSecond, apart, bands, between, lab, parts, steps } from './steadiness.mjs';

const flat = (level) => Array.from({ length: Across * Down }, () => [level, 0, 0]);

test('white is a hundred and black is nothing', () => {
  assert.ok(Math.abs(lab([1, 1, 1])[0] - 100) < 0.1);
  assert.ok(Math.abs(lab([0, 0, 0])[0]) < 1e-6);
});

test('a picture with one white corner has one light part and one lighter band', () => {
  const rgb = Buffer.alloc(60 * 100 * 3);
  for (let y = 0; y < 10; y++) for (let x = 0; x < 10; x++) rgb.fill(255, (y * 60 + x) * 3, (y * 60 + x) * 3 + 3);
  const p = parts(rgb, 60, 100);
  assert.equal(p.length, 60);
  assert.ok(p[0][0] > 99 && p[1][0] < 1);
  assert.ok(bands(p)[0][0] > 16 && bands(p)[1][0] < 1);
});

test('a jump is looked for until its half second is found, a slow drift is let be', () => {
  const jumps = (a, b) => (a < 5.03 && b >= 5.03 ? 30 : 0);
  let hours = [4, 5, 6];
  for (let more = between(hours, jumps, 5); more.length; more = between(hours, jumps, 5)) hours = [...hours, ...more];
  hours.sort((a, b) => a - b);
  const at = hours.findIndex((h) => h >= 5.03);
  assert.ok(hours[at] - hours[at - 1] <= HalfSecond * 1.001);
  assert.deepEqual(between([4, 5], () => 12, 5), []);
});

test('the quickest step comes first, at its pace for half a second', () => {
  const level = { 1: 0, 1.1: 20, 1.105: 28 }, found = steps([1, 1.1, 1.105], (h) => flat(level[h]));
  assert.equal(found[0].from, 1.1);
  assert.ok(Math.abs(found[0].half - 8) < 1e-9 && Math.abs(found[1].half - 2) < 1e-9);
  assert.equal(apart(flat(3), flat(3)).most, 0);
});
