import { test } from 'node:test';
import assert from 'node:assert/strict';
import { horizonShare, judged, nearBox, limits, looseOf, tampered } from './golden.mjs';

test('the golden views: where the horizon falls, the regions judged, the places and ways read', () => {
  assert.equal(horizonShare(0, 60), 0.5);
  assert.ok(horizonShare(10, 60) > 0.6);
  assert.ok(horizonShare(-40, 60) < 0);
  assert.deepEqual(nearBox('0.4,0.3,0.6,1'), [0.4, 0.3, 0.6, 1]);
  assert.equal(nearBox('-'), null);
  assert.equal(judged({ name: 'a', regions: { sky: { mean: 1, p95: 3 } } }).pass, true);
  const moved = judged({ name: 'a', regions: { sky: { mean: limits.mean + 1, p95: 3 }, below: { mean: 1, p95: limits.p95 + 1 } } });
  assert.deepEqual(moved.moved, ['sky', 'below']);
  assert.equal(judged({ name: 'a', missing: 'golden' }).pass, true);
  assert.equal(judged({ name: 'a', missing: 'golden' }).unapproved, true);
  assert.equal(judged({ name: 'a', missing: 'taken' }).pass, false);
  assert.equal(tampered('a 12 sea:300,2 out 0 60 - - -', 'fog'), 'a 12 sea:300,2 out 0 60 fog=0.5 - -');
  assert.equal(tampered('a 12 sea:300,2 out 0 60 wind=4 - -', 'fog'), 'a 12 sea:300,2 out 0 60 wind=4,fog=0.5 - -');
  assert.equal(tampered('a 12 sea:300,2 out 0 60 fog=0.6 - -', 'fog'), 'a 12 sea:300,2 out 0 60 fog=0.6 - -');
  assert.equal(tampered('# a 12', 'fog'), '# a 12');
});

test("a view's own looseness read from its weather", () => {
  assert.equal(looseOf('wind=4,loose=1.6'), 1.6);
  assert.equal(looseOf('-'), 1);
  assert.equal(judged({ name: 'a', regions: { below: { mean: 1, p95: limits.p95 * 1.5 } } }, 1.6).pass, true);
});
