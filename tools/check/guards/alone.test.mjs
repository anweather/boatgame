// The alone guard's judging (T65): the larger of the two views' mean difference, alone against in the set, against 1.
import test from 'node:test';
import assert from 'node:assert/strict';
import { judged } from './alone.mjs';

test('the storm\'s edge as far apart as before the fix fails', () => {
  const r = judged([{ name: 'night-north', mean: 0.6 }, { name: 'storm-edge', mean: 2.4 }]);
  assert.equal(r.value, 2.4);
  assert.ok(r.value > r.max);
});

test('both as near as since pass', () => {
  const r = judged([{ name: 'night-north', mean: 0.08 }, { name: 'storm-edge', mean: 0.37 }]);
  assert.ok(r.value <= r.max);
});
