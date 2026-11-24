// The co-op crossing: the same crossing plays the same; in a storm three leave no more undone than one, and four half as much or less; one player can sail the raft in fair weather; the ship in fresh weather needs more than two.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { run } from './crossing.js';

test('the same crossing plays the same', () => {
  assert.deepEqual(run('canoe', 'fresh', 3, 30, 4), run('canoe', 'fresh', 3, 30, 4));
});

test('in a storm a fuller crew leaves less undone', () => {
  for (const boat of ['raft', 'canoe', 'ship']) {
    const missed = [1, 2, 3, 4].map(n => run(boat, 'storm', n, 40, 1).missed);
    assert.ok(missed[2] <= missed[0] && missed[3] * 2 <= missed[0], `${boat}: ${missed.join(', ')}`);
  }
});

test('one player sails the raft in fair weather', () => {
  const r = run('raft', 'fair', 1, 40, 1);
  assert.ok(r.lost <= 5, `lost ${r.lost}%`);
});

test('the ship in fresh weather wants more than two', () => {
  assert.ok(run('ship', 'fresh', 2, 40, 1).missed > run('ship', 'fresh', 4, 40, 1).missed * 3);
});
