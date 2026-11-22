import { test } from 'node:test';
import assert from 'node:assert/strict';
import { horizonShare, judged, yawCode, placeCode, nearBox, limits, looseOf } from './golden.mjs';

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
  assert.match(yawCode('out+40'), /var dir = way;.*\+ 40f/);
  assert.match(yawCode('25'), /float yaw = 25f/);
  assert.match(yawCode('out-60'), /\+ -60f/);
  assert.throws(() => yawCode('up!'));
  assert.match(placeCode('sea:300,1.7'), /way \* 300f/);
  assert.throws(() => placeCode('moon:1'));
});

test("a view's own looseness read from its weather", () => {
  assert.equal(looseOf('wind=4,loose=1.6'), 1.6);
  assert.equal(looseOf('-'), 1);
  assert.equal(judged({ name: 'a', regions: { below: { mean: 1, p95: limits.p95 * 1.5 } } }, 1.6).pass, true);
});
