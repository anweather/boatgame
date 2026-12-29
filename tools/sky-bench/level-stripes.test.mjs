// The far bank of torn overcast the user saw cut into level stripes over home's trees (#1795), counted on the sky bench. How much overcast there is was asked every 1,500 m of a look and held between, so every look at one height jumped at the same places. Skipped where the bench has no compiler or driver (README.md); half a minute where it has.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { tools } from './bench.mjs';
import { gapsIn, stripesIn, userSaw } from './level-stripes.mjs';

const levelMost = 3.5, uprightMost = 0.1;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const painted = (light) => Float32Array.from({ length: 80 * 60 }, (_, i) => light(i % 80, Math.floor(i / 80)));

test('the count sees level stripes as level and upright ones as upright, and none in a smooth cloud', () => {
  const level = painted((x, y) => 0.5 + 0.02 * Math.sin(y)), upright = painted((x) => 0.5 + 0.02 * Math.sin(x)), smooth = painted((x, y) => 0.5 + 0.2 * Math.sin(y / 20));
  assert.ok(gapsIn(level, 80, 60) > 20 && gapsIn(level, 80, 60, true) === 0);
  assert.ok(gapsIn(upright, 80, 60, true) > 20 && gapsIn(upright, 80, 60) === 0);
  assert.equal(gapsIn(smooth, 80, 60), 0);
});

test('the far bank of overcast is not cut into level stripes', { skip: without }, () => {
  const { level, upright } = stripesIn(userSaw);
  assert.ok(level < levelMost, `${level.toFixed(2)} % of the dots lie in level gaps`);
  assert.ok(upright < uprightMost, `${upright.toFixed(2)} % of the dots lie in upright gaps`);
});
